# Match at sign-in

_Step 3 of 6 in the [reading order](../README.md#reading-order)._

`RedirectUriMatcher.Matches` compares the `redirect_uri` of an authorization request with one registered URI.
RFC 9700 asks for exact string matching, so case, a trailing slash, the default port and the query all count.

There is one exception. A native app that receives the code on a loopback address picks a free port when sign-in
starts, so RFC 8252 section 7.3 lets the port differ. The host, the path and the query must still match exactly.

```mermaid
flowchart LR
    A[Registered and requested URI] --> B{Same text?}
    B -- yes --> M[Match]
    B -- no --> C{Registered is http on a loopback IP?}
    C -- no --> X[No match]
    C -- yes --> D{Same host, path and query; no fragment or user info?}
    D -- yes --> M
    D -- no --> X
```

## Examples

| Registered | Requested | Match |
| --- | --- | --- |
| `https://app.example.com/callback` | `https://app.example.com/callback` | Yes |
| `https://app.example.com/callback` | `https://app.example.com/callback/` | No |
| `https://app.example.com/callback` | `https://app.example.com:443/callback` | No |
| `http://127.0.0.1/callback` | `http://127.0.0.1:51004/callback` | Yes |
| `http://127.0.0.1/callback` | `http://[::1]:51004/callback` | No: register both if the app may use either |
| `http://localhost/callback` | `http://localhost:5000/callback` | Only with `AllowLocalhostName` |

```csharp
var allowed = RedirectUriMatcher.MatchesAny(client.RedirectUris, request.RedirectUri);
```

When nothing matches, show an error page on your own site. Never redirect to the requested URI, not even with an
error, since that is exactly the open redirect the check prevents.

---

<!-- nav -->
- Previous: [Register a client](register-a-client.md)
- [Documentation home](../README.md)
- Next: [Dynamic registration and MCP](dynamic-registration.md)
