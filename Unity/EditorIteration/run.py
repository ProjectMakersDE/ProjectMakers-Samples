"""Run an isolated copy. Supply the executable and a NEW output directory."""
import argparse
import csv
import hashlib
import pathlib
import shutil
from build_times import extract
import statistics
import subprocess
import sys
import time

root = pathlib.Path(__file__).resolve().parent
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("unity", type=pathlib.Path)
parser.add_argument("output", type=pathlib.Path)
args = parser.parse_args()
editor = args.unity.resolve(strict=True)
out = args.output.resolve()
if out == root or root in out.parents:
    sys.exit("Choose an output path outside EditorIteration.")
out.mkdir(parents=True, exist_ok=False)
project = out / "Sample"
files = ["Assets/IterationInput.cs", "Assets/Editor/EditorIteration.cs",
         "Packages/manifest.json", "ProjectSettings/ProjectVersion.txt"]
for name in files:
    dest = project / name
    dest.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(root / name, dest)
print("Input SHA256:", hashlib.sha256(b"".join((project / f).read_bytes() for f in files)).hexdigest(), flush=True)
command = [str(editor), "-batchmode", "-projectPath", str(project), "-job-worker-count", "2",
           "-executeMethod", "ProjectMakers.EditorIteration.Run", "-logFile", str(out / "editor.log")]
start = time.monotonic()
with (out / "console.log").open("w") as console:
    process = subprocess.Popen(command, stdout=console, stderr=subprocess.STDOUT)
    try:
        status = process.wait(timeout=1200)
    except (KeyboardInterrupt, subprocess.TimeoutExpired):
        process.terminate()
        process.wait(timeout=30)
        raise
if status:
    sys.exit(f"Unity exited with {status}. Check {out / 'editor.log'}")
rows = extract(out)
if len(rows) != 12 or any(int(r["iteration"]) != n or int(r["warmup"]) != int(n <= 2)
                          for n, r in enumerate(rows, 1)):
    sys.exit("Incomplete run")
for key in list(rows[0])[2:]:
    if any(not r[key] for r in rows[2:]):
        print(f"{key}: unavailable in this log format")
        continue
    values = [float(r[key]) for r in rows[2:]]
    if not all(v > 0 for v in values):
        sys.exit("Invalid timing: " + key)
    print(f"{key}: median {statistics.median(values):.1f} ms, range {min(values):.1f} to {max(values):.1f} ms")
with (out / "iteration.csv").open("w", newline="") as stream:
    writer = csv.DictWriter(stream, fieldnames=list(rows[0]), lineterminator="\n")
    writer.writeheader()
    writer.writerows(rows)
print(f"Completed in {time.monotonic()-start:.1f} s including startup. Keep iteration.csv and editor.log.")
