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
    MatchLab)
        first=${TL_FIRST-872101}
        count=${TL_PAIRS-5}
        strikes=${TL_STRIKES-200}
        for value in "$first" "$count" "$strikes"; do
            [[ "$value" =~ ^[1-9][0-9]{0,9}$ ]] || { echo "Expected a positive decimal integer" >&2; exit 2; }
        done
        if (( first > 2000000000 || count > 10000 || strikes > 10000 )) ||
           [[ ! ${TL_KEYS-1} =~ ^[01]$ ]]; then
            echo "Check MatchLab parameter ranges in docs/MatchLab.md" >&2
            exit 2
        fi
        # Bound each NUnit run. A partial run never reaches the final report.
        for ((offset=0; offset<count; offset+=40)); do
            size=$((count-offset))
            if (( size>40 )); then size=40; fi
            echo "MatchLab seeds $((first+offset)) through $((first+offset+size-1))"
            TL_FIRST=$((first+offset)) TL_PAIRS=$size TL_STRIKES=$strikes "$0" MatchLabBatch
            if (( offset==0 )); then
                cp Logs/MatchLab.csv Logs/MatchLab.pending
                cp Logs/MatchStrikes.csv Logs/MatchStrikes.pending
                strikes=1
            else
                tail -n +2 Logs/MatchLab.csv >> Logs/MatchLab.pending
            fi
        done
        mv Logs/MatchLab.pending Logs/MatchLab.csv
        mv Logs/MatchStrikes.pending Logs/MatchStrikes.csv
        python3 scripts/match_lab.py | tee Logs/MatchLab.txt
        ;;
    EditMode|PlayMode|MatchLabBatch|Capture|PitchCapture|MatchCapture|MatchdayCapture|EyeCapture|MilestoneCapture|CityCapture)
        mode=$1
        filter=()
        if [[ "$1" == MatchLabBatch ]]; then
            mode=EditMode
            filter=(-testFilter MatchLabTests.Export)
        elif [[ "$1" == PlayMode ]]; then
            # URP scene transitions allocate render textures even outside capture tests.
            graphics=(-force-gfx-direct)
        elif [[ "$1" == Capture ]]; then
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
        # Mobile builds need graphics to render the launcher textures.
        graphics=()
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
    *) echo "Usage: $0 Validate|Compile|EditMode|PlayMode|MatchLab|Capture|PitchCapture|MatchCapture|MatchdayCapture|EyeCapture|MilestoneCapture|CityCapture|Android|iOS" >&2; exit 2 ;;
esac
