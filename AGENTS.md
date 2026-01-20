# IntervalTree.Net project guidance

## Working conventions

- **Language & version**: All code must target **.NET 8**. Avoid obsolete APIs and prefer modern C# features.
- **Structure**: The solution consists of two projects – a library (`IntervalTree.Net`) and an xUnit test project (`IntervalTree.Net.Tests`).
- **Formatting**: After generating or editing C# files, run `dotnet format` to apply the `.editorconfig` rules automatically.
- **Build & tests**: Always run `dotnet build` followed by `dotnet test` in the solution root before proposing changes.
- **Documentation**: Public APIs must include XML documentation comments. Extended usage instructions belong in `docs/`.
- **Validation**: If unit tests fail, fix the implementation before continuing. Do not ignore test failures.
