#!/usr/bin/env bash
set -euo pipefail

RID="linux-x64"
VERSION="1.6.0"

while [[ $# -gt 0 ]]; do
  case "$1" in
    --rid)
      RID="${2:-}"
      shift 2
      ;;
    --version)
      VERSION="${2:-}"
      shift 2
      ;;
    -h|--help)
      echo "Usage: $0 [--rid linux-x64|linux-arm64] [--version 1.5.0]"
      exit 0
      ;;
    *)
      echo "Unknown option: $1" >&2
      exit 1
      ;;
  esac
done

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../../.." && pwd)"
PROJECT_PATH="$REPO_ROOT/linux/src/SnakeUSBIP.Linux/SnakeUSBIP.Linux.csproj"
OUT_ROOT="$REPO_ROOT/dist/linux/$RID"
PUBLISH_DIR="$OUT_ROOT/publish"
STAGE_DIR="$OUT_ROOT/stage"

rm -rf "$OUT_ROOT"
mkdir -p "$PUBLISH_DIR" "$STAGE_DIR"

dotnet publish "$PROJECT_PATH" \
  -c Release \
  -r "$RID" \
  --self-contained true \
  -p:Version="$VERSION" \
  -o "$PUBLISH_DIR"

cp -a "$PUBLISH_DIR"/. "$STAGE_DIR/"
cp "$REPO_ROOT/scripts/snakeusbip-ctl" "$STAGE_DIR/snakeusbip-ctl"
cp "$SCRIPT_DIR/snakeusbip.desktop" "$STAGE_DIR/snakeusbip.desktop"
cp "$SCRIPT_DIR/com.oscarlosu.snakeusbip.policy" "$STAGE_DIR/com.oscarlosu.snakeusbip.policy"
chmod 755 "$STAGE_DIR/SnakeUSBIP.Linux" "$STAGE_DIR/snakeusbip-ctl"

cat > "$STAGE_DIR/install-desktop.sh" << 'EOF'
#!/usr/bin/env bash
set -euo pipefail
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
install -d /opt/snakeusbip /usr/local/bin /usr/share/applications /usr/share/polkit-1/actions
cp -a "$HERE"/. /opt/snakeusbip/
ln -sf /opt/snakeusbip/SnakeUSBIP.Linux /usr/bin/snakeusbip
install -m 755 "$HERE/snakeusbip-ctl" /usr/local/bin/snakeusbip-ctl
install -m 644 "$HERE/snakeusbip.desktop" /usr/share/applications/snakeusbip.desktop
install -m 644 "$HERE/com.oscarlosu.snakeusbip.policy" /usr/share/polkit-1/actions/com.oscarlosu.snakeusbip.policy
echo "SnakeUSBIP Linux desktop integration installed."
EOF
chmod 755 "$STAGE_DIR/install-desktop.sh"

TAR_NAME="SnakeUSBIP-Linux-${RID}-v${VERSION}.tar.gz"
tar -C "$STAGE_DIR" -czf "$OUT_ROOT/$TAR_NAME" .
echo "Built tarball: $OUT_ROOT/$TAR_NAME"

if command -v dpkg-deb >/dev/null 2>&1; then
  DEB_ARCH="amd64"
  if [[ "$RID" == "linux-arm64" ]]; then
    DEB_ARCH="arm64"
  fi
  DEB_ROOT="$OUT_ROOT/deb"
  mkdir -p "$DEB_ROOT/DEBIAN" \
           "$DEB_ROOT/opt/snakeusbip" \
           "$DEB_ROOT/usr/bin" \
           "$DEB_ROOT/usr/local/bin" \
           "$DEB_ROOT/usr/share/applications" \
           "$DEB_ROOT/usr/share/polkit-1/actions"
  cp -a "$PUBLISH_DIR"/. "$DEB_ROOT/opt/snakeusbip/"
  install -m 755 "$REPO_ROOT/scripts/snakeusbip-ctl" "$DEB_ROOT/usr/local/bin/snakeusbip-ctl"
  install -m 644 "$SCRIPT_DIR/snakeusbip.desktop" "$DEB_ROOT/usr/share/applications/snakeusbip.desktop"
  install -m 644 "$SCRIPT_DIR/com.oscarlosu.snakeusbip.policy" "$DEB_ROOT/usr/share/polkit-1/actions/com.oscarlosu.snakeusbip.policy"
  ln -sf /opt/snakeusbip/SnakeUSBIP.Linux "$DEB_ROOT/usr/bin/snakeusbip"

  cat > "$DEB_ROOT/DEBIAN/control" << EOF
Package: snakeusbip
Version: $VERSION
Section: net
Priority: optional
Architecture: $DEB_ARCH
Depends: libc6, libgcc-s1, libstdc++6, policykit-1 | pkexec
Maintainer: oscarlosu-lab <https://github.com/oscarlosu-lab/SnakeUSBIP>
Description: Free, open-source USB-over-IP client and server GUI for Linux
EOF
  dpkg-deb --build "$DEB_ROOT" "$OUT_ROOT/snakeusbip_${VERSION}_${DEB_ARCH}.deb"
  echo "Built deb: $OUT_ROOT/snakeusbip_${VERSION}_${DEB_ARCH}.deb"
else
  echo "dpkg-deb not found; skipped .deb build."
fi

if command -v appimagetool >/dev/null 2>&1; then
  APPDIR="$OUT_ROOT/SnakeUSBIP.AppDir"
  mkdir -p "$APPDIR/usr/bin" "$APPDIR/usr/share/applications"
  cp -a "$PUBLISH_DIR"/. "$APPDIR/usr/bin/"
  cp "$SCRIPT_DIR/snakeusbip.desktop" "$APPDIR/snakeusbip.desktop"
  cat > "$APPDIR/AppRun" << 'EOF'
#!/usr/bin/env bash
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
exec "$HERE/usr/bin/SnakeUSBIP.Linux" "$@"
EOF
  chmod 755 "$APPDIR/AppRun"
  appimagetool "$APPDIR" "$OUT_ROOT/SnakeUSBIP-${RID}-v${VERSION}.AppImage"
  echo "Built AppImage: $OUT_ROOT/SnakeUSBIP-${RID}-v${VERSION}.AppImage"
else
  echo "appimagetool not found; skipped AppImage build."
fi
