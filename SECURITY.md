# Security policy

## Supported versions

Shelfspace has no releases yet. Only the latest commit on `main` gets security fixes.

## Reporting a vulnerability

Please **don't** report security problems in a public issue.

Use GitHub's [private vulnerability reporting](https://github.com/alanoic/Shelfspace/security/advisories/new) instead. Include:

- what the problem is and what an attacker could do with it,
- the steps or a proof of concept to reproduce it,
- the commit or version you tested.

This is a hobby project with one maintainer, so there is no fixed response time, but reports are taken seriously and you'll get a reply as soon as possible. You'll be credited in the fix unless you'd rather not be.

## Running Shelfspace safely

Shelfspace is meant for a home network. If you expose it to the internet:

- put it behind a reverse proxy that terminates HTTPS,
- set a strong `POSTGRES_PASSWORD` in `.env` and never publish the PostgreSQL port,
- turn off the API reference with `ApiReference__Enabled=false` if you don't need it,
- keep API keys (Google Books, OMDb) in Aspire parameters, `.env` or user secrets, never in `appsettings.json`.
