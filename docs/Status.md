# Project Status

This page summarizes the current repository status for **IntervalTree.Net**.

## Current State

- The library targets `net8.0`.
- The repository includes a solution with the library project and xUnit test project.
- GitHub Actions CI is configured to restore, build, test, and pack without publishing.
- The test suite includes edge cases and deterministic randomized coverage checked against a brute-force oracle.
- Package metadata and local package dry-run review are in place.

## Release Status

- The NuGet package has not been published.
- NuGet publication is not approved.
- Public release, repository visibility changes, and career-material claims require separate approval.

## Validation Baseline

Before any future release or publication decision, validate the solution with restore, release build, release tests, and package creation from a clean checkout.
