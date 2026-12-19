# Unity Editor iteration benchmark

A tiny editor-only workload for comparing the time from a C# edit to the next usable editor update, followed by a separate Play Mode entry. No plugins, imported artwork, custom scene or account keys. The benchmark changes one integer constant in a disposable copy of the input project. Each run uses a single editor process.

[Measured results and raw CSVs for Unity 6.7 and 7 beta](Results)

## Quick start

Install Python 3.9+ and activate the editor through Unity Hub. Put the sample somewhere writable. Close other resource-heavy applications when possible. From this folder, run:

```sh
python3 run.py "/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity" ../results-6
python3 run.py "/Applications/Unity/Hub/Editor/7000.0.0b2/Unity.app/Contents/MacOS/Unity" ../results-7
```

For another version, change the executable and use a **new output directory** outside this folder. On Windows, pass the path to Unity.exe and use a local path without spaces if your shell needs quoting. Use a graphical session. Do not pass -quit or -nographics. You do not need to open a production project.

Wait for the timing summary and the completion message. The launcher creates a fresh Sample directory, editor.log, console.log and iteration.csv. The editor exits automatically. If a run fails, keep the log and retry in a fresh directory. Do not share full editor logs publicly. They may contain machine and licensing details.

## What a row measures

| CSV field | Start | End |
| --- | --- | --- |
| edit_to_reload_start_ms | Before the script write | beforeAssemblyReload |
| assembly_reload_ms | beforeAssemblyReload | afterAssemblyReload |
| edit_to_update_ms | Just before writing the script | First eligible EditorApplication.update after the reload |
| play_entry_ms | Before EnterPlaymode | EnteredPlayMode event |

The launcher also records version-specific build diagnostics. Unity 6 logs the Tundra build in seconds, converted to `tundra_ms`. Unity 7 logs the duration of a compiler-service Build request in `compiler_service_ms`. These timers cover different work, including overhead, and overlap the edit interval. The comparison tool only compares a backend when both groups use it. A blank field indicates an unavailable or ambiguous timer.

The first two rows warm up the editor. The summary uses the next ten. Timings use a monotonic Stopwatch clock. The code checks the event order and verifies that the new assembly exposes the changed constant. Play Mode uses the default reload settings, a new empty scene and a separate transition back to Edit Mode. The play entry time includes its own reload. Exit time, initial import and process startup are excluded from the editor event timings.

**Do not add the timing columns.** The edit-to-update interval already includes compilation, reload and other editor work. The callbacks describe observed editor phases, not isolated compiler CPU time. Editor update is a scripted observation point, not the moment a UI becomes clickable.

## Comparing two editors

Use the same sample files and machine, alternate run order and keep all complete rows. The launcher prints a SHA-256 digest of the input files. Compare it across runs. Verify the actual runtime on the PM runtime line in each editor.log. Each editor can migrate its own copy of the project. Batch mode uses two job workers and normal process priority. Avoid overlapping runs. Compiler caches, machine load, engine changes and small sample size can affect results. A difference between editor versions alone cannot establish what caused it.

## Kurzfassung

Starten Sie das Skript mit dem vollständigen Pfad zum Unity-Editor und einem neuen Ausgabeordner. Es arbeitet nur an einer Kopie. Zwei Aufwärmrunden und zehn Messungen laufen automatisch. In iteration.csv stehen die Zeiten in Millisekunden. Vergleichen Sie pro Version den Median derselben Spalte. Die Zeit vom Speichern bis zum nächsten Editor-Update enthält Kompilierung und Assembly-Reload bereits. Der Start des Play Mode folgt separat.

## Cleanup

After Unity exits, save the CSV and any private logs you need. Remove the generated output folder when you are done. The sample source stays unchanged.

## Compare your CSV files

```sh
python3 compare.py --baseline ../results-6/iteration.csv --candidate ../results-7/iteration.csv
```

You can supply multiple CSV files after each flag. Use the same number of runs per editor. The summary pools measured rows and reports the median and full range in milliseconds. A negative change means less elapsed time. Keep your raw measurements to identify outliers.
