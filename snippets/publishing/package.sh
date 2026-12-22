#!/usr/bin/env bash
# Publishes the game for Windows, Linux and both kinds of Mac, and packs
# each build into an archive in the dist folder. Run it on Linux or macOS,
# from the folder with the .sln file.
set -euo pipefail

# [snippet:Settings]
GAME="Brick Breaker"            # the AssemblyName from Resources/Identity.props
PROJECT="Platforms/DesktopGL"   # the platform project to publish
VERSION="1.0"
DIST="dist"
# [/snippet:Settings]

# [snippet:Publish]
# Downloads the packages of every project in the solution, the content builder's too.
dotnet restore

# publish <runtime identifier> <output folder>
publish() {
    dotnet publish "$PROJECT" -c Release -r "$1" --self-contained \
        -p:PublishReadyToRun=false -p:TieredCompilation=false -o "$2"
}
# [/snippet:Publish]

rm -rf "$DIST"
mkdir -p "$DIST"

# [snippet:Windows]
# Windows: a .zip with one folder in it.
publish win-x64 "$DIST/windows/$GAME"
(cd "$DIST/windows" && zip -qr "../$GAME $VERSION Windows.zip" "$GAME")
# [/snippet:Windows]

# [snippet:Linux]
# Linux: a .tar.gz, which keeps the executable's permission to run.
publish linux-x64 "$DIST/linux/$GAME"
tar -czf "$DIST/$GAME $VERSION Linux.tar.gz" -C "$DIST/linux" "$GAME"
# [/snippet:Linux]

# [snippet:Mac]
# macOS: an application bundle for each kind of processor.
# make_app <runtime identifier> <folder> <name in the archive's file name>
make_app() {
    local app="$DIST/$2/$GAME.app"
    publish "$1" "$DIST/publish/$1"
    mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
    cp -R "$DIST/publish/$1/." "$app/Contents/MacOS/"
    # Inside a bundle, MonoGame looks for Content in Contents/Resources.
    mv "$app/Contents/MacOS/Content" "$app/Contents/Resources/"
    mv "$app/Contents/MacOS/Info.plist" "$app/Contents/"
    cp Resources/macOS/Icon.icns "$app/Contents/Resources/"
    tar -czf "$DIST/$GAME $VERSION $3.tar.gz" -C "$DIST/$2" "$GAME.app"
}

make_app osx-arm64 mac-arm64 "macOS Apple Silicon"
make_app osx-x64 mac-x64 "macOS Intel"
# [/snippet:Mac]

ls -lh "$DIST"/*.zip "$DIST"/*.tar.gz
