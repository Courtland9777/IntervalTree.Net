# NuGet Readiness

This repository has completed the narrow NuGet Trusted Publishing prerelease path for `IntervalTree.Net` `0.1.0-alpha.1`. The package is published on NuGet.org as a prerelease package, and no stable release is implied.

## Current Published Prerelease

- Package ID: `IntervalTree.Net`
- Published version: `0.1.0-alpha.1`
- Target framework: `net8.0`
- License metadata: MIT license expression
- README packaging: `README.md` is included in the package
- XML documentation: generated and included with the assembly
- SourceLink: enabled for GitHub package source debugging metadata
- Symbol package: `.snupkg` generation is enabled and the Trusted Publishing workflow published symbols

The `0.1.0-alpha.1` version is intentionally prerelease. It does not imply a stable `1.0.0` API, production readiness, broad adoption, benchmarked high-performance behavior, or thread safety.

## SourceLink and Symbols

SourceLink support is enabled with GitHub repository metadata so packages include source-control debugging metadata. The package also generates a `.snupkg` symbol package during `dotnet pack`. The `0.1.0-alpha.1` package and symbol package were published through the Trusted Publishing workflow.

## Final Release-Candidate Review

Final local release-candidate validation and artifact inspection for `0.1.0-alpha.1` are recorded in [ReleaseCandidateReview.md](ReleaseCandidateReview.md). The Trusted Publishing workflow record and future publication boundaries are recorded in [PublicationRunbook.md](PublicationRunbook.md).

## Local Consumer Smoke Test

Run the external-consumer smoke test from the repository root:

```shell
bash scripts/smoke-test-local-package.sh
```

The script reads the current package version from the library project, packs `IntervalTree.Net` to a temporary local package source under `/tmp`, creates a temporary `net8.0` console consumer under `/tmp`, installs the package from the local source, and runs a small program that constructs an interval tree, adds intervals, performs a point query, and performs an overlap query. The temporary package source and consumer project are cleaned up after success and retained after failure for diagnosis.

## NuGet Publication Verification

On 2026-07-11, post-publication verification confirmed:

- The NuGet flat-container index for `intervaltree.net` returned HTTP 200 and listed `0.1.0-alpha.1`.
- The exact package download endpoint returned HTTP 200.
- A temporary external `net8.0` consumer installed `IntervalTree.Net` `0.1.0-alpha.1` from NuGet.org.
- External consumer verification passed for construction, interval adds, point query, and overlap query behavior.

## Trusted Publishing Boundary

The completed `0.1.0-alpha.1` publication used `.github/workflows/nuget-publish.yml`, run manually with `workflow_dispatch`, after NuGet.org Trusted Publishing policy configuration. The prior manual API-key path has been replaced. Do not create or use a NuGet API key, and do not create a GitHub secret containing a NuGet API key, unless Trusted Publishing is unavailable or blocked and source-of-truth is updated again.

The NuGet.org Trusted Publishing policy must use:

- Repository owner: `Courtland9777`
- Repository: `IntervalTree.Net`
- Workflow file: `nuget-publish.yml`
- Environment: `nuget-release`

NuGet's Trusted Publishing documentation says the workflow file value should be the file name only, not the `.github/workflows/` path.

The workflow is manual-only and must fail closed if any build, test, smoke-test, package-inspection, Trusted Publishing login, package push, or symbol push step fails. No GitHub release or git tag is part of this path.

No additional NuGet version, GitHub release, git tag, stable release, broad release automation, or API-key secret path is approved by this document. Future versions require separate approval.
