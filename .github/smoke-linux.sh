#!/usr/bin/env bash
set -euo pipefail

work=$(mktemp -d)
pid=
cleanup() {
    if [[ -n "$pid" ]]; then
        kill "$pid" 2>/dev/null || true
        wait "$pid" || true
    fi
    rm -rf -- "$work"
}
trap cleanup EXIT
export XDG_CONFIG_HOME="$work/config" XDG_STATE_HOME="$work/state"
git init -q -b main "$work/repo"
"$1" "$work/repo" &
pid=$!
for _ in {1..100}; do
    kill -0 "$pid"
    if xwininfo -name 'Just Another Git GUI' 2>/dev/null | grep -q 'Map State: IsViewable' &&
       xprop -name 'Just Another Git GUI' _NET_WM_PID 2>/dev/null | grep -Fxq "_NET_WM_PID(CARDINAL) = $pid"; then
        sleep 1
        kill -0 "$pid"
        echo 'The extracted Linux client opened a window.'
        exit 0
    fi
    sleep 0.2
done
echo 'No visible Git client window appeared.' >&2
exit 1
