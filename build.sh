#!/bin/bash
# Build script for Champion Boxing APK
# Supports: Local build (Godot + .NET + Android SDK) OR GitHub Actions cloud build

set -e

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
BUILD_DIR="$PROJECT_DIR/builds"
EXPORT_PRESET="Android"
CONFIGURATION="${1:-debug}"  # debug or release

echo "=== Champion Boxing APK Builder ==="
echo "Project: $PROJECT_DIR"
echo "Config:  $CONFIGURATION"
echo ""

# Check if running in GitHub Actions
if [ -n "$GITHUB_ACTIONS" ]; then
    echo "🤖 Running in GitHub Actions - using cloud build environment"
    GODOT_CMD="/tmp/godot/godot"
    DOTNET_CMD="/opt/dotnet/dotnet"
else
    # Local build - check prerequisites
    check_cmd() {
        if ! command -v "$1" &> /dev/null; then
            echo "❌ Missing: $1"
            echo "   $2"
            echo ""
            echo "💡 Alternative: Use GitHub Actions cloud build (no local setup needed!)"
            echo "   1. Push this repo to GitHub"
            echo "   2. Go to Actions tab → 'Build Android APK' → Run workflow"
            echo "   3. Download APK from Artifacts"
            exit 1
        fi
    }

    check_cmd "godot4" "Install Godot 4.3: https://godotengine.org/download"
    check_cmd "dotnet" "Install .NET 8 SDK: https://dotnet.microsoft.com/download"
    check_cmd "java" "Install Java 17: apt install openjdk-17-jdk"

    GODOT_CMD="godot4"
    DOTNET_CMD="dotnet"

    # Verify Android SDK
    if [ -z "$ANDROID_HOME" ] && [ -z "$ANDROID_SDK_ROOT" ]; then
        echo "❌ ANDROID_HOME or ANDROID_SDK_ROOT not set"
        echo "   export ANDROID_HOME=\$HOME/Android/Sdk"
        echo ""
        echo "💡 Alternative: Use GitHub Actions cloud build (no local setup needed!)"
        exit 1
    fi

    SDK_ROOT="${ANDROID_HOME:-$ANDROID_SDK_ROOT}"
    if [ ! -d "$SDK_ROOT/platforms/android-34" ]; then
        echo "❌ Android SDK 34 not found at $SDK_ROOT"
        echo "   Run: sdkmanager \"platforms;android-34\" \"build-tools;34.0.0\" \"ndk;26.1.10909125\""
        echo ""
        echo "💡 Alternative: Use GitHub Actions cloud build (no local setup needed!)"
        exit 1
    fi
fi

# Create builds directory
mkdir -p "$BUILD_DIR"

# Generate debug keystore if needed
KEYSTORE_DIR="$HOME/.local/share/godot/app_userdata/ChampionBoxing"
KEYSTORE_FILE="$KEYSTORE_DIR/debug.keystore"
if [ ! -f "$KEYSTORE_FILE" ]; then
    echo "🔐 Generating debug keystore..."
    mkdir -p "$KEYSTORE_DIR"
    keytool -genkeypair \
        -alias androiddebugkey \
        -keypass android \
        -keystore "$KEYSTORE_FILE" \
        -storepass android \
        -dname "CN=Android Debug,O=Android,C=US" \
        -keyalg RSA -keysize 2048 -validity 10000
fi

# Restore .NET packages
echo "📦 Restoring .NET packages..."
$DOTNET_CMD restore "$PROJECT_DIR/ChampionBoxing.csproj"

# Build C# project
echo "🔨 Building C# project ($CONFIGURATION)..."
$DOTNET_CMD build "$PROJECT_DIR/ChampionBoxing.csproj" -c Release --no-restore

# Export APK
APK_NAME="ChampionBoxing.apk"
APK_PATH="$BUILD_DIR/$APK_NAME"

echo "📱 Exporting Android APK..."
if [ "$CONFIGURATION" = "release" ]; then
    $GODOT_CMD --headless --export-release "$EXPORT_PRESET" "$APK_PATH"
else
    $GODOT_CMD --headless --export-debug "$EXPORT_PRESET" "$APK_PATH"
fi

# Verify output
if [ -f "$APK_PATH" ]; then
    SIZE=$(du -h "$APK_PATH" | cut -f1)
    echo ""
    echo "✅ Build successful!"
    echo "   APK: $APK_PATH ($SIZE)"
    echo ""
    echo "📲 Install on device:"
    echo "   adb install -r $APK_PATH"
else
    echo "❌ Build failed - APK not found at $APK_PATH"
    exit 1
fi