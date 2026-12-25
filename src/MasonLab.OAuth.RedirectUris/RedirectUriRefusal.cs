namespace MasonLab.OAuth.RedirectUris;

/// <summary>Why a redirect URI may not be registered. <see cref="RedirectUriRules.Describe"/> gives the text.</summary>
public enum RedirectUriRefusal
{
    /// <summary>Empty, relative, padded with spaces, or not a URI at all.</summary>
    NotAbsolute = 0,

    /// <summary>It has a fragment (<c>#</c>), which RFC 6749 section 3.1.2 forbids.</summary>
    Fragment = 1,

    /// <summary>It carries user information (<c>user@host</c>), a classic open-redirect trick.</summary>
    UserInfo = 2,

    /// <summary>It holds a <c>*</c>; RFC 9700 asks for exact matching, so patterns are refused.</summary>
    Wildcard = 3,

    /// <summary>Plain http on a host that is not a loopback IP address.</summary>
    HttpNotLoopback = 4,

    /// <summary>Plain http on the name <c>localhost</c>, which RFC 8252 section 8.3 advises against.</summary>
    LocalhostName = 5,

    /// <summary>A scheme that can never be a redirect, such as <c>javascript</c>, <c>data</c> or <c>file</c>.</summary>
    UnsafeScheme = 6,

    /// <summary>A private-use scheme on a confidential client; only native (public) clients use them.</summary>
    PrivateSchemeForConfidentialClient = 7,

    /// <summary>A private-use scheme that is not in reverse-domain form, like <c>com.example.app</c>.</summary>
    PrivateSchemeNotReverseDomain = 8,

    /// <summary>A private-use scheme followed by <c>//</c>; RFC 8252 section 7.1 uses <c>scheme:/path</c>.</summary>
    PrivateSchemeWithAuthority = 9,
}
