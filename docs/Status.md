# Project Status

This page summarizes the current repository status for **IntervalTree.Net**.

## Current State

- The library targets `net8.0`.
- The repository includes a solution with the library project and xUnit test project.
- GitHub Actions CI is configured to restore, build, test, and pack without publishing.
- The test suite includes edge cases and deterministic randomized coverage checked against a brute-force oracle.
- Package metadata, SourceLink, XML documentation, README packaging, and `.snupkg` symbol generation are in place.
- The current package metadata uses prerelease version `0.1.0-alpha.1`.
- `IntervalTree.Net` `0.1.0-alpha.1` is published on NuGet as a prerelease package.
- Publication used GitHub Actions Trusted Publishing with OIDC rather than a stored NuGet API key.
- Post-publication verification confirmed NuGet flat-container/package availability and external `net8.0` consumer install validation.

## Release Status

- Published NuGet version: `0.1.0-alpha.1`.
- No stable version is published or implied.
- No GitHub release or git tag exists for this package.
- No additional NuGet version is approved.
- No broad release automation or API-key secret publication path is approved.
- Production-proven, thread-safe, benchmarked high-performance, broad adoption/download, enterprise/commercial-use, and primary-portfolio-anchor claims are not approved.

## Validation Baseline

Before any future release or publication decision, validate the solution with restore, release build, release tests, package creation, local consumer smoke testing, and package artifact inspection from a clean checkout. Future versions require separate approval.
