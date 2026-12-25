# MasonLab.OAuth.RedirectUris documentation

How the package judges redirect URIs, from the moment a client is registered to the authorization request. The project
[README](https://github.com/masonlab-one/oauth-redirect-uris#readme) has the short pitch.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. Every page ends with links to the previous and
next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Install, and both checks in one example. |
| 2 | [Register a client](flows/register-a-client.md) | Checking each redirect URI an admin or an app sends, and what to tell them. |
| 3 | [Match at sign-in](flows/match-at-sign-in.md) | Exact matching, and why loopback redirects ignore the port. |
| 4 | [Dynamic registration and MCP](flows/dynamic-registration.md) | Clients that register themselves, such as AI clients of an MCP server. |
| 5 | [API reference](reference.md) | Every public type and setting. |
| 6 | [Troubleshooting and FAQ](troubleshooting.md) | Refusals that surprise people, and common questions. |

## Terms

- **Confidential client:** a server-side app that can keep a secret.
- **Public client:** a native, desktop or single-page app that cannot keep a secret.
- **Loopback redirect:** `http://127.0.0.1:<port>/...` or `http://[::1]:<port>/...`, served by a native app on the
  user's own machine.
- **Private-use scheme:** a URI scheme an app claims on the device, written as a reversed domain name the app's owner
  controls, such as `com.example.app:/callback`.
