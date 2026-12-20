## What does this change?

<!-- A short description. Link the issue it closes, e.g. "Closes #12". -->

## How was it tested?

<!-- New or updated tests, or the steps you followed by hand. -->

## Checklist

- [ ] The pull request has a clear title and a label (`feature`, `bug`, `breaking`, `documentation`, `dependencies` or `skip-changelog`), because the release notes are built from them
- [ ] `dotnet build` and `dotnet test` pass
- [ ] `dotnet format whitespace Shelfspace.slnx --verify-no-changes` passes
- [ ] `npm run build` and `npm run lint` pass (if the web app changed)
- [ ] API types regenerated with `npm run api:types` (if the API changed)
