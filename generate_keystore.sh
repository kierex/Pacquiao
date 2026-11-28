#!/bin/bash
# Generate debug keystore for Android development

KEYSTORE_DIR="$HOME/.local/share/godot/app_userdata/ChampionBoxing"
KEYSTORE_FILE="$KEYSTORE_DIR/debug.keystore"

mkdir -p "$KEYSTORE_DIR"

if [ -f "$KEYSTORE_FILE" ]; then
    echo "Debug keystore already exists at $KEYSTORE_FILE"
    exit 0
fi

echo "Generating debug keystore..."

keytool -genkeypair \
    -alias androiddebugkey \
    -keypass android \
    -keystore "$KEYSTORE_FILE" \
    -storepass android \
    -dname "CN=Android Debug,O=Android,C=US" \
    -keyalg RSA \
    -keysize 2048 \
    -validity 10000

echo "Debug keystore created at $KEYSTORE_FILE"
echo "Alias: androiddebugkey"
echo "Password: android"