<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/oauth-redirect-uris/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab.OAuth.RedirectUris

[![CI](https://github.com/masonlab-one/oauth-redirect-uris/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/oauth-redirect-uris/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.OAuth.RedirectUris?label=NuGet)](https://www.nuget.org/packages/MasonLab.OAuth.RedirectUris)
[![NuGet downloads](https://img.shields.io/nuget/dt/MasonLab.OAuth.RedirectUris?label=downloads)](https://www.nuget.org/packages/MasonLab.OAuth.RedirectUris)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/oauth-redirect-uris#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/oauth-redirect-uris/)

Decide which OAuth redirect URIs a client may register, and match them at sign-in, the way the standards ask.

Any server that lets admins or apps register OAuth clients has to judge redirect URIs: an admin screen for OpenIddict
or Duende IdentityServer, dynamic client registration, or an MCP server that lets AI clients sign up. The rules are
spread over several RFCs, and the mistakes are open redirects: http on a public host, `user@host` tricks, wildcards,
`javascript:` URIs, or native apps that can't sign in because their loopback port changes every run.

`MasonLab.OAuth.RedirectUris` puts those rules in one place, following
[RFC 8252](https://www.rfc-editor.org/rfc/rfc8252) (OAuth for native apps) and
[RFC 9700](https://www.rfc-editor.org/rfc/rfc9700) (OAuth security best practice).

```csharp
// When a client is registered
if (RedirectUriRules.Check(uri, ClientKind.Public) is { } refusal)
{
    return Results.ValidationProblem(new() { ["redirect_uris"] = [RedirectUriRules.Describe(refusal)] });
}

// When an authorization request arrives
if (!RedirectUriMatcher.MatchesAny(client.RedirectUris, request.RedirectUri)) { /* refuse, never redirect */ }
```

Targets .NET 10 and 11. No dependencies.

## Install

```sh
dotnet add package MasonLab.OAuth.RedirectUris
```

## The rules

| Redirect URI | Confidential client | Public (native) client |
| --- | --- | --- |
| `https://app.example.com/callback` | Yes | Yes |
| `http://127.0.0.1/callback`, `http://[::1]/callback` | Yes, any port at sign-in | Yes, any port at sign-in |
| `com.example.app:/callback` (private-use scheme) | No | Yes |
| `http://app.example.com/callback` | No (unless allowed for development) | No |
| `http://localhost/callback` | No (unless allowed) | No (unless allowed) |
| Fragment, user info, `*`, `javascript:`, `data:`, `file:` | Never | Never |

Matching is an exact, case-sensitive string comparison. The only exception is the port of a loopback redirect, which
RFC 8252 lets a native app choose when sign-in starts.

## What's in it

| Type | What it does |
| --- | --- |
| `RedirectUriRules` | `Check` and `IsAllowed` for registration, `Describe` for the message, plus `SourceOf` (CSP source) and `AsOrigin` (CORS origin). |
| `RedirectUriMatcher` | `Matches` and `MatchesAny` for the authorization request. |
| `RedirectUriRefusal` | Why a URI was refused: ten named reasons. |
| `RedirectUriPolicy` | Loosen the rules for development: http on any host, or the name `localhost`. |

## Documentation

The full guide is on [docs.masonlab.one](https://docs.masonlab.one/packages/oauth-redirect-uris/). Start with
[Getting started](https://github.com/masonlab-one/oauth-redirect-uris/blob/main/docs/getting-started.md).

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/oauth-redirect-uris/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/oauth-redirect-uris/blob/main/LICENSE-APACHE), at your option.

## Contributing

See [CONTRIBUTING.md](https://github.com/masonlab-one/oauth-redirect-uris/blob/main/CONTRIBUTING.md). Security
issues: [SECURITY.md](https://github.com/masonlab-one/oauth-redirect-uris/blob/main/SECURITY.md).
