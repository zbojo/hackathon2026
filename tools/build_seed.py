#!/usr/bin/env python3
"""Builds the knowledge-base seed CSVs in data/seed/ from SIDER, DDInter and our curated tables.

Usage: python3 -I tools/build_seed.py [--download]
Raw files live in data/raw/ (not committed). Only the Python standard library is used.
"""

import csv
import gzip
import io
import re
import sys
import urllib.request
from collections import defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
RAW = ROOT / "data" / "raw"
CURATED = ROOT / "data" / "curated"
SEED = ROOT / "data" / "seed"

SIDER_URL = "http://sideeffects.embl.de/media/download/"
SIDER_FILES = ["meddra_all_se.tsv.gz", "meddra_freq.tsv.gz", "meddra_all_indications.tsv.gz", "drug_names.tsv", "drug_atc.tsv"]
DDINTER_URL = "http://ddinter.scbdd.com/static/media/download/ddinter_downloads_code_{}.csv"
DDINTER_CODES = "ABDHLMNPRSV"

INTERACTION_LEVEL_RANK = {"Minor": 1, "Moderate": 2, "Major": 3}
PREFERRED_TERM = "PT"


def drug_id(name: str) -> str:
    return re.sub(r"[^a-z0-9]+", "-", name.lower()).strip("-")


def download() -> None:
    RAW.mkdir(parents=True, exist_ok=True)
    targets = [(SIDER_URL + f, RAW / f) for f in SIDER_FILES]
    targets += [(DDINTER_URL.format(c), RAW / f"ddinter_{c}.csv") for c in DDINTER_CODES]
    for url, path in targets:
        if not path.exists():
            print(f"downloading {url}")
            urllib.request.urlretrieve(url, path)


def read_tsv(name: str):
    path = RAW / name
    opener = gzip.open if name.endswith(".gz") else open
    with opener(path, "rt", encoding="utf-8") as handle:
        yield from csv.reader(handle, delimiter="\t")


def read_csv(path: Path):
    with open(path, encoding="utf-8", newline="") as handle:
        yield from csv.DictReader(handle)


def write_csv(name: str, header: list[str], rows) -> int:
    SEED.mkdir(parents=True, exist_ok=True)
    rows = sorted(rows)
    # mtime=0 keeps the archive byte-identical between runs, so unchanged data does not show up in Git.
    with gzip.GzipFile(SEED / name, "wb", mtime=0) as archive, io.TextIOWrapper(archive, encoding="utf-8", newline="") as handle:
        writer = csv.writer(handle, lineterminator="\n")
        writer.writerow(header)
        writer.writerows(rows)
    print(f"{name}: {len(rows)} rows")
    return len(rows)


def build() -> None:
    validate_curated_shape()
    stitch_to_drug = {row[0]: drug_id(row[1]) for row in read_tsv("drug_names.tsv")}
    drug_names = {drug_id(row[1]): row[1] for row in read_tsv("drug_names.tsv")}

    atc_codes = defaultdict(set)
    for stitch, atc in read_tsv("drug_atc.tsv"):
        if stitch in stitch_to_drug:
            atc_codes[stitch_to_drug[stitch]].add(atc)

    effects = {}
    drug_effects = {}
    for stitch, _, _, term_type, cui, name in read_tsv("meddra_all_se.tsv.gz"):
        if term_type == PREFERRED_TERM and stitch in stitch_to_drug:
            effects[cui] = name
            drug_effects[(stitch_to_drug[stitch], cui)] = None

    for row in read_tsv("meddra_freq.tsv.gz"):
        stitch, placebo, lower, upper, term_type, cui = row[0], row[3], row[5], row[6], row[7], row[8]
        key = (stitch_to_drug.get(stitch), cui)
        if term_type != PREFERRED_TERM or placebo == "placebo" or key not in drug_effects:
            continue
        frequency = (float(lower) + float(upper)) / 2
        if frequency > 0:
            drug_effects[key] = max(frequency, drug_effects[key] or 0)

    indications = set()
    for row in read_tsv("meddra_all_indications.tsv.gz"):
        stitch, term_type, cui, name = row[0], row[4], row[5], row[6]
        if term_type == PREFERRED_TERM and stitch in stitch_to_drug:
            effects.setdefault(cui, name)
            indications.add((stitch_to_drug[stitch], cui))

    interactions = {}
    for code in DDINTER_CODES:
        for row in read_csv(RAW / f"ddinter_{code}.csv"):
            level = INTERACTION_LEVEL_RANK.get(row["Level"])
            if level is None:
                continue
            a, b = drug_id(row["Drug_A"]), drug_id(row["Drug_B"])
            drug_names.setdefault(a, row["Drug_A"])
            drug_names.setdefault(b, row["Drug_B"])
            pair = tuple(sorted((a, b)))
            interactions[pair] = max(level, interactions.get(pair, 0))

    burden = {drug_id(r["drug"]): int(r["score"]) for r in read_csv(CURATED / "anticholinergic_burden.csv")}
    for drug in burden:
        drug_names.setdefault(drug, drug)

    substances = list(read_csv(CURATED / "unreported_substances.csv"))
    for row in substances:
        drug_names.setdefault(row["substance"], row["substance"])

    validate_curated_terms(set(effects.values()))

    level_names = {rank: name for name, rank in INTERACTION_LEVEL_RANK.items()}
    write_csv("drugs.csv.gz", ["id", "name", "atc_codes", "anticholinergic_burden"],
              [(d, n, ";".join(sorted(atc_codes[d])), burden.get(d, 0)) for d, n in drug_names.items()])
    write_csv("effects.csv.gz", ["cui", "name"], effects.items())
    write_csv("drug_effects.csv.gz", ["drug_id", "effect_cui", "frequency"],
              [(d, c, "" if f is None else f"{f:.4f}") for (d, c), f in drug_effects.items()])
    write_csv("drug_indications.csv.gz", ["drug_id", "effect_cui"], indications)
    write_csv("interactions.csv.gz", ["drug_a", "drug_b", "level"],
              [(a, b, level_names[level]) for (a, b), level in interactions.items()])


def validate_curated_shape() -> None:
    for path in sorted(CURATED.glob("*.csv")):
        with open(path, encoding="utf-8", newline="") as handle:
            rows = list(csv.reader(handle))
        bad = [number for number, row in enumerate(rows, start=1) if len(row) != len(rows[0])]
        if bad:
            sys.exit(f"{path.name}: rows {bad} do not have {len(rows[0])} columns (quote fields that contain commas)")


def validate_curated_terms(known_terms: set[str]) -> None:
    missing = [term for row in read_csv(CURATED / "toxidromes.csv")
               for term in row["symptoms"].split("|") if term not in known_terms]
    if missing:
        sys.exit(f"toxidromes.csv uses terms that are not SIDER preferred terms: {missing}")


if __name__ == "__main__":
    if "--download" in sys.argv:
        download()
    build()
