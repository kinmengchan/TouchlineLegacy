#!/bin/bash
# Use the frames from TOUCHLINE_KICK_MOVIE=1 TOUCHLINE_MOTION_MOVIE=1 scripts/unity.sh MatchCapture.
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p Builds/Review
test -f Logs/Kicks/311.png
test -f Logs/Motion/203.png

# Each 60 Hz take has 39 frames from each camera. Stack matching ticks at quarter speed.
ffmpeg -loglevel error -n -framerate 60 -i Logs/Kicks/%03d.png \
    -filter_complex "[0:v]trim=end_frame=312,crop=780:1460:0:120,split=2[a][b];\
[a]select='lt(mod(n,78),39)',setpts=N/(15*TB)[side];\
[b]select='gte(mod(n,78),39)',setpts=N/(15*TB)[front];\
[side][front]hstack=inputs=2,scale=1248:1168[out]" \
    -map '[out]' -r 15 -frames:v 156 -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart \
    Builds/Review/Touchline-Kicks-Slow.mp4
ffmpeg -loglevel error -n -framerate 30 -i Logs/Motion/%03d.png -frames:v 204 \
    -c:v libx264 -pix_fmt yuv420p -crf 17 -movflags +faststart Builds/Review/Touchline-Kicks-Match.mp4
