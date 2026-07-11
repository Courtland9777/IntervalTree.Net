# NuGet Readiness

This repository is prepared for a narrow NuGet Trusted Publishing prerelease path for `IntervalTree.Net` `0.1.0-alpha.1`. The package has not been published to NuGet.

## Current Candidate

- Package ID: `IntervalTree.Net`
- Candidate version: `0.1.0-alpha.1`
- Target framework: `net8.0`
- License metadata: MIT license expression
- README packaging: `README.md` is included in the package
- XML documentation: generated and included with the assembly
- SourceLink: enabled for GitHub package source debugging metadata
- Symbol package: `.snupkg` generation is enabled for local pack validation

The `0.1.0-alpha.1` version is intentionally prerelease. It reflects first-candidate package readiness without implying a stable `1.0.0` API or a published package.

## SourceLink and Symbols

SourceLink support is enabled with GitHub repository metadata so locally packed packages include source-control debugging metadata. The package also generates a `.snupkg` symbol package during `dotnet pack`. These settings are validation-only in the current repository state: no package or symbol package is published, and no publication approval is implied.

## Final Release-Candidate Review

Final local release-candidate validation and artifact inspection for `0.1.0-alpha.1` are recorded in [ReleaseCandidateReview.md](ReleaseCandidateReview.md). The Trusted Publishing runbook is recorded in [PublicationRunbook.md](PublicationRunbook.md).

## Local Consumer Smoke Test

Run the external-consumer smoke test from the repository root:

```shell
bash scripts/smoke-test-local-package.sh
```

The script reads the current package version from the library project, packs `IntervalTree.Net` to a temporary local package source under `/tmp`, creates a temporary `net8.0` console consumer under `/tmp`, installs the package from the local source, and runs a small program that constructs an interval tree, adds intervals, performs a point query, and performs an overlap query. The temporary package source and consumer project are cleaned up after success and retained after failure for diagnosis.

## Package ID Check

On 2026-07-11, the exact flat-container check was run:

```shell
curl -fsS https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json
```

The endpoint returned HTTP 404. For this flat-container endpoint, that indicates no exact package ID was found there at the time of the check. This is not a reservation and is not the final pre-publish check.

## Trusted Publishing Publication Gate

Publication is approved only through `.github/workflows/nuget-publish.yml`, run manually with `workflow_dispatch`, after NuGet.org Trusted Publishing policy configuration. The prior manual API-key path has been replaced. Do not create or use a NuGet API key, and do not create a GitHub secret containing a NuGet API key, unless Trusted Publishing is unavailable or blocked and source-of-truth is updated again.

The NuGet.org Trusted Publishing policy must use:

- Repository owner: `Courtland9777`
- Repository: `IntervalTree.Net`
- Workflow file: `nuget-publish.yml`
- Environment: `nuget-release`

NuGet's Trusted Publishing documentation says the workflow file value should be the file name only, not the `.github/workflows/` path.

The workflow must be run manually, must recheck exact package ID availability immediately before publishing, and must fail closed if any build, test, smoke-test, package-inspection, NuGet availability, Trusted Publishing login, package push, or symbol push step fails. No GitHub release or git tag is part of this path.

After any publication attempt, source-of-truth follow-up is required before making any public or career-material claim.
