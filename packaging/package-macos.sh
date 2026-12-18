#!/bin/bash
# macOS packaging script for AHP application
# Creates .dmg and .tar.gz

set -e

PUBLISH_DIR="$1"
ASSET_NAME="$2"
OUTPUT_DIR="./packaging/output"

mkdir -p "$OUTPUT_DIR"

echo "Packaging $ASSET_NAME from $PUBLISH_DIR"

# Create tar.gz
tar -czf "$OUTPUT_DIR/${ASSET_NAME}.tar.gz" -C "$PUBLISH_DIR" .
echo "Created $OUTPUT_DIR/${ASSET_NAME}.tar.gz"

# Create .dmg
DMG_PATH="$OUTPUT_DIR/${ASSET_NAME}.dmg"
VOLUME_NAME="AHP Decision Analysis"

# Create temporary directory for DMG contents
DMG_TEMP="$OUTPUT_DIR/${ASSET_NAME}_dmg_temp"
rm -rf "$DMG_TEMP"
mkdir -p "$DMG_TEMP"

# Copy app bundle (create .app structure)
APP_BUNDLE="$DMG_TEMP/AHP Decision Analysis.app"
mkdir -p "$APP_BUNDLE/Contents/MacOS"
mkdir -p "$APP_BUNDLE/Contents/Resources"

# Create Info.plist
cat > "$APP_BUNDLE/Contents/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>
    <string>AHP Decision Analysis</string>
    <key>CFBundleDisplayName</key>
    <string>AHP Decision Analysis</string>
    <key>CFBundleIdentifier</key>
    <string>com.ahp.decisionanalysis</string>
    <key>CFBundleVersion</key>
    <string>1.0.0</string>
    <key>CFBundleShortVersionString</key>
    <string>1.0.0</string>
    <key>CFBundleExecutable</key>
    <string>AHP.Presentation</string>
    <key>CFBundleIconFile</key>
    <string>AppIcon</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleSignature</key>
    <string>????</string>
    <key>LSMinimumSystemVersion</key>
    <string>10.15</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>LSApplicationCategoryType</key>
    <string>public.app-category.productivity</string>
</dict>
</plist>
EOF

# Copy executable
cp "$PUBLISH_DIR/AHP.Presentation" "$APP_BUNDLE/Contents/MacOS/"
chmod +x "$APP_BUNDLE/Contents/MacOS/AHP.Presentation"

# Copy all other published files
cp -r "$PUBLISH_DIR"/* "$APP_BUNDLE/Contents/MacOS/" 2>/dev/null || true

# Create placeholder icon
ICON_PATH="$APP_BUNDLE/Contents/Resources/AppIcon.icns"
if command -v sips &> /dev/null; then
    # Create a simple icon using sips
    ICONSET_DIR="$OUTPUT_DIR/AppIcon.iconset"
    mkdir -p "$ICONSET_DIR"
    # Create a blue square as base
    sips -s format png --resampleWidth 1024 --resampleHeight 1024 /System/Library/CoreServices/CoreTypes.bundle/Contents/Resources/GenericApplicationIcon.icns --out "$ICONSET_DIR/icon_512x512.png" 2>/dev/null || true
    # Create other sizes
    for size in 16 32 64 128 256 512; do
        sips -z $size $size "$ICONSET_DIR/icon_512x512.png" --out "$ICONSET_DIR/icon_${size}x${size}.png" 2>/dev/null || true
        sips -z $((size*2)) $((size*2)) "$ICONSET_DIR/icon_512x512.png" --out "$ICONSET_DIR/icon_${size}x${size}@2x.png" 2>/dev/null || true
    done
    iconutil -c icns "$ICONSET_DIR" -o "$ICON_PATH" 2>/dev/null || true
    rm -rf "$ICONSET_DIR"
fi

# Create DMG
hdiutil create -volname "$VOLUME_NAME" -srcfolder "$DMG_TEMP" -ov -format UDZO "$DMG_PATH" 2>/dev/null || {
    echo "hdiutil failed, trying alternative method..."
    hdiutil create -volname "$VOLUME_NAME" -srcfolder "$DMG_TEMP" -ov "$DMG_PATH"
}

# Cleanup
rm -rf "$DMG_TEMP"

echo "Created $DMG_PATH"
echo "macOS packaging complete"