"""Time typing in the same large unresolved file, one Linux GUI at a time."""
import argparse
from contextlib import contextmanager
import os
from pathlib import Path
import shutil
import statistics
import subprocess
import tempfile
import time

from Xlib import X, XK, protocol
from Xlib.ext import xtest

from compare import CLIENTS, virtual_screen

FILE = Path("src/Services/StatusReader.cs")


def wait_for(probe, description):
    deadline = time.perf_counter() + 10
    while time.perf_counter() < deadline:
        if result := probe():
            return result
        time.sleep(.002)
    raise RuntimeError(f"Timed out waiting for {description}")


@contextmanager
def launch(client, config, *args):
    config.mkdir()
    with virtual_screen() as d:
        env = dict(os.environ, DISPLAY=d.get_display_name(), TMPDIR=str(config),
                   XDG_CONFIG_HOME=str(config), XDG_STATE_HOME=str(config), GIT_OPTIONAL_LOCKS="0",
                   SLINT_BACKEND="winit-femtovg" if client == "Slint-GL" else "winit-software")
        env.pop("WAYLAND_DISPLAY", None)
        proc = subprocess.Popen([CLIENTS[client], *args], env=env)
        window = None
        try:
            def find_window():
                if proc.poll() is not None:
                    raise RuntimeError(f"{client} exited with {proc.returncode}")
                return next((w for w in d.screen().root.query_tree().children
                             if w.get_geometry().width >= 1440 and w.get_attributes().map_state == X.IsViewable), None)

            window = wait_for(find_window, f"{client} window")
            window.set_input_focus(X.RevertToParent, X.CurrentTime)
            d.sync()
            yield d, window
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


def measure(client, config, repo):
    avalonia = client == "Avalonia"
    args = [repo] if avalonia else ["--merge", repo / FILE]
    with launch(client, config, *args) as (d, w):
        geom = w.get_geometry()
        # Avalonia draws its own border and title bar inside the X window.
        dx, dy = (9, 39) if avalonia else (0, 0)

        def click(x, y):
            xtest.fake_input(d, X.MotionNotify, x=geom.x + dx + x, y=geom.y + dy + y)
            xtest.fake_input(d, X.ButtonPress, 1)
            xtest.fake_input(d, X.ButtonRelease, 1)
            d.sync()

        def pixels(x, y, width, height):
            return w.get_image(dx + x, dy + y, width, height, X.ZPixmap, 0xffffffff).data

        def amber(y):
            b, g, r, _ = pixels(72, y, 1, 1)
            return r > 210 and 150 < g < 210 and b < 150

        if avalonia:
            wait_for(lambda: sum(50 <= g <= 63 for g in pixels(1350, 100, 1, 400)[1::4]) > 50,
                     "conflict diff")
            click(1248, 72)
        wait_for(lambda: amber(614), "first conflict")
        click(1215, 21)
        wait_for(lambda: amber(790), "second conflict")
        click(130, 790)
        time.sleep(.2)
        key = d.keysym_to_keycode(XK.string_to_keysym("m"))
        samples = []
        for i in range(13):
            # Sample inside each new glyph, avoiding the blinking caret between cells.
            x = 71 + round(7.826 * i) + 2

            def ink():
                return sum(g > 120 for g in pixels(x, 786, 4, 15)[1::4]) >= 5

            if i and ink():
                raise RuntimeError(f"Expected a blank cell at character {i + 1}")
            start = time.perf_counter()
            xtest.fake_input(d, X.KeyPress, key)
            xtest.fake_input(d, X.KeyRelease, key)
            d.flush()
            wait_for(ink, f"{client} character {i + 1}")
            if i:
                samples.append((time.perf_counter() - start) * 1000)
            time.sleep(.1)
        return statistics.median(samples)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rounds", type=int, default=3)
    args = parser.parse_args()
    if args.rounds < 1:
        parser.error("Use a positive round count")
    with tempfile.TemporaryDirectory(prefix="jagg-typing-") as directory:
        base = Path(directory)
        repo = base / "fixture"
        with launch("Slint-SW", base / "setup", "--merge-demo-large"):
            shutil.copytree(next((base / "setup").glob("jagg-merge-*")), repo)
        original = [(repo / path).read_bytes() for path in (FILE, ".git/index")]
        print("round,client,median_key_to_glyph_ms")
        clients = list(CLIENTS)
        for i in range(args.rounds):
            for client in clients:
                result = measure(client, base / f"config-{i}-{client}", repo)
                if original != [(repo / path).read_bytes() for path in (FILE, ".git/index")]:
                    raise RuntimeError(f"{client} changed the file or index")
                print(i + 1, client, f"{result:.2f}", sep=",", flush=True)
            clients = clients[1:] + clients[:1]


if __name__ == "__main__":
    main()
