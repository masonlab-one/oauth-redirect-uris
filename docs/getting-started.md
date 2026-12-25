# Getting started

_Step 1 of 6 in the [reading order](README.md#reading-order)._

## 1. Install

```sh
dotnet add package MasonLab.OAuth.RedirectUris
```

There is nothing to register: the rules are static methods.

## 2. Check a redirect URI when a client is registered

```csharp
using MasonLab.OAuth.RedirectUris;

var kind = client.IsPublic ? ClientKind.Public : ClientKind.Confidential;
var policy = new RedirectUriPolicy { AllowHttpOnAnyHost = environment.IsDevelopment() };

foreach (var uri in client.RedirectUris)
{
    if (RedirectUriRules.Check(uri, kind, policy) is { } refusal)
    {
        errors.Add($"{uri}: {RedirectUriRules.Describe(refusal)}");
    }
}
```

Store each URI exactly as it was typed. Matching later compares the text.

## 3. Match the redirect URI of an authorization request

```csharp
if (!RedirectUriMatcher.MatchesAny(client.RedirectUris, request.RedirectUri, policy))
{
    // Show an error page. Never redirect to a URI that did not match.
}
```

## How the two checks fit

```mermaid
sequenceDiagram
    participant Admin as Admin or app
    participant Server as Your authorization server
    participant Rules as RedirectUriRules
    participant Matcher as RedirectUriMatcher
    participant User as User's browser
    Admin->>Server: Register client with redirect URIs
    Server->>Rules: Check(uri, kind, policy)
    Rules-->>Server: null, or a RedirectUriRefusal
    Server-->>Admin: Saved, or the reason from Describe
    User->>Server: /authorize?redirect_uri=...
    Server->>Matcher: MatchesAny(registered, requested)
    Matcher-->>Server: true or false
    Server-->>User: Redirect with the code, or an error page
```

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [Register a client](flows/register-a-client.md)
