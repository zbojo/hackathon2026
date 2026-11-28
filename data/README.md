# Data

All patient data in this project is synthetic. The drug knowledge base is built from public research datasets plus small curated tables.

## Layout

| Path | Committed | Content |
|---|---|---|
| `raw/` | no | downloaded source files; recreate with `python3 -I tools/build_seed.py --download` |
| `seed/*.csv.gz` | yes | knowledge base loaded into PostgreSQL on API startup; output of `tools/build_seed.py` |
| `curated/*.csv` | yes | tables we wrote by hand from the literature; every row or table cites its source |
| `demo-cases/*.json` | yes | synthetic patient cases (see `demo-cases/README.md`) |

Rebuild the seed after changing a curated table: `python3 -I tools/build_seed.py`. Output is byte-identical when nothing changed.

## Seed tables

| File | Rows | Built from |
|---|---|---|
| `drugs.csv.gz` | ~2.4k | SIDER drug names + ATC codes, DDInter drug names, ACB scores from `curated/anticholinergic_burden.csv` |
| `effects.csv.gz` | ~4.8k | MedDRA preferred terms (UMLS CUI + name) used by SIDER side effects and indications |
| `drug_effects.csv.gz` | ~141k | SIDER side effects (preferred terms); `frequency` = mean of SIDER's lower/upper bound from label tables, highest non-placebo value, empty when the label gives no number |
| `drug_indications.csv.gz` | ~14k | SIDER indications (preferred terms); used to detect prescribing cascades |
| `interactions.csv.gz` | ~179k | DDInter drug–drug interactions, highest level per pair; `Unknown` level dropped |

Drug ids are lower-case slugs of the name (`St. John's Wort` → `st-john-s-wort`), so the same drug from SIDER and DDInter joins on the id.

## Sources and licences

| Source | Version / access | Licence | Notes |
|---|---|---|---|
| [SIDER](http://sideeffects.embl.de/) | 4.1, downloaded 2026-11-28 | Creative Commons Attribution-ShareAlike 4.0, as stated on the SIDER download page | Kuhn M et al. The SIDER database of drugs and side effects. Nucleic Acids Res 2016;44:D1075-9. Side effect names are MedDRA terms; MedDRA itself is licensed by the MSSO. |
| [DDInter](http://ddinter.scbdd.com/) | downloaded 2026-11-28 | Creative Commons Attribution-NonCommercial-ShareAlike 4.0 | Xiong G et al. DDInter: an online drug-drug interaction database. Nucleic Acids Res 2022;50:D1200-7. Non-commercial use only. |
| Anticholinergic Cognitive Burden scale | `curated/anticholinergic_burden.csv` | published scale | Boustani M et al. Impact of anticholinergics on the aging brain. Aging Health 2008;4:311-20, and the 2012 ACB list update (Aging Brain Care). |
| Toxidromes and unreported substances | `curated/toxidromes.csv`, `curated/unreported_substances.csv` | our own tables | Each row cites its clinical source in the `reference` column. |

Because DDInter is non-commercial and SIDER is share-alike, the derived seed files fall under the same terms: fine for this hackathon prototype, not for commercial use.
