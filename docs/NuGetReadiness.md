# NuGet Readiness

This repository is prepared for local prerelease-candidate package inspection only. The package has not been published to NuGet, and NuGet publication is not approved.

## Current Candidate

- Package ID: `IntervalTree.Net`
- Candidate version: `0.1.0-alpha.1`
- Target framework: `net8.0`
- License metadata: MIT license expression
- README packaging: `README.md` is included in the package
- XML documentation: generated and included with the assembly

The `0.1.0-alpha.1` version is intentionally prerelease. It reflects first-candidate package readiness without implying a stable `1.0.0` API or a published package.

## Package ID Check

On 2026-07-11, the exact flat-container check was run:

```shell
curl -fsS https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json
```

The endpoint returned HTTP 404. For this flat-container endpoint, that indicates no exact package ID was found there at the time of the check. This is not a reservation and is not the final pre-publish check.

## Remaining Gates

- PR 2: add consumer install smoke-test automation using a locally packed package.
- PR 3: add a publication runbook only after publication is separately approved.
- Immediately before any separately approved publish action, recheck exact package ID availability.
- Do not create NuGet API keys, GitHub secrets, tags, GitHub releases, publish workflows, or package uploads in this readiness PR.
