"""Summarize measured rows in two sets of CSVs. Requires only Python 3."""
import argparse
import csv
import math
from pathlib import Path
from statistics import median

METRICS = ("edit_to_reload_start_ms", "assembly_reload_ms", "edit_to_update_ms", "play_entry_ms")


def read_run(path):
    with path.open(encoding="utf-8", newline="") as stream:
        rows = list(csv.DictReader(stream))
    if len(rows) != 12:
        raise ValueError(f"{path}: expected 12 rows")
    for step, row in enumerate(rows, 1):
        if int(row["iteration"]) != step or int(row["warmup"]) != int(step <= 2):
            raise ValueError(f"{path}: unexpected sequence at {step}")
        for key in METRICS:
            value = float(row[key])
            if not math.isfinite(value) or value <= 0:
                raise ValueError(f"{path}: invalid {key}")
        if float(row["edit_to_reload_start_ms"]) + float(row["assembly_reload_ms"]) > float(row["edit_to_update_ms"]) + 0.002:
            raise ValueError(f"{path}: phases exceed total edit time")
    return rows[2:]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--baseline", nargs="+", required=True, type=Path)
    parser.add_argument("--candidate", nargs="+", required=True, type=Path)
    args = parser.parse_args()
    paths = args.baseline + args.candidate
    if len({p.resolve() for p in paths}) != len(paths):
        parser.error("Pass each file only once")
    groups = [[row for path in group for row in read_run(path)]
              for group in (args.baseline, args.candidate)]
    print("Measured rows:", *(len(group) for group in groups))
    print("Metric | Baseline median [min, max] | Candidate median [min, max] | Change")
    print("---|---:|---:|---:")
    metrics = list(METRICS)
    for backend in ("tundra_ms", "compiler_service_ms"):
        if all(r.get(backend) for group in groups for r in group):
            metrics.append(backend)
    for key in metrics:
        values = [[float(r[key]) for r in group] for group in groups]
        cells = [f"{median(v):.1f} [{min(v):.1f}, {max(v):.1f}]" for v in values]
        print(f"{key} | {cells[0]} | {cells[1]} | {(median(values[1])/median(values[0])-1):+.1%}")


if __name__ == "__main__":
    main()
