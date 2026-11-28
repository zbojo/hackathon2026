# Demo cases

One JSON file per synthetic patient. The API loads every `*.json` here on startup and replaces the stored cases, so the files are the single source of truth. See `atropine-eye-drops.json` for a full example.

| Field | Meaning |
|---|---|
| `id` | URL-safe id, same as the file name |
| `expectedHiddenCause` | drug id of the real cause; used only by the benchmark, never shown to the analysis |
| `medications[].drugId` | drug id from the knowledge base: lower-case name with non-letters as `-` (`St. John's Wort` → `st-john-s-wort`) |
| `medications[].reportedByPatient` | `false` for what the patient did not tell the doctor: the analysis never sees it and has to infer it |
| `events[].type` | `symptom`, `lab`, `diagnosis` (the doctors' working diagnosis, i.e. the obvious lead) or `prescription` |
| `events[].term` | MedDRA preferred term as used in SIDER (`Tachycardia`, `Vision blurred`, `Confusional state`); symptoms and labs need it to be analysed |

Dates are `YYYY-MM-DD`. Look up valid terms with `GET /api/terms?search=...`, and drug ids with `GET /api/drugs?search=...`.
