# Contributing to Shelfspace

Thanks for your interest! Shelfspace is a small personal homelab project with one maintainer, so please keep expectations relaxed: replies may take a while, and not every idea will fit.

## Before you start

- **Bugs:** open an issue with the bug report template. Include the steps to reproduce and what you expected.
- **Features:** open an issue first to talk it through, before writing code. That saves you from building something that won't be merged.
- **Security problems:** don't open a public issue. Follow [SECURITY.md](SECURITY.md).

## Setting up

Follow [Getting started](README.md#getting-started) in the README. You need the .NET 10 SDK, the Aspire CLI, Node.js and Docker.

## Making a change

1. Fork the repository and create a branch from `main`, named for what it does, for example `fix/avatar-upload` or `feature/games`.
2. Make your change. Follow the existing code: the conventions are written down in [AGENTS.md](AGENTS.md), and the Books feature is the reference for new API features.
3. Add or update tests in `tests/Shelfspace.Server.Tests` for server changes.
4. Check that everything passes:

	```sh
	dotnet build Shelfspace.slnx
	dotnet test --solution Shelfspace.slnx
	dotnet format whitespace Shelfspace.slnx --verify-no-changes
	cd src/Shelfspace.Web && npm ci && npm run build && npm run lint
	```

5. If you changed the API, regenerate the web client types with `npm run api:types` and commit `src/api/schema.d.ts`.
6. Open a pull request and fill in the template. CI must pass before it is merged, and pull requests are squash-merged, so the pull request title becomes the commit message on `main`.

## Labels and release notes

Release notes are generated from merged pull requests, so give each pull request a clear title and one of these labels:

| Label | Section in the release notes |
| --- | --- |
| `breaking` | 💥 Breaking changes |
| `feature` / `enhancement` | ✨ Features |
| `bug` / `fix` | 🐛 Bug fixes |
| `documentation` | 📚 Documentation |
| `dependencies` | 📦 Dependencies |
| `skip-changelog` | Left out of the release notes |

Anything else goes under 🔧 Maintenance.

## Ground rules

- **Formatting:** tabs and LF line endings, UTF-8 without BOM (see `.editorconfig`). YAML and `package-lock.json` use spaces; leave EF Core migrations as generated.
- **No new .NET projects** without discussing it in an issue first.
- **No secrets in the repository.** API keys come from Aspire parameters or user secrets.
- **Keep pull requests focused.** One change per pull request is easier to review.

## License

Shelfspace is licensed under the [AGPL-3.0](LICENSE.txt). By contributing, you agree that your contributions are licensed under the same terms.
