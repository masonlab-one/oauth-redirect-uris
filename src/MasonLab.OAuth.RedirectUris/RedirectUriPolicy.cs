namespace MasonLab.OAuth.RedirectUris;

/// <summary>The settings that loosen the default rules, for example in development.</summary>
public sealed record RedirectUriPolicy
{
    /// <summary>The rules as RFC 8252 and RFC 9700 describe them, with nothing loosened.</summary>
    public static RedirectUriPolicy Strict { get; } = new();

    /// <summary>
    /// Accept plain http on any host. Meant for development only, where a web client runs on a machine name or a
    /// container host. Default <see langword="false"/>.
    /// </summary>
    public bool AllowHttpOnAnyHost { get; init; }

    /// <summary>
    /// Accept plain http on the name <c>localhost</c> and treat it as a loopback redirect when matching. RFC 8252
    /// section 8.3 advises the IP literals <c>127.0.0.1</c> and <c>[::1]</c> instead, because <c>localhost</c> can
    /// resolve elsewhere. Default <see langword="false"/>.
    /// </summary>
    public bool AllowLocalhostName { get; init; }
}
