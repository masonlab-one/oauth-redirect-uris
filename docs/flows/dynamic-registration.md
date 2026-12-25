# Dynamic registration and MCP

_Step 4 of 6 in the [reading order](../README.md#reading-order)._

With dynamic client registration (RFC 7591) no admin looks at a new client: the client posts its own metadata. The
MCP authorization spec uses it so that AI clients can sign up to an MCP server on their own. Every redirect URI in that
request should pass the same rules, and a refusal answers with the `invalid_redirect_uri` error from RFC 7591
section 3.2.2.

```mermaid
sequenceDiagram
    participant Client as AI client or native app
    participant Server as Registration endpoint
    participant Rules as RedirectUriRules
    Client->>Server: POST /register {redirect_uris, token_endpoint_auth_method}
    Server->>Rules: Check(each uri, kind)
    alt every URI passes
        Server-->>Client: 201 with client_id
    else one is refused
        Server-->>Client: 400 invalid_redirect_uri with the reason
    end
```

```csharp
app.MapPost("/register", (RegistrationRequest request) =>
{
    // "none" means the client has no secret: a public client.
    var kind = request.TokenEndpointAuthMethod == "none" ? ClientKind.Public : ClientKind.Confidential;
    foreach (var uri in request.RedirectUris)
    {
        if (RedirectUriRules.Check(uri, kind) is { } refusal)
        {
            return Results.BadRequest(new
            {
                error = "invalid_redirect_uri",
                error_description = RedirectUriRules.Describe(refusal),
            });
        }
    }

    // Store the client, then return its client_id.
    return Results.Created();
});
```

Desktop AI clients usually register a loopback redirect such as `http://127.0.0.1/callback` and pick the port at
sign-in, which `RedirectUriMatcher` accepts.

---

<!-- nav -->
- Previous: [Match at sign-in](match-at-sign-in.md)
- [Documentation home](../README.md)
- Next: [API reference](../reference.md)
