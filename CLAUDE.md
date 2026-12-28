# Alibite

Web app where I log meals and symptoms to find out what my stomach tolerates. One user, runs on my home server.
I am building it to learn .NET and Angular. No deadline. `SPEC.md` says what the app should do.
Code, API, UI text, commits and docs are in English.
The name is `Alibite` in code and `alibite` for the repo.

## Decisions

- Backend: .NET 10 (LTS), ASP.NET Core Web API, EF Core
- Database: PostgreSQL, latest stable
- Frontend: Angular 22, TypeScript
- Tests: xUnit against a real PostgreSQL through Testcontainers, Angular's default tooling in the frontend, Playwright for the full flow
- Hosting: Docker Compose. Build and test: GitHub Actions
- One backend. No microservices, no Kubernetes.

## Architecture

I care a lot about separation of concerns and dependency injection. Tell me when a responsibility ends up in the wrong layer.

- Controller: receives the call, validates its shape, returns the response. No business logic, no database access.
- Service: business rules. Knows nothing about HTTP.
- Data access: services use EF Core's `DbContext` directly, since it already is a repository and unit of work. No generic repository on top.
- Add a specific repository when the same query is needed in several places, or grows large enough to hide the business rule.
- Analysis: `TriggerAnalyzer` takes meals and symptoms and returns suspects. No database, no HTTP, so it can be tested with made-up data and replaced later.
- External APIs, such as Livsmedelsverket, sit behind an interface of our own.
- The API accepts and returns DTOs, never database entities.
- Folders by feature (`Meals/`, `Symptoms/`, `Analysis/`), with the layers inside.
- Angular: components display, services fetch data and hold state.

## If the app is released later

It is only for me now but may be released. Do not build for that in advance, but tell me when a choice becomes expensive to change.

- No `UserId` yet. When there is a second user, add `OwnerId` to `Food` (empty means shared) and `UserId` to `Meal`, `Symptom`, `Day`, `Experiment` and `Tolerance`.
- The display name lives in one place in the code.
- The log is health data with extra protection under GDPR: consent, export and deletion are needed before release.
- Depending on what the app claims to do, it may count as a medical device. Check before release.
- Also check the name, the licences for food data and the source of every FODMAP level.

## Current patterns

The project started in December 2026. Much sample code online is older.

- Call Angular's `get_best_practices` before new Angular code, and follow it when it conflicts with habit.
- Look things up in Microsoft Learn when unsure what applies to .NET 10.
- Check the latest stable version before adding a package, and say why the package is needed.

## Commands

Fill in once the project exists: start everything, run all tests, run a single test.

## Good to know

- `food-log.md` is health data. Use it locally as test data, never commit it.
- The app is only reachable from home or over VPN while it is just for me.

## Commits

- Use Conventional Commits: `type: short description`, such as `feat: add meal endpoint`.
- Types: `feat` (new feature), `fix` (bug fix), `docs`, `test`, `refactor` (same behaviour, tidier code), `chore` (setup and maintenance).
- Write in English, start with a verb, use lower case, no full stop, at most 72 characters.
- When I ask for a commit message, read `git diff --staged` and suggest one message with one sentence on why that type fits. I run the commit myself.
- If the staged changes do two unrelated things, say so and suggest how to split them.

## Starting a session

- Read `SPEC.md` and `git log --oneline`. Say in two sentences where we are, then suggest one next step.
- If the next step builds on code I haven't gone through yet, offer a short walkthrough first.
