#!/bin/bash
# YoTools macOS .app 打包脚本
set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
APP_DIR="$SCRIPT_DIR/publish/YoTools.app"
RUNTIME="${1:-osx-arm64}"

echo "🔨 正在发布 ($RUNTIME)..."
dotnet publish "$SCRIPT_DIR/YoTools.Desktop/YoTools.Desktop.csproj" \
  -c Release -r "$RUNTIME" --self-contained true \
  -o "$APP_DIR/Contents/MacOS"

echo "🎨 复制图标..."
mkdir -p "$APP_DIR/Contents/Resources"
cp "$SCRIPT_DIR/YoTools/Assets/app.icns" "$APP_DIR/Contents/Resources/app.icns"

echo "🔑 设置执行权限..."
chmod +x "$APP_DIR/Contents/MacOS/YoTools.Desktop"

echo ""
echo "✅ 打包完成: $APP_DIR"
echo ""

if [[ "$2" == "--dmg" ]]; then
  echo "📦 正在创建 DMG..."
  hdiutil create -volname YoTools -srcfolder "$APP_DIR" \
    -ov -format UDZO "$SCRIPT_DIR/publish/YoTools.dmg"
  echo "✅ DMG 创建完成: $SCRIPT_DIR/publish/YoTools.dmg"
fi
