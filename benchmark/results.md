# Benchmark results

100 synthetic patients, 25 per hidden-cause type, random seed 2026. 
A guess is correct when it blames every culprit drug of the injected cause. Cells show top-1 / top-3 accuracy.

| Method | Overall | Cascade | Interaction | Burden | UnreportedSubstance |
|---|---|---|---|---|---|
| Read Between The Pills (evidence engine) | 57% / 84% | 80% / 100% | 56% / 92% | 52% / 68% | 40% / 76% |
| Baseline: blame the newest drug | 0% / 0% | 0% / 0% | 0% / 0% | 0% / 0% | 0% / 0% |
