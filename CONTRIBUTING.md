# Contributing to IntervalTree.Net

Thank you for your interest in contributing to **IntervalTree.Net**.  This library aims to provide a minimal, high‑quality interval tree implementation for .NET backend applications.  Please read the following guidelines before submitting code, documentation, or issue reports.

## Local Development Setup

1. Install the [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0).  The project targets `net8.0` and requires a modern C# compiler.
2. Clone the repository:
   ```bash
   git clone https://github.com/your‑username/IntervalTree.Net.git
   cd IntervalTree.Net
   ```
3. Restore dependencies and build the project:
   ```bash
   dotnet restore IntervalTree.Net.sln
   dotnet build IntervalTree.Net.sln --configuration Release --no-restore
   ```
4. Run tests to verify your environment:
   ```bash
   dotnet test IntervalTree.Net.sln --configuration Release --no-build
   ```

## Build and Test Instructions

- **Building**: Use `dotnet build IntervalTree.Net.sln --configuration Release` to compile the library and test project.  The library project includes no external dependencies.
- **Testing**: All new features must include unit tests.  Tests should be added to the existing xUnit project under `tests/IntervalTree.Net.Tests/`.  Run `dotnet test IntervalTree.Net.sln --configuration Release` to execute the test suite.
- **Package validation**: Use `dotnet pack src/IntervalTree.Net/IntervalTree.Net.csproj --configuration Release --no-build` to create a local package for inspection.  Do not publish packages from local validation.
- **Continuous Integration**: Pull requests and pushes to `master` run restore, build, test and pack validation.  The workflow does not publish packages or require secrets.

## Coding Style

- **Modern C#**: Write idiomatic C# 12 code.  Prefer expression‑bodied members where appropriate, pattern matching, and records for immutable data.
- **Clarity over brevity**: Use `var` only when the type is obvious from the right hand side.  Avoid single‑letter variable names except in very small scopes.
- **Immutability**: Where possible, prefer immutable data structures and readonly fields.  The `Interval<TPoint>` type is a `readonly record struct` and should remain so.
- **Exceptions**: Throw `ArgumentException` when inputs are invalid (e.g. an interval where `End` < `Start`).  Do not silently fix or coerce invalid input.
- **Half‑open semantics**: All interval operations must respect half‑open semantics `[Start, End)`.  Do not introduce inclusive end points or closed intervals.
- **No unnecessary dependencies**: The library should remain free of external dependencies.  Do not add references to ORMs, logging frameworks, or UI libraries.

## Proposing Changes

1. **Discuss first**: For any significant change (new features, API changes, behaviour changes), open an issue to discuss the proposal.  Clearly explain the problem you are solving and why it aligns with the project’s goals.
2. **Fork and branch**: Fork the repository and create a topic branch for your change:
   ```bash
   git checkout -b feature/my‑feature
   ```
3. **Write tests**: Add or update unit tests to cover your change.  Without tests, your pull request will not be accepted.
4. **Document**: Update `docs/API.md`, `docs/Examples.md`, or other relevant documentation.  The API documentation must remain consistent with the implementation.
5. **Keep scope small**: This library is intentionally focused on one‑dimensional interval queries.  Do not add features for persistence, multithreading, multi‑dimensional indexing, or UI integration.
6. **Submit a pull request**: Push your branch to your fork and open a pull request against `master`.  The maintainers will review your code and provide feedback.
7. **Address feedback**: Respond to review comments promptly.  If requested changes are minor, push additional commits.  If the discussion leads to significant changes, consider closing the pull request and resubmitting once consensus is reached.

## Philosophy on Scope

IntervalTree.Net is a backend library.  Its purpose is to provide a precise, predictable interval tree implementation with a minimal surface area.  To maintain that vision:

- **No scope creep**: Resist the temptation to add unrelated features such as serialization, database persistence, UI helpers, or thread synchronization.  Such features belong in higher‑level libraries built on top of this package.
- **Predictable semantics**: The public API should remain small and stable.  When in doubt, favour explicit, simple methods over magic behaviour.
- **Performance matters**: Changes should not degrade the `O(log n + k)` performance of queries and should minimize allocations.  Avoid reflection and dynamic code generation.

## Reporting Issues

When reporting a bug, please include:

- A concise description of the problem.
- Steps to reproduce (preferably including a small code snippet).
- The expected behaviour and the actual behaviour.
- The version of .NET you are using and any other relevant environment information.

---

We appreciate your help making **IntervalTree.Net** better!  By following these guidelines, you will help us maintain a clean, reliable, and well‑documented library.
