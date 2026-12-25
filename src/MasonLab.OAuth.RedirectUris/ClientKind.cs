namespace MasonLab.OAuth.RedirectUris;

/// <summary>Whether a client can keep a secret, which decides if it may use a private-use URI scheme.</summary>
public enum ClientKind
{
    /// <summary>A server-side client that authenticates with a secret or a key (RFC 6749 section 2.1).</summary>
    Confidential = 0,

    /// <summary>A native, desktop or browser app that cannot keep a secret (RFC 6749 section 2.1).</summary>
    Public = 1,
}
