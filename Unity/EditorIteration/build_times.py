"""Read editor-specific build diagnostics. Never combine unlike backend timers."""
import csv
from pathlib import Path
import re


def extract(folder):
    folder = Path(folder)
    with (folder / "Sample/iteration.csv").open() as stream:
        rows = list(csv.DictReader(stream))
    log = (folder / "editor.log").read_text(encoding="utf-8", errors="replace")
    if len(rows) != 12 or "PM complete" not in log:
        raise ValueError("Incomplete run")
    for row in rows:
        n = row["iteration"]
        start, end = f"PM edit {n}\n", f"PM sample {n},"
        if log.count(start) != 1 or log.count(end) != 1:
            raise ValueError(f"Missing or ambiguous log markers in iteration {n}")
        section = log.split(start)[1].split(end)[0]
        build = re.findall(r"Tundra build success \(([0-9.]+) seconds\)", section)
        rpc = re.findall(r"Request finished .*?Compiler/Build - 200 [^\n]*? ([0-9.]+)ms", section)
        row["tundra_ms"] = str(round(float(build[0]) * 1000)) if len(build) == 1 else ""
        row["compiler_service_ms"] = f"{float(rpc[0]):.3f}" if len(rpc) == 1 else ""
    return rows
