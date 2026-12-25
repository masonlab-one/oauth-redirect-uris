# Troubleshooting and FAQ

_Step 6 of 6 in the [reading order](README.md#reading-order)._

## `http://localhost:4200/callback` is refused

RFC 8252 section 8.3 advises `127.0.0.1` or `[::1]` because the name `localhost` can be resolved elsewhere. Register
`http://127.0.0.1:4200/callback` instead, or set `AllowLocalhostName` in development.

## A native app's sign-in fails with a different port each time

Register the loopback redirect once, with or without a port, and use `RedirectUriMatcher` at sign-in: it ignores the
port of http loopback redirects. If your authorization server compares redirect URIs itself, check that it does the
same.

## `com.example.app:/callback` is refused for a server app

Private-use schemes are claimed by an app on a device, which any other app could also claim. They only make sense for
public clients that use PKCE. Mark the client as public, or give the server app an https redirect.

## `myapp://callback` is refused

The scheme must be a reversed domain name you control (`com.example.myapp`), and the redirect has one slash after the
colon: `com.example.myapp:/callback`.

## Why is `https://app.example.com/callback/` not a match for `https://app.example.com/callback`?

Exact matching is the rule in RFC 9700: lenient matching (prefixes, trailing slashes, case) is how several real
token-theft attacks worked. Register the URI the app actually sends.

## Does this replace the checks in OpenIddict or Duende IdentityServer?

No. Those servers still compare the redirect URI with what is stored. Use this package where URIs are stored (your
admin screen or registration endpoint), and use the matcher if you customize how requests are matched.

---

<!-- nav -->
- Previous: [API reference](reference.md)
- [Documentation home](README.md)
