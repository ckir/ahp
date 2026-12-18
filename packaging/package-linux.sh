#!/bin/bash
# Linux packaging script for AHP application
# Creates AppImage and tar.gz

set -e

PUBLISH_DIR="$1"
ASSET_NAME="$2"
OUTPUT_DIR="./packaging/output"

mkdir -p "$OUTPUT_DIR"

echo "Packaging $ASSET_NAME from $PUBLISH_DIR"

# Create tar.gz
tar -czf "$OUTPUT_DIR/${ASSET_NAME}.tar.gz" -C "$PUBLISH_DIR" .

echo "Created $OUTPUT_DIR/${ASSET_NAME}.tar.gz"

# Create AppImage (requires appimagetool)
if command -v appimagetool &> /dev/null; then
    echo "Creating AppImage..."
    # Create AppDir structure
    APPDIR="$OUTPUT_DIR/${ASSET_NAME}.AppDir"
    mkdir -p "$APPDIR/usr/bin"
    mkdir -p "$APPDIR/usr/share/applications"
    mkdir -p "$APPDIR/usr/share/icons/hicolor/256x256/apps"
    
    cp -r "$PUBLISH_DIR"/* "$APPDIR/usr/bin/"
    
    # Create desktop file
    cat > "$APPDIR/usr/share/applications/ahp.desktop" <<EOF
[Desktop Entry]
Name=AHP Decision Analysis
Comment=Analytic Hierarchy Process / Analytic Network Process Decision Analysis
Exec=ahp
Icon=ahp
Type=Application
Categories=Office;Science;
Terminal=false
EOF
    
    # Create a simple icon (placeholder)
    convert -size 256x256 xc:#1976D2 "$APPDIR/usr/share/icons/hicolor/256x256/apps/ahp.png" 2>/dev/null || \
    echo "ImageMagick not available, skipping icon creation"
    
    # Create AppRun
    cat > "$APPDIR/AppRun" <<'EOF'
#!/bin/bash
HERE="$(dirname "$(readlink -f "${0}")")"
export LD_LIBRARY_PATH="${HERE}/usr/bin:${LD_LIBRARY_PATH}"
exec "${HERE}/usr/bin/AHP.Presentation" "$@"
EOF
    chmod +x "$APPDIR/AppRun"
    
    # Build AppImage
    ARCH=x86_64 appimagetool "$APPDIR" "$OUTPUT_DIR/${ASSET_NAME}.AppImage" || echo "AppImage creation failed"
    
    # Cleanup
    rm -rf "$APPDIR"
else
    echo "appimagetool not found, skipping AppImage creation"
fi

echo "Linux packaging complete"