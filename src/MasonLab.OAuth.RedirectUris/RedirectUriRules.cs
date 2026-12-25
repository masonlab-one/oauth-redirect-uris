using System.Collections.Frozen;
using System.Net;

namespace MasonLab.OAuth.RedirectUris;

/// <summary>
/// Which redirect URIs a client may register, following RFC 8252 (OAuth for native apps) and RFC 9700 (OAuth security
/// best practice): https anywhere; http only on a loopback IP address; and, for a public client only, a private-use
/// scheme in reverse-domain form. Fragments, user information and wildcards are always refused.
/// </summary>
public static class RedirectUriRules
{
    // Schemes that run code, read local files or are not navigable; none of them can ever be a redirect target.
    private static readonly FrozenSet<string> UnsafeSchemes = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "about", "blob", "data", "file", "filesystem", "ftp", "javascript", "jar", "mailto", "vbscript", "view-source", "ws", "wss");

    /// <summary>Checks whether <paramref name="value"/> may be registered as a redirect URI for a client.</summary>
    /// <param name="value">The redirect URI as the client or an admin typed it.</param>
    /// <param name="kind">Whether the client is confidential or public.</param>
    /// <param name="policy">Settings that loosen the rules; <see langword="null"/> for <see cref="RedirectUriPolicy.Strict"/>.</param>
    /// <returns><see langword="null"/> when it may be registered; otherwise the reason it may not.</returns>
    public static RedirectUriRefusal? Check(string? value, ClientKind kind, RedirectUriPolicy? policy = null)
    {
        policy ??= RedirectUriPolicy.Strict;

        // Checked before parsing: Uri refuses "*" in a host, and the reason is more useful than "not absolute".
        if (value is not null && value.Contains('*', StringComparison.Ordinal))
        {
            return RedirectUriRefusal.Wildcard;
        }

        if (Parse(value) is not { } uri)
        {
            return RedirectUriRefusal.NotAbsolute;
        }

        // Uri drops an empty fragment ("…/cb#"), so the raw text is checked too.
        if (value!.Contains('#', StringComparison.Ordinal))
        {
            return RedirectUriRefusal.Fragment;
        }

        if (!string.IsNullOrEmpty(uri.UserInfo))
        {
            return RedirectUriRefusal.UserInfo;
        }

        return uri.Scheme switch
        {
            "https" => null,
            "http" => HttpRefusal(uri, policy),
            _ when UnsafeSchemes.Contains(uri.Scheme) => RedirectUriRefusal.UnsafeScheme,
            _ when kind != ClientKind.Public => RedirectUriRefusal.PrivateSchemeForConfidentialClient,
            // RFC 8252 section 7.1: the scheme names a domain the app's owner controls, reversed.
            _ when !uri.Scheme.Contains('.', StringComparison.Ordinal) => RedirectUriRefusal.PrivateSchemeNotReverseDomain,
            _ when value.AsSpan(uri.Scheme.Length + 1).StartsWith("//", StringComparison.Ordinal) => RedirectUriRefusal.PrivateSchemeWithAuthority,
            _ => null,
        };
    }

    /// <summary>Whether <paramref name="value"/> may be registered: <see cref="Check"/> found nothing.</summary>
    /// <param name="value">The redirect URI.</param>
    /// <param name="kind">Whether the client is confidential or public.</param>
    /// <param name="policy">Settings that loosen the rules; <see langword="null"/> for <see cref="RedirectUriPolicy.Strict"/>.</param>
    /// <returns><see langword="true"/> when it may be registered.</returns>
    public static bool IsAllowed(string? value, ClientKind kind, RedirectUriPolicy? policy = null) =>
        Check(value, kind, policy) is null;

    /// <summary>A short English sentence for <paramref name="refusal"/>, fit for a validation message.</summary>
    /// <param name="refusal">The reason <see cref="Check"/> returned.</param>
    /// <returns>The sentence.</returns>
    public static string Describe(RedirectUriRefusal refusal) => refusal switch
    {
        RedirectUriRefusal.NotAbsolute => "The redirect URI must be an absolute URI.",
        RedirectUriRefusal.Fragment => "The redirect URI must not contain a fragment (#).",
        RedirectUriRefusal.UserInfo => "The redirect URI must not contain user information.",
        RedirectUriRefusal.Wildcard => "The redirect URI must not contain a wildcard (*).",
        RedirectUriRefusal.HttpNotLoopback => "Plain http is accepted only on a loopback address (127.0.0.1 or [::1]).",
        RedirectUriRefusal.LocalhostName => "Use 127.0.0.1 or [::1] instead of localhost.",
        RedirectUriRefusal.UnsafeScheme => "This URI scheme can never be a redirect URI.",
        RedirectUriRefusal.PrivateSchemeForConfidentialClient => "A private-use URI scheme is for a public (native) client only.",
        RedirectUriRefusal.PrivateSchemeNotReverseDomain => "A private-use URI scheme must be a reversed domain name, like com.example.app.",
        RedirectUriRefusal.PrivateSchemeWithAuthority => "A private-use URI scheme redirect has one slash: com.example.app:/callback.",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, null),
    };

    /// <summary>Whether <paramref name="value"/> is an absolute URI with a scheme other than http and https.</summary>
    /// <param name="value">The redirect URI.</param>
    /// <returns><see langword="true"/> for an app's private-use scheme such as <c>com.example.app:/callback</c>.</returns>
    public static bool IsPrivateScheme(string? value) => Parse(value) is { } uri && !IsWeb(uri);

    /// <summary>Whether <paramref name="value"/> is a plain-http redirect to a loopback IP address.</summary>
    /// <param name="value">The redirect URI.</param>
    /// <param name="policy">With <see cref="RedirectUriPolicy.AllowLocalhostName"/>, <c>localhost</c> counts too.</param>
    /// <returns><see langword="true"/> for redirects such as <c>http://127.0.0.1:51004/callback</c>.</returns>
    public static bool IsLoopback(string? value, RedirectUriPolicy? policy = null) =>
        Parse(value) is { Scheme: "http" } uri && IsLoopbackHost(uri, policy ?? RedirectUriPolicy.Strict);

    /// <summary>
    /// Where a redirect URI returns, as a Content-Security-Policy source such as <c>form-action</c>: its origin, or for
    /// a private-use scheme the scheme itself (<c>com.example.app:</c>), which has no origin.
    /// </summary>
    /// <param name="value">The redirect URI.</param>
    /// <returns>The source, in lower case; <see langword="null"/> when <paramref name="value"/> is not absolute.</returns>
    public static string? SourceOf(string? value)
    {
        if (Parse(value) is not { } uri)
        {
            return null;
        }

        return IsWeb(uri) ? uri.GetLeftPart(UriPartial.Authority).ToLowerInvariant() : uri.Scheme + ":";
    }

    /// <summary>
    /// The origin (scheme, host and port) <paramref name="value"/> names, for a client's allowed CORS origins:
    /// <c>https://app.example.com</c> with no path, query, fragment or user information.
    /// </summary>
    /// <param name="value">The origin as typed; a trailing slash is accepted.</param>
    /// <returns>The origin in lower case; <see langword="null"/> when <paramref name="value"/> is not one.</returns>
    public static string? AsOrigin(string? value)
    {
        if (Parse(value?.Trim()) is not { } uri
            || !IsWeb(uri)
            || uri.PathAndQuery is not "/"
            || value!.Contains('#', StringComparison.Ordinal)
            || !string.IsNullOrEmpty(uri.UserInfo))
        {
            return null;
        }

        return uri.GetLeftPart(UriPartial.Authority).ToLowerInvariant();
    }

    /// <summary>Parses an absolute URI whose scheme is spelled out in the text.</summary>
    internal static Uri? Parse(string? value)
    {
        // On Unix "/path" parses as an absolute file URI, so the scheme must be written in the text itself, and padded
        // text is refused rather than trimmed: what is stored is what gets compared later.
        if (string.IsNullOrEmpty(value)
            || value.AsSpan().Trim().Length != value.Length
            || !Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || !value.StartsWith(uri.Scheme + ":", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return uri;
    }

    /// <summary>Whether the host is a loopback IP literal, or <c>localhost</c> when the policy allows that name.</summary>
    internal static bool IsLoopbackHost(Uri uri, RedirectUriPolicy policy) =>
        uri.HostNameType switch
        {
            UriHostNameType.IPv4 or UriHostNameType.IPv6 =>
                IPAddress.TryParse(uri.Host.Trim('[', ']'), out var address) && IPAddress.IsLoopback(address),
            _ => policy.AllowLocalhostName && string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase),
        };

    private static bool IsWeb(Uri uri) => uri.Scheme is "http" or "https";

    private static RedirectUriRefusal? HttpRefusal(Uri uri, RedirectUriPolicy policy)
    {
        if (policy.AllowHttpOnAnyHost || IsLoopbackHost(uri, policy))
        {
            return null;
        }

        return string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase)
            ? RedirectUriRefusal.LocalhostName
            : RedirectUriRefusal.HttpNotLoopback;
    }
}
