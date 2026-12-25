# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

## [0.1.0] - 2026-12-25

### Added

- First release of `MasonLab.OAuth.RedirectUris`, targeting .NET 10 and 11: `RedirectUriRules` (registration checks
  after RFC 8252 and RFC 9700, messages, CSP source and CORS origin helpers), `RedirectUriMatcher` (exact matching
  with any port for loopback redirects), `RedirectUriRefusal`, `RedirectUriPolicy` and `ClientKind`.
