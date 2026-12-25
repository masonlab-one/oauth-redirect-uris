# API reference

_Step 5 of 6 in the [reading order](README.md#reading-order)._

Namespace `MasonLab.OAuth.RedirectUris`. Every member is static or a plain value; nothing needs dependency injection.

## RedirectUriRules

| Member | What it does |
| --- | --- |
| `Check(string? value, ClientKind kind, RedirectUriPolicy? policy = null)` | `null` when the URI may be registered, else a `RedirectUriRefusal`. |
| `IsAllowed(string? value, ClientKind kind, RedirectUriPolicy? policy = null)` | `true` when `Check` returns `null`. |
| `Describe(RedirectUriRefusal refusal)` | One English sentence for a validation message. |
| `IsPrivateScheme(string? value)` | `true` for an absolute URI whose scheme is neither http nor https. |
| `IsLoopback(string? value, RedirectUriPolicy? policy = null)` | `true` for http on `127.0.0.0/8` or `::1` (and `localhost` when the policy allows it). |
| `SourceOf(string? value)` | The Content-Security-Policy source: the origin in lower case, or `scheme:` for a private-use scheme; `null` when not absolute. |
| `AsOrigin(string? value)` | The origin in lower case when the value is exactly an origin (a trailing slash allowed), else `null`. |

A URI counts as absolute only when its scheme is written in the text and it has no leading or trailing spaces. On
Linux and macOS, .NET otherwise reads `/callback` as a `file:` URI.

## RedirectUriMatcher

| Member | What it does |
| --- | --- |
| `Matches(string? registered, string? requested, RedirectUriPolicy? policy = null)` | Exact, case-sensitive match; for an http loopback redirect the port may differ. |
| `MatchesAny(IEnumerable<string> registered, string? requested, RedirectUriPolicy? policy = null)` | `true` when one registered URI matches. |

## RedirectUriRefusal

| Value | Meaning |
| --- | --- |
| `NotAbsolute` | Empty, relative, padded with spaces, or not a URI. |
| `Fragment` | Has a `#`, even an empty one (RFC 6749 section 3.1.2). |
| `UserInfo` | Has `user@` before the host. |
| `Wildcard` | Has a `*` anywhere. |
| `HttpNotLoopback` | Plain http on a host that is not a loopback IP. |
| `LocalhostName` | Plain http on `localhost` (RFC 8252 section 8.3). |
| `UnsafeScheme` | `about`, `blob`, `data`, `file`, `filesystem`, `ftp`, `jar`, `javascript`, `mailto`, `vbscript`, `view-source`, `ws` or `wss`. |
| `PrivateSchemeForConfidentialClient` | A private-use scheme on a confidential client. |
| `PrivateSchemeNotReverseDomain` | A private-use scheme without a dot, like `myapp:`. |
| `PrivateSchemeWithAuthority` | A private-use scheme followed by `//`. |

## RedirectUriPolicy

A record; `RedirectUriPolicy.Strict` loosens nothing and is used when you pass `null`.

| Property | Default | Effect |
| --- | --- | --- |
| `AllowHttpOnAnyHost` | `false` | Plain http passes on any host. For development only. |
| `AllowLocalhostName` | `false` | `http://localhost` passes at registration and ignores the port when matching. |

## ClientKind

`Confidential` (has a secret or key) or `Public` (native, desktop or browser app).

---

<!-- nav -->
- Previous: [Dynamic registration and MCP](flows/dynamic-registration.md)
- [Documentation home](README.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)
