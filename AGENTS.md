# Project Instructions: SchoolSystem API (Backend)

This repository is the .NET backend for the Al-Shorouq School management system, the solution that contains the `School.API` project. It is a separate repository from the Angular front end. The front end is not part of this repo: do not modify it, port it, or scaffold anything for it here.

What the API does today: SuperAdmin sign-in, and content management for the school website (news, achievements, gallery, media). Student, teacher and parent portals are planned, not built.

This file is the working agreement for changes in this repository. The section "Current task: WP-01" applies right now. Everything outside WP-01's scope is a later stage.

## Source of truth

1. The code in this repository is the authoritative reference for endpoints, DTOs, entities, enums, authorization rules, cookie behavior, CSRF behavior and business rules.
2. A document, a prompt, or a front-end integration guide that disagrees with the code is wrong until the code says otherwise. Report the mismatch and stop; do not silently pick one side and continue.
3. Never invent an endpoint, a route, a request payload, a response shape, a DTO field, an entity property, an enum value, a migration or a business rule.
4. If something you need is missing from the code, say what is missing and stop. Do not fill the gap with a plausible guess.

## Commands

Run from the solution root:

```bash
dotnet build
dotnet test
```

- Confirm the real solution and project paths before using them. Do not create a second solution, and do not rename projects.
- Do not start the API yourself: no `dotnet run`, no `dotnet watch`, no F5 or IIS Express, and no `dotnet run --project School.API`. The only process you may start is the isolated test host inside the test project, and only after the isolation check below passes.
- Do not read, copy, print or use the existing local configuration: no `dotnet user-secrets` reads or listings, no `appsettings.Development.json` values, no `launchSettings.json` values, no environment variables from the machine. Local settings can point at the deployed database, and application startup may apply migrations or run seeders, so reusing them is not a safe way to get a running API.
- Never run `dotnet ef database update`, `dotnet ef migrations add`, `dotnet publish`, or any deploy or publish command from Visual Studio or the CLI.

## What must stay unchanged

- Sign-in. The SuperAdmin account, the JWT stored in the `access_token` HttpOnly cookie, the claims and role names, and the token lifetime all stay as they are. Do not add a new login path, change cookie attributes, or switch to a Bearer header or local storage.
- The CSRF/XSRF token flow and the origin validation middleware, including the 403 "Invalid request origin" response. Do not weaken, bypass or re-order these checks.
- Existing CMS endpoints and their DTOs, response shapes and status codes.
- `Post`, `Media` and `PostMedia`. A `Media` belongs to at most one `Post`; the `PostMedia` join table exists by design and is not redundant. Do not convert the relationship to many-to-many, do not remove the join table, and do not create a second `Gallery` record after an upload.
- Identity seeding and role seeding.
- Existing EF Core migrations. Do not edit, delete or add migrations.

## Secrets

- Never put a connection string, JWT signing key, ImageKit key, password, API key, access token or cookie value in source code, `appsettings*.json`, test files, log output, commits, or chat messages.
- Never read a secret value out of existing configuration to make something run. A value you did not need to see is a value you cannot leak.
- Test configuration uses fake values only, defined inside the test project.
- If a step seems to need a real secret, stop and report it instead of looking for one.

## Current task: WP-01 (local read-permission test only)

Goal: prove one authorization rule locally, with fake data, inside an isolated test host, without touching the running system.

The rule under test:

- A parent linked to a student can read that student's record.
- A parent who is not linked to that student cannot read it.

The negative case is a required test, not an afterthought and not a skipped one.

### Boundaries for WP-01

- Backend only. No Angular work, no new screens, no UI changes.
- Local only. No calls to the deployed API or its database (MonsterASP, `alshrouq-api.runasp.net`), no live probing of the site, no requests against production, no third-party services.
- Fake data only: records created by the test itself, in memory or in local test storage. No real student, parent, teacher or staff data, and no copy of production rows.
- No change to sign-in, the auth cookie, CSRF, or origin validation.
- No migration, no schema change, no publish, no deploy.
- No new production code in `School.API` for this task: no `Student.cs`, no `Parent.cs`, no new controller, no new policy, no seed data. The production model for students and parents is a later stage and is not a prerequisite for testing the idea.
- Do not make a test pass by adding production endpoints, entities or data. If the rule cannot be exercised without production code, stop and report what is missing.

### Isolation check before you run anything

Before the first test run, confirm and then report each of these. Do not run the test host until all four hold.

1. The test host cannot reach SQL Server. Its data store is in-memory or test-only, and no SQL Server provider, connection string or local database is configured for it. No real database is created, migrated or written.
2. The test host cannot reach any deployed service: no HTTP client calls to the hosted API, its database, ImageKit or anything else external. Outbound calls stay inside the test process or fail the test.
3. Production startup side effects do not run. Check what `Program` does at startup: if it applies migrations, seeds Identity or roles, loads seed files, or makes network calls, the test host must be built so none of that executes. If you cannot prevent it without changing production code, stop and report; do not change startup code to make the test convenient.
4. Test settings are fake and local: any configuration the test host supplies is defined in the test project, not read from the machine or from `dotnet user-secrets`.

If any of the four cannot be established, stop and report what you checked. A test that passes while pointed at the deployed database is worse than no test.

### What WP-01 proves, and what it does not

- WP-01 proves the authorization rule: inside the isolated test host, with fake data, a linked parent can read the student's record and an unlinked parent cannot.
- WP-01 does not verify the real sign-in, the `access_token` cookie, the CSRF/XSRF flow, origin validation, rate limiting, or how the deployed API behaves. Do not add tests for those flows now, and do not describe a passing WP-01 test as proof that login or the cookie works.
- Where the test host substitutes for the real pipeline, say so. Name what it stands in for (for example, an authenticated identity instead of a real cookie exchange) and what therefore remains unverified in the report.

### Where WP-01 code goes

1. First inspect the solution for an existing test project.
   - If one exists, use it and follow its conventions: test framework, naming, fixtures, folder layout.
   - If none exists, propose one (framework, project name, where it sits in the solution, how it starts the API in isolation) and stop for approval. Do not add a test project unilaterally.
2. WP-01 files live only inside that test project, and at most two of them:
   - Read-permission cases: the linked-parent case and the unlinked-parent case.
   - Test host and fake-data setup: only if it does not fit cleanly in the first file.
3. Test-only stand-ins for a student record and a parent-to-student link stay in the test project. Nothing from the test project gets promoted into `School.API`.

## Out of scope for now

- Creating Admin, Teacher, Student or Parent accounts, and any CRUD for them.
- Extending or redesigning sign-in.
- Fixing the open security items you may notice in the current code, such as forwarded-header handling, Swagger visibility outside Development, CORS policy placement, or the rate limiter. Report them; do not fix them inside a WP-01 change.
- Anything touching the hosted database, the hosting panel, or deployment settings.

## Before you finish

- `dotnet build` succeeds.
- `dotnet test` runs the WP-01 cases in the isolated test host and both the positive and the negative case pass.
- Report: the isolation check results, the files you added or changed, what each test proves, what it does not prove, what the test host substituted for the real pipeline, anything the current code could not express, any mismatch between the code and a front-end or API document, and anything you deliberately left untouched.
- Never report a deploy, a migration, a production check, or a verified login flow as done.

## Documentation boundary

The Angular repository keeps its own `AGENTS.md` and `Backend-Specification.md`. They describe how the front end consumes this API. Do not copy them into this repo, and do not create a second backend specification here. If a claim from those documents matters for a change, verify it against this code first, and report it if the code disagrees.
