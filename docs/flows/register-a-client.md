# Register a client

_Step 2 of 6 in the [reading order](../README.md#reading-order)._

`RedirectUriRules.Check` runs when a client is created or edited, for every redirect URI. It returns `null` when the
URI may be stored, or the first reason it may not.

```mermaid
flowchart TD
    A[Redirect URI as typed] --> B{Contains *?}
    B -- yes --> W[Wildcard]
    B -- no --> C{Absolute, scheme written out, no padding?}
    C -- no --> N[NotAbsolute]
    C -- yes --> D{Fragment or user info?}
    D -- yes --> F[Fragment / UserInfo]
    D -- no --> E{Scheme}
    E -- https --> OK[Allowed]
    E -- http --> H{Loopback IP?}
    H -- yes --> OK
    H -- localhost --> L[LocalhostName unless the policy allows it]
    H -- other host --> HN[HttpNotLoopback unless the policy allows it]
    E -- javascript, data, file, ... --> U[UnsafeScheme]
    E -- anything else --> P{Public client?}
    P -- no --> PC[PrivateSchemeForConfidentialClient]
    P -- yes --> R{Reverse-domain and one slash?}
    R -- yes --> OK
    R -- no --> PR[PrivateSchemeNotReverseDomain / PrivateSchemeWithAuthority]
```

## Example

```csharp
RedirectUriRules.Check("https://app.example.com/callback", ClientKind.Confidential);   // null
RedirectUriRules.Check("http://127.0.0.1/callback", ClientKind.Public);                // null
RedirectUriRules.Check("com.example.app:/callback", ClientKind.Public);                // null
RedirectUriRules.Check("com.example.app:/callback", ClientKind.Confidential);          // PrivateSchemeForConfidentialClient
RedirectUriRules.Check("http://app.example.com/callback", ClientKind.Confidential);    // HttpNotLoopback
RedirectUriRules.Check("https://*.example.com/callback", ClientKind.Confidential);     // Wildcard
```

## What to tell the person

`RedirectUriRules.Describe(refusal)` returns one English sentence, such as "Plain http is accepted only on a loopback
address (127.0.0.1 or [::1])." To translate, switch on the `RedirectUriRefusal` value instead.

## Development

Web clients in development often run on `http://localhost:4200` or a machine name. Allow that only there:

```csharp
var policy = new RedirectUriPolicy
{
    AllowHttpOnAnyHost = environment.IsDevelopment(),
    AllowLocalhostName = environment.IsDevelopment(),
};
```

## Browser origins

A browser client also lists the origins allowed to call your token endpoint. `RedirectUriRules.AsOrigin` accepts only
an origin (`https://app.example.com`, a trailing slash allowed) and returns it in lower case. `SourceOf` gives the
Content-Security-Policy source of a redirect URI, for a `form-action` list.

---

<!-- nav -->
- Previous: [Getting started](../getting-started.md)
- [Documentation home](../README.md)
- Next: [Match at sign-in](match-at-sign-in.md)
