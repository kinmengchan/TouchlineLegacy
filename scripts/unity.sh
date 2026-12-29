#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
version=$(awk '/^m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity}
mkdir -p Logs
if [[ ! -x "$editor" ]]; then
    echo "Unity $version missing at $editor. Set UNITY_EDITOR to its executable." >&2
    exit 1
fi
graphics=(-nographics)
run_editor() {
    "$editor" -batchmode ${graphics[@]+"${graphics[@]}"} -projectPath "$PWD" -logFile "$PWD/Logs/$1.log" "${@:2}" || {
        local result=$?
        tail -n 60 "Logs/$1.log" >&2
        return "$result"
    }
}
case "${1:-}" in
    Validate|Compile)
        run_editor "$1" -quit -executeMethod "FoundationChecks.$1"
        grep -E 'Touchline (compilation|validation) passed' "Logs/$1.log"
        ;;
    EditMode|PlayMode|Capture|PitchCapture|MatchCapture|MatchdayCapture|EyeCapture|MilestoneCapture|CityCapture)
        mode=$1
        filter=()
        if [[ "$1" == Capture ]]; then
            mode=PlayMode
            graphics=(-force-gfx-direct)
            export TOUCHLINE_CAPTURE=1
            filter=(-testFilter SceneFlowTests.CaptureMenu)
        elif [[ "$1" == PitchCapture ]]; then
            mode=PlayMode
            graphics=()
            filter=(-testFilter PitchTests.CapturePitch)
        elif [[ "$1" == MilestoneCapture ]]; then
            mode=PlayMode
            # Avoid missing or oversized UI Toolkit glyphs in Metal batch captures.
            graphics=(-force-gfx-direct)
            filter=(-testFilter SceneFlowTests.CaptureMilestones)
        elif [[ "$1" == MatchdayCapture ]]; then
            mode=PlayMode
            graphics=(-force-gfx-direct)
            filter=(-testFilter SceneFlowTests.CaptureMatchday)
        elif [[ "$1" == MatchCapture ]]; then
            mode=PlayMode
            graphics=()
            filter=(-testFilter FixtureTests.RenderFixture)
        elif [[ "$1" == EyeCapture ]]; then
            mode=PlayMode
            graphics=()
            filter=(-testFilter EyeTests.CaptureEye)
        elif [[ "$1" == CityCapture ]]; then
            mode=PlayMode
            graphics=()
            filter=(-testFilter CityViewTests.CaptureCity)
        fi
        xml="$PWD/Logs/$1-$$.xml"
        run_editor "$1" -runTests -testPlatform "$mode" -testResults "$xml" ${filter[@]+"${filter[@]}"}
        python3 - "$xml" <<'PY'
import sys, xml.etree.ElementTree as ET
run = ET.parse(sys.argv[1]).getroot()
print(run.attrib)
if run.get("result") != "Passed" or int(run.get("passed", 0)) == 0:
    sys.exit("Expected passing Unity tests")
PY
        ;;
    Android|iOS)
        # Prefer the bundled SDK. Fall back to the standard Android Studio path
        # only when both the matching NDK and build tools are already present.
        studio="$HOME/Library/Android/sdk"
        bundled="$(dirname "$editor")/../../../PlaybackEngines/AndroidPlayer"
        if [[ "$1" == Android && -z "${TOUCHLINE_ANDROID_SDK+x}" &&
              ! -d "$bundled/SDK" && -d "$studio/ndk/27.2.12479018" &&
              -d "$studio/build-tools/36.0.0" ]]; then
            export TOUCHLINE_ANDROID_SDK="$studio"
        fi
        run_editor "$1" -quit -buildTarget "$1" -executeMethod MobileBuild.Run
        ;;
    *) echo "Usage: $0 Validate|Compile|EditMode|PlayMode|Capture|PitchCapture|MatchCapture|MatchdayCapture|EyeCapture|MilestoneCapture|CityCapture|Android|iOS" >&2; exit 2 ;;
esac
