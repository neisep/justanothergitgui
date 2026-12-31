# Avalonia performance

The targets apply to the **published Linux x64 desktop client** on both test repositories. Each value is the median of five sequential launches with warm filesystem caches.

| What the user sees | Target | Measurement |
| --- | ---: | --- |
| First diff after launch | < 500 ms | Start the process and wait for the added lines in the split view. |
| Memory after opening | < 150 MB | Sample the app's resident set one second after the diff appears. Use 150,000,000 bytes. |
| File switch | < 25 ms | Click a file and wait for the new diff pixels. Take the median of eight alternating clicks on two small files per launch. |

The **Large** fixture has 100,000 changed paths. **Patch** has 10,000 changed paths and a 250,000-line addition in the initially selected file. The switch target covers navigation between small diffs in either repository. Opening a new 250,000-line diff is a separate workload.

## Local results on 26 December 2026

[Raw measurements](avalonia-results.csv) from Linux Mint 22.3, Intel i9-10900K, Git 2.43.0, .NET SDK 10.0.102 and Avalonia 12.1.4. The previous Release build used the JIT. The new build uses Native AOT with .NET 10.0.16 and the rendering and Git changes together. The measurements cover the combined changes. Each build ran separately on Xvfb with no parallel client or build.

| Fixture | Build | First diff (ms) | RSS (MB) | Switch (ms) | First scroll change (ms) |
| --- | --- | ---: | ---: | ---: | ---: |
| Large | Before | 1154.96 | 254.69 | 42.64 | 23.32 |
| Large | Native AOT | 169.83 | 115.93 | 29.67 | 13.94 |
| Patch | Before | 1137.31 | 283.17 | 44.42 | 23.52 |
| Patch | Native AOT | 183.60 | 109.97 | 32.93 | 11.00 |

Both repositories passed the launch and memory checks. **Both still missed the switch target.** Individual run medians ranged from 25.63 to 41.55 ms on the new build. X11 frame traces showed that the selection and the new patch can arrive in separate frames. The check returns exit code 1 for these results.

On Xephyr with a window manager, three additional Large runs per build gave switch medians of 65.86 ms before and 44.21 ms after. In a separate conflict editor check, the median time from key press to visible text near line 5,000 was 28.53 ms before and 25.18 ms after, across five runs per build. The open conflict views matched pixel for pixel. The test verified that unsaved typing left the working file and index intact.

The final change after the timing runs moves the file action tooltip beside the button. A separate Xephyr test verified staging with an immediate click and after the tooltip appeared. These numbers do not cover cold disk caches, Windows or a physical GPU.

## Build and run

From the repository root, use a .NET 10 SDK with the native compiler prerequisites (a C toolchain and zlib development headers on Linux) and Git.

```sh
dotnet publish src/JustAnotherGitGui -c Release -r linux-x64 -p:PublishAot=true
client=src/JustAnotherGitGui/bin/Release/net10.0/linux-x64/publish/JustAnotherGitGui
"$client" .
```

Keep the native libraries in the publish directory alongside the executable. Ordinary `dotnet run` and `dotnet build` still use the JIT. On X11 the client defaults to software rendering with a retained framebuffer. Set `JAGG_USE_GL=1` to try Avalonia's usual GL selection and fallback on a hardware-accelerated desktop.

## Repeat the measurements

Close the interactive client and let any heavy workloads finish. The window test needs Python 3, Python Xlib and Xvfb on the executable search path. On Linux Mint these are available as `python3`, `python3-xlib` and `xvfb`. The shared comparison script runs without Rust or Slint in this mode.

```sh
python3 prototypes/slint/compare.py --check-avalonia "$client" --rounds 5 > results.csv
```

The script uses disposable repositories and a fresh Xvfb display for each run. It checks that the index stays unchanged, writes raw measurements to stdout, reports the medians on stderr and exits unsuccessfully if either case misses a target. The CSV keeps the comparison's original MiB units. Multiply by 1.048576 to obtain decimal MB. Idle CPU and time to the first scroll change are diagnostic values.

The probe samples X11 pixels at roughly 2 ms intervals. It includes Git, layout and drawing, up to the point where X11 can read the updated pixels. A physical monitor, a nested X server and Windows have different presentation costs.

For parsing, filtering and repeated refreshes without a window, run the separate .NET benchmark.

```sh
dotnet run -c Release --no-cache --file benchmarks/Workspace.cs
```
