# Unity Editor timings on Apple silicon

Apple M1 Max, 64 GB unified memory, macOS 27.2, Metal. The Mac was also running other development processes. This is a shared-machine observation from a small empty-scene sample. It cannot isolate the effect of the runtime or predict a production project's speedup.

| Group | Editor | Reported runtime |
| --- | --- | --- |
| A | 6000.7.0f1 | Mono 6.13.0 |
| B | 7000.0.0b2 | CoreCLR, .NET 10.0.17-dev |

One fresh copy per run in the order [A1](A1.csv), [B1](B1.csv), [B2](B2.csv), [A2](A2.csv). Each file includes two warmups followed by ten measured iterations. Each run used the same four input files (SHA-256 `9adc0e38a93593e94afc9b770d724b055809227d5c81baf742f2e9cade230e66`). The beta automatically added its required engine modules on import. The initial import, Play Mode exit and process startup are excluded.

## Median time in milliseconds

The pooled columns use all 20 measured rows per version. The last column compares the pooled medians. Negative means less time. The rows overlap, so do not sum them.

| Phase | A1 | B1 | B2 | A2 | Unity 6 | Unity 7 beta | Change |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Edit to editor update | 2850.7 | 2767.5 | 770.0 | 2849.4 | 2849.4 | 1900.3 | -33.3% |
| Assembly reload | 1174.8 | 459.3 | 445.6 | 1213.2 | 1199.5 | 446.6 | -62.8% |
| Play Mode entry | 1080.0 | 434.8 | 411.8 | 1061.1 | 1076.6 | 432.5 | -59.8% |
| Edit to reload start | 1599.7 | 2262.4 | 276.0 | 1553.2 | 1586.5 | 1462.3 | -7.8% |

Both beta runs had shorter reloads and Play Mode entry times than either Unity 6 run. Total edit time varied much more. The beta median fell from 2.77 s to 0.77 s between runs, mostly before reload began. Neither run was close to the pooled 1.90 s. Even the faster run included a 4.33 s edit. We cannot separate cache effects from machine load here.

The edit-to-update interval already includes work before and during the assembly reload. Play Mode entry is timed separately, with default reloads enabled. See the [event definitions](../README.md).

The build diagnostics in the raw files differ by backend. Tundra build duration and compiler service request duration cover different boundaries. Use the same editor events for cross-version comparisons.

For B2 iterations 9 through 12, compiler-service messages appeared outside the edit markers. We left those four diagnostic cells blank. All four event timings are present for every iteration.

From the EditorIteration folder:

```sh
python3 compare.py --baseline Results/A1.csv Results/A2.csv --candidate Results/B1.csv Results/B2.csv
```
