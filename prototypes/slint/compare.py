"""Linux only. Compare the two release windows on a private Xvfb display."""
import argparse
from contextlib import contextmanager
import os
from pathlib import Path
import statistics
import subprocess
import sys
import tempfile
import time

from Xlib import X, display, protocol
from Xlib.ext import xtest

HERE = Path(__file__).resolve().parent
CLIENTS = {
    "Avalonia": HERE.parents[1] / "src/JustAnotherGitGui/bin/Release/net10.0/JustAnotherGitGui",
    "Slint-SW": HERE / "target/release/jagg-slint",
    "Slint-GL": HERE / "target/release/jagg-slint",
}


def ticks(pid):
    fields = Path(f"/proc/{pid}/stat").read_text().split()
    return int(fields[13]) + int(fields[14])


def measure(d, client, repo, config):
    env = dict(os.environ, DISPLAY=d.get_display_name(), XDG_CONFIG_HOME=str(config),
               XDG_STATE_HOME=str(config), GIT_OPTIONAL_LOCKS="0", SLINT_BACKEND="winit-femtovg" if client == "Slint-GL" else "winit-software")
    env.pop("WAYLAND_DISPLAY", None)
    root = d.screen().root
    start = time.perf_counter()
    proc = subprocess.Popen([CLIENTS[client], repo], env=env)
    try:
        window = None
        while not window:
            if proc.poll() is not None or time.perf_counter() - start > 15:
                raise RuntimeError(f"No {client} window")
            for child in root.query_tree().children:
                if child.get_geometry().width >= 1440 and child.get_attributes().map_state == X.IsViewable:
                    window = child
                    break
            time.sleep(.002)

        # Count green pixels in the right column, beyond the fixture's longest line.
        # The opening patch fills the pane. Files 2 and 3 have 3 and 4 additions.
        def wait_green(low, high):
            deadline = time.perf_counter() + 10
            while True:
                pixels = window.get_image(1350, 100, 1, 550, X.ZPixmap, 0xffffffff).data
                count = sum(50 <= g <= 63 and r < 25 for g, r in zip(pixels[1::4], pixels[2::4]))
                if low <= count <= high:
                    return time.perf_counter()
                if time.perf_counter() > deadline:
                    raise RuntimeError(f"{client} expected {low}–{high} green pixels, saw {count}")
                time.sleep(.002)

        startup = (wait_green(250, 550) - start) * 1000
        time.sleep(1)
        rss = int(Path(f"/proc/{proc.pid}/statm").read_text().split()[1]) * os.sysconf("SC_PAGE_SIZE") / 2**20
        idle_start = time.perf_counter()
        before = ticks(proc.pid)
        time.sleep(2)
        cpu = (ticks(proc.pid) - before) / os.sysconf("SC_CLK_TCK") / (time.perf_counter() - idle_start) * 100
        geom = window.get_geometry()
        first = 282 if client == "Avalonia" else 233
        x = geom.x + 113

        def mouse(y, button):
            xtest.fake_input(d, X.MotionNotify, x=x, y=geom.y + y)
            xtest.fake_input(d, X.ButtonPress, button)
            xtest.fake_input(d, X.ButtonRelease, button)
            d.sync()

        switches = []
        for i in range(8):
            start = time.perf_counter()
            mouse(first + (i % 2) * 33, 1)
            end = wait_green(55, 74) if i % 2 == 0 else wait_green(80, 98)
            switches.append((end - start) * 1000)
            time.sleep(.12)

        def sample():
            return window.get_image(55, first + 110, 150, 100, X.ZPixmap, 0xffffffff).data

        xtest.fake_input(d, X.MotionNotify, x=x, y=geom.y + first + 65)
        d.sync()
        # Warm the wheel path before timing eight individual notches.
        mouse(first + 65, 5)
        time.sleep(.25)
        scroll = []
        for step in range(8):
            old = sample()
            start = time.perf_counter()
            mouse(first + 65, 5)
            while old == sample():
                if time.perf_counter() - start > 2:
                    raise RuntimeError(f"No visible scroll in {client} on step {step}")
                time.sleep(.002)
            scroll.append((time.perf_counter() - start) * 1000)
            time.sleep(.2)
        return startup, rss, cpu, statistics.median(switches), statistics.median(scroll)
    finally:
        if window is not None and proc.poll() is None:
            window.send_event(protocol.event.ClientMessage(window=window,
                client_type=d.intern_atom("WM_PROTOCOLS"),
                data=(32, [d.intern_atom("WM_DELETE_WINDOW"), X.CurrentTime, 0, 0, 0])))
            d.sync()
        try:
            proc.wait(timeout=3)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise
        if proc.returncode:
            raise RuntimeError(f"{client} exited with {proc.returncode}")


@contextmanager
def virtual_screen():
    # Keep X11 input state independent between processes, including the scroll axes.
    with tempfile.TemporaryFile() as log:
        server = subprocess.Popen(["Xvfb", "-displayfd", "1", "-nolisten", "tcp", "-noreset",
                                   "-screen", "0", "1600x1000x24"], stdout=subprocess.PIPE, stderr=log)
        try:
            number = server.stdout.readline().strip().decode()
            if not number.isdigit():
                log.seek(0)
                raise RuntimeError("Xvfb failed to start\n" + log.read().decode(errors="replace"))
            d = display.Display(":" + number)
            try:
                yield d
            finally:
                d.close()
        finally:
            server.stdout.close()
            server.terminate()
            try:
                server.wait(timeout=3)
            except subprocess.TimeoutExpired:
                print("Xvfb did not stop after three seconds. Killing the test server.", file=sys.stderr)
                server.kill()
                server.wait()


def check_goals(case, samples):
    launch, rss, _, switch, _ = map(statistics.median, zip(*samples))
    # RSS is reported in MiB in the comparison CSV. The limit is 150 decimal MB.
    memory_mb = rss * 2**20 / 1_000_000
    passed = launch < 500 and memory_mb < 150 and switch < 25
    print(f"{case} medians — launch {launch:.2f} ms, RSS {memory_mb:.2f} MB, "
          f"switch {switch:.2f} ms — {'PASS' if passed else 'FAIL'}", file=sys.stderr)
    return passed


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rounds", type=int, default=3)
    parser.add_argument("--check-avalonia", type=Path, metavar="EXE",
                        help="Run just this Avalonia build and check the workspace performance targets")
    args = parser.parse_args()
    if args.rounds < 1:
        parser.error("Use a positive round count")
    if args.check_avalonia:
        CLIENTS.clear()
        CLIENTS["Avalonia"] = args.check_avalonia.resolve()
    for path in CLIENTS.values():
        if not path.is_file():
            parser.error(f"Missing release build at {path}")
    passed = True
    with tempfile.TemporaryDirectory(prefix="jagg-compare-") as directory:
        base = Path(directory)
        print("fixture,client,launch_ms,rss_MiB,idle_cpu_pct,switch_ms,first_scroll_change_ms")
        for case, files, lines in [("Large", 100000, 20), ("Patch", 10000, 250000)]:
            repo = base / case
            subprocess.run([sys.executable, HERE / "fixture.py", repo, "--files", str(files),
                            "--lines", str(lines)], check=True, stdout=subprocess.DEVNULL)
            index = (repo / ".git/index").read_bytes()
            samples = []
            for i in range(args.rounds):
                clients = list(CLIENTS)
                offset = i % len(clients)
                for client in clients[offset:] + clients[:offset]:
                    with virtual_screen() as d:
                        values = measure(d, client, repo, base / f"config-{case}-{i}-{client}")
                    print(case, client, *(f"{v:.2f}" for v in values), sep=",", flush=True)
                    if (repo / ".git/index").read_bytes() != index:
                        raise RuntimeError("Index changed during comparison")
                    if args.check_avalonia:
                        samples.append(values)
            if args.check_avalonia and not check_goals(case, samples):
                passed = False
    if not passed:
        sys.exit(1)


if __name__ == "__main__":
    main()
