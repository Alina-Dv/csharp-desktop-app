#!/usr/bin/env bash
# Run on Linux: bash packaging/build-linux.sh   ->   dist/artichaut_1.0.0_amd64.deb
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
pkg="$root/dist/deb"
rm -rf "$pkg"
mkdir -p "$pkg/DEBIAN" "$pkg/opt/artichaut" "$pkg/usr/share/applications"

dotnet publish "$root/ApiArtichaut.AvaloniaApplication" -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$pkg/opt/artichaut"
rm -f "$pkg"/opt/artichaut/*.pdb
chmod 755 "$pkg/opt/artichaut/Artichaut"

cat > "$pkg/DEBIAN/control" <<CONTROL
Package: artichaut
Version: 1.0.0
Architecture: amd64
Maintainer: Artichaut team <team@example.com>
Depends: libx11-6, libice6, libsm6, libfontconfig1, libicu78 | libicu76 | libicu74 | libicu72 | libicu70
Description: Artichaut hotel reception application
CONTROL
# keeps the server address when the package is updated
echo "/opt/artichaut/appsettings.json" > "$pkg/DEBIAN/conffiles"

cat > "$pkg/usr/share/applications/artichaut.desktop" <<DESKTOP
[Desktop Entry]
Type=Application
Name=Artichaut Hotel
Exec=/opt/artichaut/Artichaut
Terminal=false
Categories=Office;
DESKTOP

dpkg-deb --build --root-owner-group "$pkg" "$root/dist/artichaut_1.0.0_amd64.deb"
