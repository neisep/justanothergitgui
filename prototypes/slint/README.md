# Rust + Slint prototype

Run from the root of JustAnotherGitGui with Git and a current stable Rust toolchain.

## Try the conflict editor

```sh
cargo run --release --locked --manifest-path prototypes/slint/Cargo.toml -- --merge-demo
```

![Incoming selected in the first block, with a second decision still open](merge-editor.png)

The demo creates a temporary repository with a real merge conflict in `StatusReader.cs`. Its Git commands ignore inherited Git variables, templates and global settings. **Save and stage** only writes in that temporary repository, checks the staged bytes and leaves the window open for inspection. Closing the window normally removes the demo. Run it again for a fresh conflict.

- Use the checkboxes beside **Incoming** and **Current**. Select both to combine their changes in click order. Lines they share are included once in ordinary blocks.
- Click a block to navigate, use the arrows to cycle, or click the unresolved count to advance to the next open block. Drag the dividers to resize the panes.
- Type in **Result**. The editor asks before a block choice replaces your changes. **Keep neither** accepts a deletion. **Clear** reopens the block. Use Ctrl+Z and Ctrl+Y to undo or redo edits and choices together.
- For a longer trial, replace `--merge-demo` with `--merge-demo-large`. The two sides of the first block have 84 and 4 lines. The second conflict follows 5,000 extra lines.

To try an existing UTF-8 text conflict, select the unmerged file in the workspace and click **Preview merge…**. You can also pass a file directly.

```sh
prototypes/slint/target/release/jagg-slint --merge path/to/conflicted-file
```

This mode edits a copy in memory. **Copy result** sends the completed text to the clipboard. Paste it before closing the window, particularly on X11. The original file and Git index stay unchanged. An empty result leaves the clipboard unchanged.

This is a single-file prototype. It handles standard Git and diff3 text markers. It rejects symlinks, invalid UTF-8, nested markers and binary data. It uses a small syntax highlighter. Lines with tabs or complex glyphs fall back to plain text, as does the result while a selection is active. The native text input keeps a window around the visible lines and expands it for a selection. Selecting the entire document can be slower. Undo retains up to 128 revisions with a 16 MiB target and always retains the latest change. For blocks whose line alignment table would exceed one million cells, choosing both concatenates the alternatives in click order.

## Read-only workspace

Pass a working tree or a subdirectory. With no argument the app uses the current directory.

```sh
cargo run --release --locked --manifest-path prototypes/slint/Cargo.toml -- .
```

For a disposable example on Linux, run the following in the same shell.

```sh
demo=$(mktemp -d)
python3 prototypes/slint/fixture.py "$demo/Demo"
SLINT_BACKEND=winit-software prototypes/slint/target/release/jagg-slint "$demo/Demo"
```

![Slint window showing staged and unstaged files, a split diff and recent commits](workspace.png)

Select a file, filter by path, switch between Split and Unified, or click Recent commits to collapse it. Refresh rereads the index and working tree. Git runs in the background. Selecting another file supersedes an older preview. The app reads up to 100 recent commits. It retains the full Git patch in memory for mode changes and displays at most 12,000 rows. Paths must be UTF-8. Long lines are elided.

**Merge demo** opens the disposable conflict editor. The workspace uses read commands with optional Git locks disabled. It cannot stage, commit or sync your own repository. It has no settings or session restore. Its diff colors indicate changes without syntax highlighting. Use trusted local repositories. This experiment is independent of the .NET solution and the archived client.

## Verification

```sh
cd prototypes/slint
cargo test --release --locked
cargo clippy --release --locked --all-targets -- -D warnings
cargo fmt --check
```

## Window comparison on Linux

The comparison also requires .NET 10, Python 3 with python-xlib and Xvfb on PATH.
On this Linux Mint machine Xvfb was available as a package but absent from PATH.
To use it without installing it system-wide, run this optional step in the same shell.

```sh
tools=$(mktemp -d)
(cd "$tools" && apt-get download xvfb && dpkg-deb -x xvfb*.deb .)
export PATH="$tools/usr/bin:$PATH"
```

From the repository root, build both clients and run the comparison.

```sh
dotnet build -c Release src/JustAnotherGitGui
cargo build --release --locked --manifest-path prototypes/slint/Cargo.toml
python3 prototypes/slint/compare.py --rounds 3
python3 -B prototypes/slint/compare_merge.py --rounds 6
```

Both scripts run one client at a time, rotate the launch order and use a fresh configuration and Xvfb display per process. No input is sent to the desktop.

### Conflict editor

`compare_merge.py` copies the large demo repository once and reuses the same conflict for all three clients. It opens the second block, focuses the empty result row at line 5,019, types one warm-up letter, then measures 12 individual keystrokes per run. It polls pixels inside each new glyph every 2 ms and verifies that the file and index bytes remain unchanged after each process exits. The probes assume a 1440 × 900 client area, 100% scaling and the Linux test fonts. This measures key dispatch to visible glyph in Xvfb. It excludes startup and opening the editor.

Local medians of [six runs per client](merge-results.csv) on the machine described below. Each range covers the six run medians.

| Client | Median (ms) | Range (ms) |
| --- | ---: | ---: |
| Avalonia | 28.7 | 27.0–29.3 |
| Slint software | 25.6 | 20.0–31.4 |
| Slint FemtoVG with llvmpipe | 23.7 | 23.2–42.5 |

The ranges overlap. These measurements cover a single typing scenario on a virtual display. They do not predict performance on a physical GPU, long selections or sustained scrolling.

### Workspace

`compare.py` generates two temporary Git repositories. The first contains 100,000 changed paths, mostly untracked. The second has 10,000 paths with 250,000 generated lines in the selected tracked file. Each contains one staged file. The script verifies that the index bytes remain unchanged.

- Launch time starts immediately before process creation and ends when the first large green diff region appears. Each process starts fresh with the OS disk cache available.
- RSS covers the client process one second after the first diff appears. Idle CPU measures two seconds of process time as a percentage of one core. A zero means no ticks were observed.
- File switches alternate between two untracked files. The script polls the size of the green area to identify the expected new diff.
- Scroll latency measures the first visible file list change after one wheel notch, following a warm-up notch. This gives no measure of sustained frame rate.
- Each process reports the median of eight switches and eight wheel events. The pixel probes use the current 1440 × 900 workspace layout at 100% scale. Changes to layout, colors, or display scaling may require recalibration.

### Earlier workspace measurements

Medians from [three rounds](results.csv) on Linux Mint 22.3, Intel i9-10900K, Git 2.43.0, .NET SDK 10.0.102, Rust 1.94.1 and Slint 1.18.1. SW uses Slint's software renderer. GL uses FemtoVG with OpenGL on Mesa llvmpipe. Both use the CPU on this virtual screen.

| Repository | Client | Launch (ms) | RSS (MiB) | Idle CPU (%) | Switch (ms) | Scroll (ms) |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| 100k paths | Avalonia | 1215.0 | 243.0 | 0.5 | 41.4 | 23.3 |
| 100k paths | Slint-SW | 133.2 | 34.6 | 0.0 | 22.3 | 19.2 |
| 100k paths | Slint-GL | 221.9 | 158.6 | 0.0 | 38.6 | 22.6 |
| 250k-line addition | Avalonia | 1207.8 | 250.7 | 0.5 | 43.4 | 23.2 |
| 250k-line addition | Slint-SW | 141.5 | 40.9 | 0.0 | 27.8 | 22.0 |
| 250k-line addition | Slint-GL | 220.8 | 161.9 | 0.0 | 24.6 | 22.1 |

The shorter startup and lower RSS justify further testing of the read-only UI. The Avalonia application loads more features and styles. Results include framework startup, Git and layout, so they cannot isolate the cost of the programming language. The file switches exercise small patches in both repositories. Real GPU performance, full feature parity and cold disk startup remain unmeasured.
