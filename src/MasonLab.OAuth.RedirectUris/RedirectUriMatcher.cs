namespace MasonLab.OAuth.RedirectUris;

/// <summary>
/// Compares the redirect URI of an authorization request with the registered ones: an exact, case-sensitive string
/// match (RFC 9700 section 2.1), except that a loopback redirect may name any port (RFC 8252 section 7.3), since a
/// native app opens a free port only when it starts sign-in.
/// </summary>
public static class RedirectUriMatcher
{
    /// <summary>Whether <paramref name="requested"/> matches <paramref name="registered"/>.</summary>
    /// <param name="registered">A redirect URI stored for the client.</param>
    /// <param name="requested">The <c>redirect_uri</c> of the request.</param>
    /// <param name="policy">With <see cref="RedirectUriPolicy.AllowLocalhostName"/>, <c>localhost</c> ignores the port too.</param>
    /// <returns><see langword="true"/> when the request may redirect there.</returns>
    public static bool Matches(string? registered, string? requested, RedirectUriPolicy? policy = null)
    {
        if (registered is null || requested is null)
        {
            return false;
        }

        if (string.Equals(registered, requested, StringComparison.Ordinal))
        {
            return true;
        }

        policy ??= RedirectUriPolicy.Strict;
        return RedirectUriRules.Parse(registered) is { Scheme: "http" } stored
            && RedirectUriRules.Parse(requested) is { Scheme: "http" } asked
            && RedirectUriRules.IsLoopbackHost(stored, policy)
            && !requested.Contains('#', StringComparison.Ordinal)
            && string.IsNullOrEmpty(asked.UserInfo)
            && string.Equals(stored.Host, asked.Host, StringComparison.OrdinalIgnoreCase)
            && string.Equals(stored.PathAndQuery, asked.PathAndQuery, StringComparison.Ordinal)
            && SameTextAfterAuthority(registered, requested);
    }

    /// <summary>Whether <paramref name="requested"/> matches any of <paramref name="registered"/>.</summary>
    /// <param name="registered">The redirect URIs stored for the client.</param>
    /// <param name="requested">The <c>redirect_uri</c> of the request.</param>
    /// <param name="policy">With <see cref="RedirectUriPolicy.AllowLocalhostName"/>, <c>localhost</c> ignores the port too.</param>
    /// <returns><see langword="true"/> when one of them matches.</returns>
    public static bool MatchesAny(IEnumerable<string> registered, string? requested, RedirectUriPolicy? policy = null)
    {
        ArgumentNullException.ThrowIfNull(registered);
        return registered.Any(uri => Matches(uri, requested, policy));
    }

    // Uri normalizes paths ("/a/../b", "%7E"), so the raw text after the authority must match exactly as well.
    private static bool SameTextAfterAuthority(string registered, string requested) =>
        string.Equals(AfterAuthority(registered), AfterAuthority(requested), StringComparison.Ordinal);

    private static string AfterAuthority(string value)
    {
        var start = value.IndexOf("//", StringComparison.Ordinal) + 2;
        var slash = value.IndexOfAny(['/', '?'], start);
        return slash < 0 ? string.Empty : value[slash..];
    }
}
