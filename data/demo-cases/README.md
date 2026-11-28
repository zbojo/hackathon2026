# Hero demo cases

Five hand-made, fully synthetic patients for the live demo and as fixed test cases for the analysis engine. No real patient data.

| File | Obvious diagnosis | Hidden drug cause | Kind |
|---|---|---|---|
| `01-atropine-eye-drops.json` | Viral infection | Anticholinergic toxicity from atropine eye drops | unreportedSubstance |
| `02-amlodipine-furosemide-cascade.json` | Heart failure with a new arrhythmia | Amlodipine → oedema → furosemide → hypokalaemia | cascade |
| `03-ssri-st-johns-wort.json` | Panic attack | Serotonin syndrome: sertraline + unreported St John's wort | unreportedSubstance |
| `04-elderly-anticholinergic-burden.json` | Alzheimer's dementia | Anticholinergic burden (ACB 12) incl. an OTC sleep aid | burden |
| `05-simvastatin-clarithromycin.json` | Post-viral myalgia | Rhabdomyolysis from simvastatin + clarithromycin | interaction |

## Format

The top-level fields (`id`, `title`, `age`, `sex`, `chiefComplaint`, `medications`, `events`, `labs`) have exactly the shape of `GET /api/cases/{id}` in the README API contract, so the backend can seed them as they are.

The other fields are not part of the API response:

- `expected`: the ground truth for tests and the benchmark: obvious diagnosis, hidden cause, `kind`, the culprit drugs, the hypotheses that should be rejected (with the reason) and the questions for the patient.
  In case 03 St John's wort is deliberately missing from `medications`; the engine has to infer it.
- `keyFacts`: every medical claim the case relies on, each pointing to entries in `sources`.
- `sources`: the citable references (guideline, drug label, peer-reviewed paper).

The frontend mock (`frontend/src/app/core/mock/mock-cases.ts`) mirrors cases 01 and 02 until the backend serves them.
