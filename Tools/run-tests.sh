#!/usr/bin/env bash
# Runs the EditMode and PlayMode test suites and prints a summary.
# - Unity open on this project: asks the editor's TestBridge to run them (no restart needed).
# - Unity closed: runs them in batch mode.
# Exit code: 0 all passed, 1 tests failed, 2 could not run (compile error, busy, timeout).
# Override the editor location with UNITY_PATH if it isn't found automatically.
set -euo pipefail

PROJECT="$(cd "$(dirname "$0")/.." && pwd)"
BRIDGE_DIR="$PROJECT/Logs/TestBridge"
REQUEST="$BRIDGE_DIR/request.txt"
RESULT="$BRIDGE_DIR/result.json"
TIMEOUT_SECONDS="${TEST_TIMEOUT_SECONDS:-600}"
POLL_SECONDS=2

mkdir -p "$BRIDGE_DIR"

unity_is_open() {
  pgrep -fi -- "-projectpath $PROJECT( |\$)" >/dev/null 2>&1
}

find_unity() {
  if [[ -n "${UNITY_PATH:-}" ]]; then echo "$UNITY_PATH"; return; fi
  local version
  version="$(sed -n 's/^m_EditorVersion: //p' "$PROJECT/ProjectSettings/ProjectVersion.txt")"
  local candidate
  for candidate in \
    "/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity" \
    "$HOME/Documents/$version/Unity.app/Contents/MacOS/Unity"; do
    if [[ -x "$candidate" ]]; then echo "$candidate"; return; fi
  done
  echo "Unity $version not found; set UNITY_PATH." >&2
  exit 2
}

print_bridge_result() {
  python3 - "$RESULT" <<'PY'
import json, sys
r = json.load(open(sys.argv[1]))
print(f"Status: {r['status']}" + (f" ({r['reason']})" if r.get('reason') else ""))
for mode in ("editMode", "playMode"):
    c = r[mode]
    if c["total"]:
        print(f"{mode}: total={c['total']} passed={c['passed']} failed={c['failed']} skipped={c['skipped']}")
for f in r.get("failures", []):
    print(f"FAILED {f['name']}\n  {f['message'].strip()}")
for e in r.get("compileErrors", []):
    print(f"COMPILE {e}")
sys.exit({"passed": 0, "failed": 1}.get(r["status"], 2))
PY
}

run_in_editor() {
  local id
  id="$(date +%s)-$$"
  rm -f "$RESULT"
  printf '%s' "$id" > "$REQUEST.tmp"
  mv "$REQUEST.tmp" "$REQUEST"
  echo "Unity is open: running tests in the editor (run $id)..."

  local waited=0
  while (( waited < TIMEOUT_SECONDS )); do
    if [[ -f "$RESULT" ]] && grep -q "\"id\": \"$id\"" "$RESULT"; then
      print_bridge_result
      return
    fi
    sleep "$POLL_SECONDS"
    waited=$(( waited + POLL_SECONDS ))
  done

  rm -f "$REQUEST"
  echo "Timed out after ${TIMEOUT_SECONDS}s. Is a dialog open in Unity, or are scripts still compiling?" >&2
  exit 2
}

run_in_batch() {
  local unity status=0 platform
  unity="$(find_unity)"
  echo "Unity is closed: running tests in batch mode..."
  for platform in EditMode PlayMode; do
    local xml="$BRIDGE_DIR/$platform.xml"
    rm -f "$xml"
    "$unity" -batchmode -projectPath "$PROJECT" -runTests -testPlatform "$platform" \
      -testResults "$xml" -logFile "$BRIDGE_DIR/$platform.log" >/dev/null 2>&1 || true
    if [[ ! -f "$xml" ]]; then
      echo "$platform: no results (see $BRIDGE_DIR/$platform.log; compile errors?)"
      grep -E "error CS" "$BRIDGE_DIR/$platform.log" | sort -u | head -20 || true
      exit 2
    fi
    python3 - "$xml" "$platform" <<'PY' || status=1
import sys, xml.etree.ElementTree as ET
root = ET.parse(sys.argv[1]).getroot()
a = root.attrib
print(f"{sys.argv[2]}: total={a['total']} passed={a['passed']} failed={a['failed']} skipped={a['skipped']}")
for case in root.iter("test-case"):
    if case.get("result") == "Failed":
        message = case.find(".//message")
        print(f"FAILED {case.get('fullname')}\n  {(message.text or '').strip() if message is not None else ''}")
sys.exit(1 if int(a["failed"]) else 0)
PY
  done
  exit "$status"
}

if unity_is_open; then run_in_editor; else run_in_batch; fi
