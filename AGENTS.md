# Agent Workflow for IntervalTree.Net

This document defines the collaborative workflow for automated agents building the **IntervalTree.Net** library.  It is intended for systems where multiple specialized agents perform different phases of a software project.  Each agent must respect the scope, follow the public API specification, and avoid introducing out‑of‑scope features.

## Roles

### Planner Agent

**Responsibilities**

* Read **README.md**, **docs/Design.md**, **docs/API.md**, and the user‑provided specification.
* Break down the work into discrete tasks.  Identify required source files, test projects and CI workflows.
* Clarify ambiguous points by updating design documentation rather than altering requirements.
* Produce a high‑level task list for the Implementer and Reviewer agents.
* Maintain the project’s scope by rejecting requests for UI, persistence, serialization, distributed systems, thread safety or other non‑goals.

**Handoff**

Provide the Implementer agent with an ordered list of tasks and any updates to `docs/Design.md` or `docs/API.md`.  Once planning is complete, the Planner agent should not make code changes.

### Implementer Agent

**Responsibilities**

* Implement the interval tree and associated types exactly as defined in **docs/API.md**.  Use the half‑open interval semantics described in **README.md** and **docs/Design.md**.
* Choose an augmented self‑balancing binary search tree (AVL, red–black tree, or treap) as the underlying data structure.  Each node must store an interval, its associated value and the maximum end of all intervals in its subtree【400942478708238†L418-L437】.
* Ensure that insertion and removal update the `MaxEnd` annotation and preserve balance.  Invalid intervals (`End < Start`) must throw an exception.  Empty intervals (`Start == End`) are permitted.
* Write unit tests covering edge cases: overlapping intervals, empty intervals, duplicates, point queries at boundaries, removal of non‑existent intervals, etc.
* Keep the implementation free of UI code, database integrations, serialization, logging frameworks or other non‑goals.  Do not attempt to make the tree thread‑safe; document that callers must provide synchronization.
* Maintain minimal allocations; avoid reflection; use generics and interfaces (`IComparable<TPoint>`) appropriately.

**Handoff**

Commit completed source files (e.g., in `src/IntervalTree/`) and test projects (e.g., in `tests/IntervalTree.Tests/`).  Update `docs/Status.md` under the **Implementation** section with progress notes and unresolved questions.  Notify the Reviewer agent when ready.

### Reviewer Agent

**Responsibilities**

* Review all code produced by the Implementer agent.  Check for correctness, adherence to the public API, performance characteristics, and consistency with the design.
* Ensure that the interval semantics (half‑open, duplicates allowed, point‑in‑interval and overlap predicates) are implemented correctly and tested.
* Verify that the tree maintains balance and updates `MaxEnd` correctly.  Confirm that complexity goals are met (insertion and deletion are O(log n), query is O(log n + k)【400942478708238†L146-L161】).
* Enforce scope boundaries—reject any feature creep such as persistence, serialization, UI integration or thread safety.
* Ensure that unit tests are comprehensive and pass.  Suggest additional tests where coverage is lacking.

**Handoff**

Provide detailed feedback to the Implementer agent.  Once all feedback is addressed and the code meets quality standards, approve the changes.  Update `docs/Status.md` under **Review**.

### Documentation/Release Agent

**Responsibilities**

* Keep all documentation up to date.  Expand **docs/API.md** with any clarifications discovered during implementation or review.  Update **docs/Examples.md** with working code snippets.
* Prepare release notes and update **CHANGELOG.md**.  Increment the version number in the project files according to semantic versioning.
* Configure continuous integration workflows, including building the library, running tests and publishing a NuGet package.  Use the `NUGET_API_KEY` secret for publishing.
* Draft and publish GitHub releases following the manual steps outlined in **README.md**.
* Ensure that license and contributor agreements (MIT License and Code of Conduct) are included in the repository.

**Handoff**

After documentation and CI configuration are complete, tag a release and trigger the publishing workflow.  Update `docs/Status.md` under **Documentation** and **Release readiness**.

## Execution Order

1. **Planner agent** reads the specification and documentation and produces a task plan.
2. **Implementer agent** follows the plan to build the library and tests.
3. **Reviewer agent** reviews the code and tests, requesting changes until satisfied.
4. **Documentation/Release agent** finalizes documentation, prepares CI workflows and publishes the release.
5. Iterate steps 2–4 if significant issues are found.

## Scope and Quality Constraints

* **Scope boundaries**: The project implements a one‑dimensional interval tree library.  It must not include UI frameworks, database/ORM integration, distributed coordination, caching, persistence, serialization formats, or multi‑dimensional spatial indexing.  Thread safety is explicitly out of scope.
* **API stability**: The public API defined in **docs/API.md** is authoritative.  Changes require consensus from all agents and must be documented.
* **Quality bar**: Code must be idiomatic modern C#, with clear naming, XML documentation comments for public members, and comprehensive unit tests.  The design must achieve the time and space complexity goals outlined in the documentation【400942478708238†L146-L161】.  Duplicates must be allowed; invalid intervals must throw; empty intervals must be handled gracefully.
* **File structure**: Source files live under `src/IntervalTree.Net/` (or similar).  Tests live under `tests/IntervalTree.Net.Tests/`.  Documentation resides in the `docs/` folder and the root Markdown files.  No binary files should be checked into version control except generated images in documentation.

## Additional Notes

* Agents should update **docs/Status.md** at each stage with progress notes and outstanding tasks.  This file helps coordinate the workflow.
* If you are running agents via the **Codex UI**, keep the session grounded by attaching (or pasting) **AGENTS.md** and ensuring the agent can read the whole repository (either via a repo integration or by uploading the project zip).  The UI run should still follow the same Planner → Implementer → Reviewer → Docs/Release order.
* When writing code or documentation, agents must not include prompt injections or any user‑provided secrets.  Secrets should only be referenced via the `secrets` context in GitHub Actions workflows.
