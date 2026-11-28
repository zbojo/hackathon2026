# Read Between The Pills

**Team Everybody Lies** · Hackathon 2026 · Challenge #2 "Dr. House"

> *"You're four diagnoses deep because you were looking for a disease. The cause is the patient's medication, and one pill they never told you about."*

## ▶ Live demo

**[ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io](https://ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io)**

Open a case straight on House's whiteboard:

| Patient | Obvious diagnosis | Hidden cause |
|---|---|---|
| [Fever and agitation in a 7-year-old boy](https://ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io/cases/atropine-eye-drops/analysis) | Viral infection | Atropine eye drops nobody mentioned |
| [Palpitations and weakness in a 78-year-old woman](https://ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io/cases/amlodipine-furosemide-cascade/analysis) | Heart failure | Prescribing cascade: amlodipine → oedema → furosemide → low potassium |
| [Tremor, sweating and agitation in a 34-year-old woman](https://ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io/cases/ssri-st-johns-wort/analysis) | Panic attack | Serotonin syndrome from unreported St John's wort |
| [New confusion and falls in an 81-year-old man](https://ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io/cases/elderly-anticholinergic-burden/analysis) | Alzheimer's dementia | Anticholinergic burden of three prescribed drugs and an OTC sleep aid |
| [Muscle pain and dark urine in a 69-year-old man](https://ca-hackathon2026-web.ambitiousgrass-e0609ff1.polandcentral.azurecontainerapps.io/cases/simvastatin-clarithromycin/analysis) | Post-viral myalgia | Simvastatin + clarithromycin interaction |

The first load can take up to 30 seconds while the app wakes up.

## The idea

Adverse drug reactions are among the most common causes of hospital admissions, especially in older patients on five or more medications, and they are routinely mistaken for a new disease. Read Between The Pills takes a patient's medications, symptom timeline and labs, states the obvious diagnosis, tears it down, and finds the hidden drug-related cause with a step-by-step evidence chain.

It looks for four kinds of hidden cause:

1. **Prescribing cascade.** Drug A causes a side effect, the side effect is read as a new disease and treated with drug B, which causes the next problem. Example: amlodipine → ankle oedema → furosemide → low potassium → arrhythmia.
2. **Drug–drug interaction.** Each drug is fine alone; the combination is not.
3. **Cumulative burden.** Several mild drugs add up, for example anticholinergic burden in an elderly patient: confusion, falls, racing heart.
4. **"Everybody lies": the unreported substance.** When the symptoms form a known pattern (serotonin syndrome, anticholinergic toxidrome, …) that nothing in the record explains, the system infers what the patient probably did not report (St John's wort, OTC sleep aids, eye drops, grapefruit, alcohol) and tells the doctor which questions to ask.

How it maps to the judging criteria:

| Criterion | Weight | Our answer |
|---|---|---|
| Accuracy in finding the hidden cause | 35 % | Deterministic analyzers over real drug datasets + a **benchmark**: 100 synthetic patients with a known injected hidden cause and noise, **57 % top-1 / 86 % top-3** (single-drug baseline: 0 %), see `benchmark/` |
| Overcoming bias & hypotheses | 25 % | **Junior vs. House**: Junior states the obvious diagnosis, House attacks every hypothesis; the **House whiteboard** crosses them out live with the reason |
| Explainability | 20 % | **Evidence chain** where every link has a source: drug label (SIDER), report statistics (FAERS), timeline event, Naranjo causality score |
| Technical execution | 20 % | Clean Architecture .NET API, Angular, PostgreSQL, Docker, CI/CD to Azure, all deployed |

This is a decision-support prototype on synthetic data, not a medical diagnosis tool.

### Data sources

| Dataset | Used for |
|---|---|
| SIDER | drug → adverse effects from drug labels, with frequency |
| openFDA FAERS (API) | real-world adverse event reports, signal strength (PRR / ROR) |
| OFFSIDES / TWOSIDES (nSIDES) | off-label side effects and side effects of drug pairs |
| DDInter | drug–drug interactions with severity |
| RxNorm (RxNav API) | normalising drug names |
| WHO ATC, Anticholinergic Burden Scale, Beers criteria | drug classes, burden scores, risky drugs in the elderly |
| Synthea | synthetic patients with medications, labs and timelines |

Sources and licences of everything we import are listed in `data/README.md`.

## Architecture

```
Angular (web)  ──/api──▶  .NET API  ──▶  PostgreSQL (drug knowledge base + patients)
                              │
                              ├─ deterministic analyzers: cascades, interactions, burden, timeline + Naranjo, unreported substance
                              └─ Claude API: Junior / House reasoning and the written explanation, only over evidence from the analyzers
```

Repository layout, architecture and coding rules are in [CLAUDE.md](CLAUDE.md).

## Running it

Requirements: Docker, .NET 10 SDK, Node.js ≥ 22.22.3 or ≥ 24.15.0.

```
cp .env.example .env
docker compose up -d --build        # web http://localhost:4200, api http://localhost:5080
```

Local development with hot reload:

```
docker compose up -d db                                     # only Postgres
cd backend && dotnet run --project src/Hackathon.Api        # http://localhost:5080
cd frontend && npm install && npm start                     # http://localhost:4200
```

Tests: `cd backend && dotnet test Hackathon.slnx` and `cd frontend && npx ng test --watch=false`.

## Create your own scenario

Besides the five demo patients you can write your own patient and see if House finds the hidden cause.

1. On the case list, click **+ Create your own scenario**. To change an existing case instead, open it and click **Use as template**.
2. Fill in the patient: title, age, sex and the main complaint.
3. Add the medications. Type a few letters of the drug and pick it from the list; only drugs from the list can be analysed. Untick **Patient told the doctor** for something the patient hides: the analysis never sees it and has to work it out.
4. Add the timeline: what happened and when. For symptoms and lab findings pick a **medical term** from the list (for example "Oedema peripheral"). The analysis only reads events that have a term, so write one finding per event.
5. Add lab results if you want; they are optional.
6. Click **Save scenario**, then **Ask House →**.

Your scenarios are marked "Your scenario" on the case list and are kept when the app restarts. Only the browser that created a scenario lists it; share its link to show it to someone else. Only your own scenarios can be deleted; the demo cases come from `data/demo-cases/`. Use made-up patients only, never real patient data.

## Git workflow

Work on your own branch (`develop/martin`, `develop/markus`) → pull request to `integration` → pull request to `main`. Every merge to `main` deploys to Azure.

## API contract

Implemented and live; frontend models in `frontend/src/app/core/models/` match it exactly. Enums are camelCase strings, dates are `YYYY-MM-DD`.

| Endpoint | Returns |
|---|---|
| `GET /api/cases?ids=` | `[{ id, title, age, sex, chiefComplaint, isCustom }]`: every demo case plus the custom scenarios whose ids are listed (comma-separated). The browser remembers the ids of the scenarios it created, so on the public deployment nobody sees anyone else's scenarios |
| `GET /api/cases/{id}` | the summary fields plus `medications[]` (`drug, drugId, dose, start, end, reportedByPatient`), `events[]` (`date, type: symptom\|lab\|diagnosis\|prescription, description, term`), `labs[]` (`date, name, value, unit, referenceLow, referenceHigh`) |
| `POST /api/cases` | creates a scenario: the body is a full case without `id` and `isCustom`. `201` with the stored case (id `custom-…`), or `400` ValidationProblem with `errors` keyed by field, for example `medications[0].drugId`. Drug ids and terms must exist in the knowledge base, and at least one symptom or lab event needs a `term` |
| `DELETE /api/cases/{id}` | `204`; only scenarios created in the app can be deleted (`403` for demo cases) |
| `POST /api/cases/{id}/analysis` | the analysis below |
| `GET /api/drugs?search=` | `[{ id, name, anticholinergicBurden }]`, for writing case files and scenarios |
| `GET /api/terms?search=` | `["Oedema", ...]`, valid MedDRA terms for `events[].term` |

`end`, `term`, `referenceLow` and `referenceHigh` may be `null`. A medication with `reportedByPatient: false` is what the patient did not tell the doctor: the analysis never sees it and has to infer it. The five files in `data/demo-cases/` are complete examples.

`POST /api/cases/amlodipine-furosemide-cascade/analysis` (real response, shortened to two hypotheses and four evidence steps):

```json
{
  "obviousHypothesis": {
    "title": "Peripheral oedema, suspected heart failure",
    "confidence": null,
    "reasoning": null
  },
  "hypotheses": [
    {
      "title": "Peripheral oedema, suspected heart failure",
      "kind": "disease",
      "status": "rejected",
      "score": 0,
      "rejectionReason": "\"Prescribing cascade: Amlodipine → Oedema peripheral → Furosemide → Hypokalaemia, Muscular weakness, Fatigue\" explains 4 of 6 findings with sourced evidence; the working diagnosis was made without considering medication as the cause."
    },
    {
      "title": "Prescribing cascade: Amlodipine → Oedema peripheral → Furosemide → Hypokalaemia, Muscular weakness, Fatigue",
      "kind": "cascade",
      "status": "confirmed",
      "score": 0.8944444444444444,
      "suspectedDrugIds": [
        "amlodipine",
        "furosemide"
      ],
      "explainedFindings": [
        "Oedema peripheral",
        "Hypokalaemia",
        "Muscular weakness",
        "Fatigue"
      ],
      "evidence": [
        {
          "step": "Amlodipine started 2026-01-10",
          "source": "timeline",
          "reference": "medication:amlodipine"
        },
        {
          "step": "Oedema peripheral is a labelled side effect of amlodipine",
          "source": "SIDER",
          "reference": "C0085649"
        },
        {
          "step": "Bilateral ankle swelling recorded 2026-02-14",
          "source": "timeline",
          "reference": "event:Symptom:2026-02-14"
        },
        {
          "step": "Furosemide is indicated for Oedema peripheral and was started 2026-02-14 to treat it",
          "source": "SIDER",
          "reference": "C0085649"
        }
      ],
      "rejectionReason": null,
      "questionsForPatient": [],
      "cascade": [
        {
          "type": "drug",
          "label": "Amlodipine"
        },
        {
          "type": "adverseEffect",
          "label": "Oedema peripheral"
        },
        {
          "type": "drug",
          "label": "Furosemide"
        },
        {
          "type": "adverseEffect",
          "label": "Hypokalaemia"
        },
        {
          "type": "adverseEffect",
          "label": "Muscular weakness"
        },
        {
          "type": "adverseEffect",
          "label": "Fatigue"
        }
      ]
    }
  ],
  "questionsForPatient": [],
  "verdict": null,
  "disclaimer": "Decision support on synthetic data, not a medical diagnosis."
}
```

- `kind`: `disease`, `adverseEffect`, `cascade`, `interaction`, `burden`, `unreportedSubstance`.
- `status`: `confirmed` (at most one), `rejected` (with `rejectionReason`), `open`.
- `score`: 0 to 1.
- `evidence[].source`: `timeline`, `SIDER`, `DDInter`, `naranjo`, `ACB`, `toxidrome`, `junior`.
- `cascade` is `null` except for `kind: "cascade"`, where it lists the chain in order (`drug` and `adverseEffect` nodes); the UI draws it as a graph.
- `obviousHypothesis` is Junior's diagnosis with a `confidence` when Claude is configured; without Claude it is the first working diagnosis in the case and `confidence`, `reasoning` and `verdict` are `null`.

### AI layer: Junior and House

Junior backs the team's working diagnosis (or proposes one) with a confidence; House reviews the engine's evidence, writes why each disease hypothesis fails and gives the verdict. Which hypothesis is confirmed, the scores and the evidence always come from the deterministic engine; the prompts forbid adding facts, mechanisms or treatment advice.

The provider is picked from the configured key:

| Key (`.env` for Docker, `__` form for a local run or Azure secret) | Provider |
|---|---|
| `ANTHROPIC_API_KEY` / `Claude__ApiKey` | Claude `claude-opus-5-5` |
| `PERUN_API_KEY` / `Perun__ApiKey` | PERUN supercomputer, TU Košice (`gpt-oss-120b`, OpenAI-compatible API); key from start.telit-hackathon2026.com |
| neither | evidence only: `confidence`, `reasoning` and `verdict` are `null` |

If the provider fails or answers with unusable JSON, the analysis falls back to evidence only instead of failing.

## Who does what

Each task has a prompt you can paste into Claude Code from the repo root. Work through them in order; tick them off here when done.

### Martin: data, analysis engine, API

- [x] **M1. Domain model and database**
  > Read CLAUDE.md and README.md. Design the domain model and PostgreSQL schema for Read Between The Pills: drugs (with ATC code and anticholinergic burden score), adverse effects, drug→effect links with frequency and source, drug–drug interactions with severity, patients, medications (with `reportedByPatient`), timeline events and lab results. Implement entities in Hackathon.Domain, EF Core configurations in Infrastructure/Persistence/Configurations, and the first migration. Add unit tests for domain rules.
- [x] **M2. Import the drug datasets**
  Done: `tools/build_seed.py` → `data/seed/`, SIDER + DDInter (all ~2.4k drugs, not trimmed to 300); RxNorm normalisation skipped, drug ids are name slugs.
  > Read CLAUDE.md. Write an import for SIDER, DDInter (or TWOSIDES), the WHO ATC classes and the Anticholinergic Burden Scale into our PostgreSQL schema. Normalise drug names to RxNorm. Keep it to the ~300 most common drugs so it stays fast. Document each source, version and licence in data/README.md. Check licences before downloading and tell me if something is not allowed.
- [x] **M3. Analysis engine**
  Done: Naranjo is a shared scorer used by every analyzer instead of a separate analyzer; added an AdverseEffectAnalyzer for single-drug causes.
  > Read CLAUDE.md and the API contract in README.md. In Application/CaseAnalysis implement independent analyzers behind one interface: PrescribingCascadeAnalyzer, InteractionAnalyzer, AnticholinergicBurdenAnalyzer, TimelineCausalityAnalyzer (Naranjo score) and UnreportedSubstanceAnalyzer. Each returns hypotheses with an evidence chain whose every step names its source. Pure logic, fully unit-tested, no LLM.
- [x] **M4. Analysis endpoint with Junior vs. House**
  > Read CLAUDE.md and the API contract in README.md. Implement GET /api/cases, GET /api/cases/{id} and POST /api/cases/{id}/analysis. Add a Claude API client behind an interface in Application (implementation in Infrastructure, API key from configuration). "Junior" states the obvious diagnosis from symptoms only; "House" receives the analyzers' evidence and must reject or confirm each hypothesis with a reason. The LLM may only use evidence the analyzers returned. Return exactly the contract shape.
- [x] **M5. Benchmark**
  Done: results in `benchmark/results.md` (57 % top-1, 86 % top-3 over 100 cases). Cases are generated from our own seed data instead of Synthea; misspelled drug names were left out because cases use drug ids.
  > Read CLAUDE.md. Build a benchmark that generates 100 synthetic patients (base them on Synthea output) and injects one known hidden cause into each (cascade, interaction, burden or unreported substance), plus noise: unrelated symptoms, missing labs, misspelled drug names. Run our analysis and a plain-LLM baseline over them and report top-1 and top-3 accuracy per cause type as JSON and a markdown table.

### Markus: frontend, demo cases, presentation

- [x] **K1. Case list and patient detail**
  > Read CLAUDE.md and the API contract in README.md. Create the TypeScript models in core/models matching the contract, a CasesService in core/, and a mock that returns two sample cases until the backend is ready. Build features/cases with a case list and a patient detail page showing medications (highlight unreported ones) and a vertical timeline of events.
- [x] **K2. House whiteboard**
  > Read CLAUDE.md and the API contract in README.md. Build features/analysis with a "House whiteboard": a whiteboard-style board that shows the obvious hypothesis first, then reveals each hypothesis one by one and crosses out the rejected ones with their rejection reason (animated, like a marker strike-through), ending on the confirmed hidden cause. Presentational components only take inputs; the container calls the analysis endpoint.
- [x] **K3. Evidence chain and cascade graph**
  > Read CLAUDE.md and the API contract in README.md. Show the confirmed hypothesis as an evidence chain (step → step → conclusion, each step with its source badge: SIDER, FAERS, timeline, Naranjo). For cascade hypotheses draw a small graph drug → side effect → new prescription → next side effect. Add the "Questions to ask the patient" panel.
- [x] **K4. Hero demo cases** (`data/demo-cases/`)
  > Read CLAUDE.md and README.md. Write 5 hand-made demo cases as JSON in data/demo-cases/, each with a convincing obvious diagnosis and a hidden drug cause: atropine eye drops (anticholinergic toxicity), amlodipine→furosemide cascade, SSRI + unreported St John's wort (serotonin syndrome), elderly patient with high anticholinergic burden incl. an OTC sleep aid, and a statin + clarithromycin interaction (myopathy). Base every medical fact on a citable source and list it in the case file.
- [x] **K5. Pitch** (`docs/pitch.md`)
  > Read README.md. Draft a 3-minute pitch for Read Between The Pills: hook, the 78-year-old patient demo flow (Junior's obvious diagnosis → House whiteboard → cascade → "everybody lies" twist → evidence chain), the benchmark slide, and how we score on each judging criterion.

### Together

- Agree the API contract above before starting M4 and K1.
- Junior and House prompts (M4) reviewed by both.
- Rehearse the demo on the deployed Azure version, not localhost.
