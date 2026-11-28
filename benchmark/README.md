# Benchmark

Measures how often the evidence engine names the real hidden cause.

```
docker compose up -d db
cd backend
ConnectionStrings__Database="Host=localhost;Port=5432;Database=hackathon;Username=hackathon;Password=hackathon" \
Data__Directory="$PWD/../data" \
dotnet run --project tests/Hackathon.Benchmark [-- --verbose] [-- --with-claude-baseline]
```

Writes `results.md` and `results.json` here. `--verbose` prints the top hypotheses for every miss; `--with-claude-baseline` also asks Claude alone (needs `Claude__ApiKey`, makes 100 billed API calls).

## How cases are built

`tests/Hackathon.Benchmark/CaseGenerator.cs` creates 100 synthetic patients, 25 per hidden-cause type, from a fixed random seed:

| Cause | Injected as | Correct when the top hypothesis blames |
|---|---|---|
| Cascade | drug A causes a labelled effect, drug B indicated for that effect is started, then B causes a new finding | A and B |
| Interaction | a DDInter *Major* pair started together, followed by labelled effects | both drugs |
| Burden | 2-3 drugs with a summed anticholinergic burden of 3 or more, followed by anticholinergic findings | every contributing drug |
| Unreported substance | a curated substance (plus its partner drug if it needs one) hidden from the record, followed by its toxidrome | the hidden substance |

Every case also gets 2-3 unrelated long-term background drugs, 0-2 unrelated symptoms and a misleading working diagnosis.

## Limits, said plainly

- Cases are generated from the same knowledge base the engine uses, so this measures whether the reasoning finds a cause hidden among noise, not whether the knowledge base is medically complete.
- The scenario assumptions (background drugs taken for months or years, causes started recently) are realistic but are also what the engine's timing rule uses.
- The naive baseline blames one drug, so it can never be right for multi-drug causes or unreported substances; it shows why single-drug thinking fails, not a strong competitor. The Claude-alone baseline is the fair comparison.
