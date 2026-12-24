#!/bin/bash
# Builds build/TimeGlassPets.app (Apple Silicon + Intel) and build/TimeGlassPets.zip
set -euo pipefail
cd "$(dirname "$0")"
APP=build/TimeGlassPets.app
rm -rf build
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources" build/TimeGlassPets.iconset

swiftc -O -target arm64-apple-macos11 Sources/*.swift -o build/arm64 & a=$!
swiftc -O -target x86_64-apple-macos11 Sources/*.swift -o build/x86_64 & b=$!
swiftc Sources/{Drawing,Pets,Scenes,TimerView}.swift Tools/main.swift -o build/render & c=$!
wait $a; wait $b; wait $c

lipo -create build/arm64 build/x86_64 -output "$APP/Contents/MacOS/TimeGlassPets"
build/render docs build/TimeGlassPets.iconset
iconutil -c icns build/TimeGlassPets.iconset -o "$APP/Contents/Resources/TimeGlassPets.icns"
cp Info.plist "$APP/Contents/"
codesign --force --sign - "$APP"
ditto -c -k --norsrc --noextattr --keepParent "$APP" build/TimeGlassPets.zip
echo "Built $APP and build/TimeGlassPets.zip"
