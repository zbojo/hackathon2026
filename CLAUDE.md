# Read Between The Pills — team Everybody Lies

Hackathon 2026, Challenge #2 "Dr. House": find the hidden, non-obvious cause behind symptoms that look like an obvious diagnosis.
Our domain: adverse drug reactions. The system analyses a patient's medications, symptom timeline and labs, rejects the obvious diagnosis and finds the drug-related cause: a prescribing cascade, a drug–drug interaction, cumulative burden (for example anticholinergic), or a substance the patient did not report.
See README.md for the product description, the API contract and who works on what.

ASP.NET Core (.NET 10) backend with Clean Architecture, Angular 22 frontend, PostgreSQL 17. Everything runs in Docker.

## Domain principles

- **Facts come from data, never from the LLM.** Drug effects, interactions, frequencies and signal strength are read from the database (SIDER, DDInter, OFFSIDES/TWOSIDES, FAERS, ATC, ACB scale). The LLM only ranks hypotheses, argues about them and writes the explanation, always over evidence the deterministic engine returned. Never let the LLM invent a drug effect or a number.
- **Every conclusion carries its evidence chain.** Each step names its source (dataset and record, timeline event, score) so the UI can show it and a judge can check it.
- **The obvious hypothesis is always stated and then tested.** The output contains the rejected hypotheses with the reason each one was rejected.
- **Decision support, not diagnosis.** The UI and API responses say so; do not word anything as a definitive medical diagnosis.
- All patient data is synthetic (Synthea or hand-made demo cases). Never add real patient data to the repo.
- Dataset licences differ (several are academic-only). Record the source and licence of every imported dataset in `data/README.md`.

## Repository layout

```
backend/
  Hackathon.slnx
  Directory.Build.props          shared settings: net10.0, nullable, warnings as errors
  src/
    Hackathon.Domain/            entities, value objects, domain rules; no dependencies
    Hackathon.Application/       use cases, interfaces (ports), DTOs; depends on Domain only
    Hackathon.Infrastructure/    EF Core + Npgsql, external services; implements Application interfaces
    Hackathon.Api/               HTTP endpoints, DI composition root; references Application + Infrastructure
  tests/
    Hackathon.UnitTests/         xUnit tests for Domain and Application
    Hackathon.Benchmark/         console app: 100 generated cases, accuracy report into benchmark/
frontend/                        Angular app (project name `web`)
  src/app/
    core/                        singletons: API services, interceptors, guards
    shared/                      reusable components, pipes, directives
    features/<feature>/          one folder per feature, lazy loaded from app.routes.ts
data/                            dataset import notes, sources and licences (data/README.md), demo cases
docker-compose.yml               db + api + web
.env.example                     copy to .env; ports and DB credentials
benchmark/                       benchmark results and how to run it
tools/build_seed.py              builds data/seed from SIDER, DDInter and data/curated
infra/azure-setup.sh             creates the Azure resources; reads .azure.local.env (not committed)
.github/workflows/               ci.yml: build + test; deploy.yml: push to main → Azure
```

## Deployment

Azure for Students, region `polandcentral` (the subscription only allows francecentral, italynorth, germanywestcentral, denmarkeast, polandcentral).

- Azure Container Apps: `ca-hackathon2026-web` (public, nginx), `ca-hackathon2026-api` (internal only; nginx forwards `/api` to it via the `API_URL` env var).
- Azure Database for PostgreSQL Flexible Server, B1ms, in `rg-hackathon2026`. The connection string is a Container App secret.
- Images go to `ghcr.io/zbojo/hackathon2026-api` and `-web`. `deploy.yml` builds them on every push to `main` and logs in to Azure with OIDC.

## Architecture rules

- Dependencies point inward only: Api → Infrastructure → Application → Domain. Domain never references any other project or framework package.
- Application defines interfaces (for example `IUserRepository`); Infrastructure implements them. The Api never talks to `AppDbContext` directly.
- Each layer registers its own services in its `DependencyInjection.cs` (`AddApplication`, `AddInfrastructure`).
- EF Core entity configuration lives in `Infrastructure/Persistence/Configurations` as `IEntityTypeConfiguration<T>` classes; `AppDbContext` picks them up automatically.
- All HTTP endpoints sit under `/api`. `/health` is the health check, including the DB connection.
- Frontend: standalone components, signals, `inject()`; HTTP calls only through services in `core/`, always to a relative `/api/...` URL (the dev proxy or nginx forwards them).
- Package versions are pinned exactly. Stay on .NET 10 (LTS) packages; 11.x packages do not support net10.0.

## Clean code rules

General:
- Small, single-purpose classes and methods. If a method needs a comment to explain what its parts do, split it into well-named methods.
- Names say what something is in domain terms (`PrescribingCascade`, `NaranjoScore`, `AdverseEffect`), not `Helper`, `Manager`, `Utils`, `Data`.
- No magic numbers or strings: thresholds and scores are named constants or configuration.
- No dead code, no commented-out code, no `TODO` without a clear next step.
- Keep the build free of warnings (warnings are errors in the backend).

Backend (C#):
- One public type per file; the file name matches the type name.
- Application is organised by feature: `Application/<Feature>/` holds that feature's commands/queries, handlers, DTOs and interfaces (for example `Application/CaseAnalysis/`).
- DTOs and value objects are `record`s; entities keep their invariants and expose behaviour, not public setters everywhere.
- The analysis engine is built from small independent analyzers behind one interface (for example `IHypothesisAnalyzer` implemented by `PrescribingCascadeAnalyzer`, `InteractionAnalyzer`, `AnticholinergicBurdenAnalyzer`, `TimelineCausalityAnalyzer`, `UnreportedSubstanceAnalyzer`). Each analyzer is pure logic over its inputs and has unit tests.
- Async all the way, with `CancellationToken` passed through.
- Endpoints stay thin: map the request, call the application layer, map the result. Errors are returned as ProblemDetails.
- External services (Claude API, openFDA, RxNav) sit behind interfaces in Application and are implemented in Infrastructure; API keys come from configuration, never from code.

Frontend (Angular):
- One feature per folder under `features/`; components are standalone and use signals, `inject()`, `input()`/`output()` and the new control flow (`@if`, `@for`).
- Split container components (load data, hold state) from presentational components (inputs in, outputs out, no services).
- API response types live in `core/models/` and match the backend DTOs exactly; no `any`.
- Styles stay in the component's `.scss`; shared variables in `styles.scss`.

## Commands

Full stack in Docker (from repo root, after `cp .env.example .env`):

```
docker compose up -d --build     # web http://localhost:4200, api http://localhost:5080, db localhost:5432
docker compose down              # add -v to also delete DB data
```

Local development:

```
cd backend && dotnet build Hackathon.slnx && dotnet test Hackathon.slnx
cd backend && dotnet run --project src/Hackathon.Api          # http://localhost:5080
cd frontend && npm install && npm start                       # http://localhost:4200, proxies /api to :5080
cd frontend && npm run build && npx ng test --watch=false
```

Run `docker compose up -d db` to start only Postgres for local development. Angular 22 needs Node.js ≥ 22.22.3 or ≥ 24.15.0.

Port 5000 is avoided on purpose: macOS AirPlay Receiver uses it.

## Git workflow

- `main`: production, deployed from here.
- `integration`: shared branch; personal work is merged here first via pull request.
- `develop/<name>`: personal branches (`develop/martin`, `develop/markus`). There is no plain `develop` branch; Git cannot hold `develop` next to `develop/<name>`.

## Rules for Claude

- **No attribution in commits or pull requests.** Never add `Co-Authored-By`, "Generated with Claude Code" or any other AI or tool credit to commit messages, PR titles or PR descriptions.
- **Ask before every push.** Commit locally when asked, but always ask for confirmation before `git push`, including force pushes and pushing new branches.
- **Write clean, structured code** following the clean code rules above. Before finishing, re-read the change and remove anything not needed for the task.
- **No history comments in code.** Do not write comments about who changed something, when, or what it used to be (`// fixed by…`, `// changed from X to Y`, `// added for ticket…`, `// removed old logic`). That belongs in Git history.
- **Comments only explain meaning.** Write a comment only when the code cannot say it by itself: why a decision was made, a non-obvious business rule, a constraint. Prefer clear names over comments.
- Before finishing a change, build and run the tests for the side you touched (backend and/or frontend).
- Never commit `.env` or any secrets.
