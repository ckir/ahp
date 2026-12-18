#!/bin/bash
# Linux packaging script for AHP application
# Creates tar.gz and AppImage
#
# Usage: package-linux.sh <publish-dir> <asset-name>
# Set REQUIRE_APPIMAGE=1 to fail if appimagetool is missing.

set -euo pipefail

PUBLISH_DIR="$1"
ASSET_NAME="$2"
OUTPUT_DIR="./packaging/output"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

mkdir -p "$OUTPUT_DIR"

echo "Packaging $ASSET_NAME from $PUBLISH_DIR"

# Create tar.gz
tar -czf "$OUTPUT_DIR/${ASSET_NAME}.tar.gz" -C "$PUBLISH_DIR" .
echo "Created $OUTPUT_DIR/${ASSET_NAME}.tar.gz"

# Create AppImage (requires appimagetool)
if command -v appimagetool &> /dev/null; then
    echo "Creating AppImage..."
    APPDIR="$OUTPUT_DIR/${ASSET_NAME}.AppDir"
    rm -rf "$APPDIR"
    mkdir -p "$APPDIR/usr/bin"
    cp -r "$PUBLISH_DIR"/. "$APPDIR/usr/bin/"
    chmod +x "$APPDIR/usr/bin/AHP.Presentation"

    # appimagetool requires the .desktop file and icon at the AppDir root
    cat > "$APPDIR/ahp.desktop" <<EOF
[Desktop Entry]
Name=AHP Decision Analysis
Comment=Analytic Hierarchy Process / Analytic Network Process Decision Analysis
Exec=AHP.Presentation
Icon=ahp
Type=Application
Categories=Office;Science;
Terminal=false
EOF

    # Placeholder icon generated without ImageMagick
    python3 "$SCRIPT_DIR/make-icon.py" "$APPDIR/ahp.png"

    cat > "$APPDIR/AppRun" <<'EOF'
#!/bin/bash
HERE="$(dirname "$(readlink -f "${0}")")"
export LD_LIBRARY_PATH="${HERE}/usr/bin:${LD_LIBRARY_PATH:-}"
exec "${HERE}/usr/bin/AHP.Presentation" "$@"
EOF
    chmod +x "$APPDIR/AppRun"

    # --appimage-extract-and-run lets appimagetool work without FUSE (CI runners)
    ARCH=x86_64 appimagetool --appimage-extract-and-run "$APPDIR" "$OUTPUT_DIR/${ASSET_NAME}.AppImage" \
        || ARCH=x86_64 appimagetool "$APPDIR" "$OUTPUT_DIR/${ASSET_NAME}.AppImage"

    rm -rf "$APPDIR"
    echo "Created $OUTPUT_DIR/${ASSET_NAME}.AppImage"
elif [ "${REQUIRE_APPIMAGE:-0}" = "1" ]; then
    echo "appimagetool not found but REQUIRE_APPIMAGE=1" >&2
    exit 1
else
    echo "appimagetool not found, skipping AppImage creation"
fi

echo "Linux packaging complete"
