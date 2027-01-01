# CHANGELOG - SnakeUSBIP

## [2.0.2] - 2027-01-01

**This is the last version of SnakeUSBIP.** Development continues in **[USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere)**.

### Changed
- **The update notice now offers USBAnywhere**: from this version, Windows, Linux, macOS and Android look for updates in USBAnywhere instead of SnakeUSBIP.
- **Windows, installed version**: the USBAnywhere installer offers to uninstall SnakeUSBIP and keeps your settings, favorites and start-with-Windows choice.
- **Windows, portable server**: the update replaces the program in the same folder and keeps your settings. The portable client opens the downloaded ZIP so you can extract it yourself.
- **Android**: USBAnywhere installs as a separate app. Set it up, then uninstall SnakeUSBIP by hand.

### Added
- **Take a device back (Windows server)**: the owner can disconnect a remote user from the server window. The device is released at once, and that computer cannot take it again for 5 minutes unless someone else uses it first or you stop and share it again.
- **Other USB sharing programs (Windows)**: the activity log tells you when VirtualHere, USB Network Gate, USB Redirector or FlexiHub is running. Nothing is closed or blocked.

### Fixed
- **Controllers lost in the middle of a stream (Windows)**: when a device comes back with another USB bus ID, for example after turning a controller off and on, the client finds it again and stops trying the old address. Thanks to **[@MoisQT](https://github.com/MoisQT)** for testing it on real hardware and reporting it.
- **Devices taken back by the server owner (Windows)**: the client tells you and stops reconnecting by itself.
- **Release requests without an answer (Windows)**: after you ask another user to release a device, the client now tells you if the request was accepted, declined or expired.
- **TLS connections and sleep (Windows)**: devices connected through TLS are no longer treated as lost, and after the PC wakes up `only-during-stream` favorites are restored only if a stream is active.
- **Devices "not available" after restarting Windows**: if Windows left the USB capture driver stopped, the server now starts it. Before, sharing kept failing until the driver was reinstalled.
- **Devices stay shared after a client releases them (Windows server)**, and the log explains why a device could not be handed to a client.
- **Linux suspend and resume**: devices attached through a TCP port other than 3240 are restored through that same port.
- **Device policies now apply (Android)**: **Stream Only** and the other per-device policies were saved but had no effect. They now decide which devices clients can see and use. Every device starts on **Always PC**, so nothing changes unless you choose another policy; choose it again if you had set one before.
- **Internal Bluetooth and Wi-Fi chips are not shared by default (Android)**: wireless chips connected inside the phone, tablet or TV box stay private until you share them yourself.
- **Empty box instead of the diagnostics icon**: the diagnostics and log export buttons on Windows now use an icon that Windows can draw.
- **Uninstalling the Windows server while it is open**: the uninstaller now closes the server first. Before, it kept running and its program file was left behind.
- **Updating on macOS**: after the download, Finder now shows the new version. Before, it was unpacked in a hidden temporary folder and the update notice just disappeared.
- **Clear answer when a USB device is in use (Windows)**: connecting to a device that a program holds open no longer waits for more than a minute; the client says it is in use, in your language.
- **USB permission requested when the server starts (Android)**: Android is now asked for permission as soon as the server starts for USB devices you already chose to share, one dialog at a time and once per connection. If you deny it, the app does not ask again on its own; the **Grant Android USB Permission** button still does. Thanks to **[@MoisQT](https://github.com/MoisQT)** for reporting it and for the idea (`MoisQT/USBAnywhere-Android@5b57ffb9`).

## [2.0.1] - 2026-12-31

### Added
- **Update notice**: Windows, Linux, macOS and Android show a banner when a new version is available, with a 24-hour snooze and a skip-version option. Downloads are checked against the published SHA-256 before use.

### Fixed
- **Stream-only favorites reattached after the stream ended**: `ConnectionMonitorService` no longer reconnects `only-during-stream` favorites while no stream is active. Reconnection during a stream, `always` and `manual` favorites, and other devices with the same `VID:PID` are unchanged. Thanks to **[@MoisQT](https://github.com/MoisQT)** for the report, the proposed fix and the test cases (`USBAnywhere#49`).
- **Linux `snakeusbip-ctl` crash with attached devices**: `attach`, `detach` and `suspend` no longer fail when a device is already attached; the local vhci port and the remote TCP port are now kept separate.

### Notes
- **Unrecognized streaming programs**: `only-during-stream` recognizes Sunshine, Apollo, Vibepollo, Vibeshine, Parsec and Steam Remote Play. With any other program (for example, Virtual Desktop), choose `always`: without a recognized stream, `only-during-stream` favorites are no longer reconnected after a network drop.

## [2.0.0] - 2026-12-29

### Added & Changed
- **Unified Major Release (`v2.0.0`, Android `versionCode 23`)**: Aligns Windows Client, Windows Server, Linux Desktop GUI, macOS Swift Server, and Android App on `v2.0.0`.
- **Mutual TLS 1.3 / 1.2 Secure Pairing (`#48`)**: Full parity across Windows Client (CNG ECDSA P-256), Linux Client (PKCS#8 `0600`), and Android Server (`AndroidKeyStore` + pure-Kotlin X.509 DER on TCP `3243`), with Windows 10 `mTLS 1.2` fallback, TLS 1.3 post-handshake alert classification, per-server routing, instant revocation/forget teardown, and 15-language UI.
- **Android Hardware Reliability Fixes**: Bulk-only data toggle reset on `SET_CONFIGURATION` (preserving HID/joysticks/wheels/audio), clean session release and connection-scoped `closeDevice`, and horizontal `'Copiar diag.'` button layout.
- **Opt-In Persistent USB Host Auto-Permission (`device_filter.xml`)**: Added a disabled-by-default `.UsbAutoPermissionActivity` `<activity-alias>` tied to **Auto-start on USB** with curated USB classes (excluding hubs) plus FTDI/Digilent, Xilinx Platform Cable II, ASIX AX88179, CH340/CP210x/ST-LINK/ESP32/RTL-SDR filters and `MainActivity.onNewIntent` refresh.
- **100% Native Windows Client & Server Engines**: Removed all third-party user-space CLI/MSI dependencies (`usbipd-win` and legacy helpers), using only untouched Microsoft WHQL-signed UDE client drivers (`usbip2_ude` / `usbip2_filter`) and untouched Oracle-signed **`VBoxUSB 7.2.24`** server drivers with conditional `NeedsDriverUpdate` checks.
- **Legacy `usbipd-win` Anti-Hang Migration Fix & Packaging Cleanup**: Added `PrepareLegacyServicesForUninstall(5000)`, `IsLegacyUsbipdMonitorPresent()`, regression tests, and updated `client/Publish-Release.ps1` (`433/433` client, `354/354` server, `11/11` Linux unit tests).
- **Linux Gadget BusID Support**: Added `usbip-vudc.<n>` support to `InputValidator.BusIdRegex` with 5 regression unit tests.
- **Obsidian UX, 15-Language Quick Switcher & Diagnostics**: Modernized UI styling, instant `English ↔ System` language toggle across 15 locales, and 1-click Zero-Leak diagnostic export.
- **Linux Uninstaller & Cross-Platform Portability**: Added DualSense udev rule and `snakeusbip-mcp.py` cleanup to `scripts/uninstall-server-linux.sh` and `server/scripts/uninstall-server-linux.sh`, converted `docker/Dockerfile` and `docker/entrypoint.sh` to LF, and added explicit `encoding="utf-8"` in `server/tests/test_control_suite.py`.
- **Windows Server Startup Resilience (`#20`)**: Hardened `TlsTunnelService.CreateSelfSignedCertificate` against invalid/empty/non-IDN hostnames and PKCS#12 reload failures (with `EphemeralKeySet`/in-memory fallback), lazy-initialized `TlsTunnelService` only when enabled, guarded `InitializeNotifyIcon` (setting `Icon` before `Visible = true`) and `PowerModeChanged`, and added `LogService.UnwrapException` for actionable crash dialogs and full stack chains (`StartupResilienceTests`). Thanks to **[@wzb19880917](https://github.com/wzb19880917)** for reporting the startup crash.
- **Android Auto-Share Persistence (`#19`)**: Separated temporary USB/IP control-plane `BIND`/`UNBIND` state from persistent Auto-Share preference (`UsbExportedDevice.autoShare`), rejected `BIND` against locally blocked devices, refused sessionless `UNBIND` during active imports, and added 6 regression tests (`AutoShareTest`). Thanks to **[@MoisQT](https://github.com/MoisQT)**.
- **Simplified Chinese (`zh-CN`) Localization Polish (`#35`)**: Refined terminology for *detach*, *certificate pinning*, *rotate key*, *driver not instantiated*, and *in use by*. Thanks to **[@chinalaunchkit](https://github.com/chinalaunchkit)**.
- **Community Credits**: Thanks to **[@Syntax-Read3r](https://github.com/Syntax-Read3r)** for inspiring mutual TLS secure pairing (`#48`), **[@DaydreamerPP](https://github.com/DaydreamerPP)** (`DaydreamerPP/USBAnywhere-Android@bf9f0a8c`) for inspiring the Android persistent USB `device_filter.xml` filter, **[@drxenonbloom](https://github.com/drxenonbloom)** (`#44`, `#45`), and **[@zer0ish](https://github.com/zer0ish)** (`#41`).

## [1.6.1] - 2026-12-26

### Added & Fixed
- **Universal 6-Layer USB Device Name, Revision & Class Detection (Windows Server)**: Resolves real hardware product names independently of the Windows OS language via a single-pass SetupAPI scan (`FriendlyName` → `oem*.inf` `DeviceDesc` → bus-reported `iProduct` with `&MI_xx` composite fallback → DirectInput/Joystick OEM registry → offline `usb.ids` + `usb.ids.extra` → cleaned `usbipd` / non-generic WMI / USB-IF `CompatibleIds` class fallback).
- **Offline `usb.ids` + `usb.ids.extra` Bundled in Windows Server (`ServerUsbIdsService`)**: Links `usb.ids` and `usb.ids.extra` into the server output and Inno Setup installer, filtering out generic placeholder entries.
- **Hardware Revision (`Rev`) & Icon/Type Accuracy**: Extracts `REV_xxxx` from `HardwareIds`, keeps `Revision` and `UsbClassCategory` synced on refresh, prevents RGB/LED controllers from classifying as Game Controllers, and adds USB-IF `CompatibleIds` fallback (`275/275` server tests).

## [1.6.0] - 2026-12-26

### Added & Fixed
- **Multi-User & Shared Teams Parity**: Server-side device nicknames, strict Shared-Only mode, occupant tracking with 15 s explicit `CLAIM` grace window, and interactive `REQUEST_RELEASE` / `POLL_REQUESTS` / `RESPOND_RELEASE` / `RELEASE_STATUS` workflow localized across all 15 languages.
- **Custom USB/IP TCP Port**: Fixed `VhciNativeClient` port propagation on attach/detach and added configurable listening port across Windows Server, Windows Client, and Linux CLI (`snakeusbip-ctl policy port <port>`).
- **Stale Server, Linux & TLS Hardening**: Prevents stale online server entries, hardens Linux USB port discovery, adds Avahi `platform=linux` TXT metadata, surfaces `NO_INSTANCIADO` as a clear warning, and adds TCP `NoDelay`, keep-alive (`20/5/3`), `AllowRenegotiation = false`, and 10 s handshake timeout in `TlsTunnelService`.
- **macOS Swift Universal Binary & Backpressure Hardening**: Per-endpoint URB quotas (`32`), decoupled bounded TCP reply writer (`256`, `5 s`), hardened `selectAlternateInterface`, interface-pause retry, benign HID stall handling, `HidIdleRateTracker`, Bonjour `audio=1` TXT metadata, and split path-filtered `ci-macos.yml`.
- **Android Hardening (`versionCode 21`)**: `EAGAIN` handling, `EndpointBackpressureTracker`, `ReplyWriteQueue` (`256`, `5 s`), 30 s async OUT timeout, `tcpNoDelay`/`keepAlive`, `ACTION_DISCONNECT_CLIENTS`, NSD TXT metadata (`proto`/`platform`/`audio=1`), and compact `ServerTab` status + Disconnect button across all 15 locales.

## [1.5.1] - 2026-12-24

### Added & Fixed
- **Protocol Framing & High-Speed `bInterval` Safety**: Added zero-allocation URB/payload bounds checks (`UsbipWireGuard`), fragmented TCP stream buffering (`FragmentedStreamBuffer` on macOS and `readFully` on Android), strict `OP_REP_DEVLIST` bounds validation, and High-Speed `bInterval` microframe clamping across Windows, macOS, and Android.
- **macOS Server `.app` Bundle, LaunchAgent & `EP0` Protection**: Added `SnakeUSBIP Server.app` bundle packaging with conditional Developer ID signing/notarization in `release.yml`, user LaunchAgent support, `EINTR` retry, `EndpointPauseCoordinator` protecting `EP0` control transfers, and HS HID `bInterval` handling.
- **Windows Tray Autostart & Notification Controls**: Added **Start with Windows** and **Desktop notifications** system-tray toggles localized across all 15 languages, plus dynamic notification version reporting.

## [1.5.0] - 2026-12-16

### Added & Updated
- **Anonymous hardware fingerprints on Android & macOS**: `AndroidDiagnosticsExporter` (`hardware_fingerprint.json` in diagnostic ZIPs) and macOS `DiagnosticsExporter` (`hardware_fingerprint.json` in diagnostic bundles) export anonymized USB capability metadata (`vid_pid`, USB class, interface/serial presence) without IPs, hostnames, paths, or raw serials, verified by unit tests.
- **Linux client release packaging**: `.github/workflows/release.yml` (`build-linux-server`) now sets up `.NET 9.0` and builds `SnakeUSBIP.Linux` packages via `client/packaging/linux/build-linux-packages.sh --rid linux-x64 --version "$VERSION"`, publishing `.tar.gz` and `.deb` artifacts into `dist-linux/`.
- **Dependencies & CI toolchain**: Updated `Microsoft.Extensions.*` (`10.0.16`), `System.Management` (`10.0.16`), Gradle Wrapper (`9.9.4`), and `gradle/actions/setup-gradle` v6 across CI, CodeQL, and Release workflows.

## [1.4.9] - 2026-12-15

### Added & Fixed
- **Interface in 15 languages**: English, Spanish, Simplified Chinese, Japanese, Korean, German, French, Portuguese, Hindi, Arabic (right-to-left), Russian, Italian, Indonesian, Turkish and Polish, detected from the system language, with a one-click English ↔ System toggle.
- **VID:PID favorites & automatic reconnect**: `FavoriteDevice.MatchByHardwareId` (enabled by default) automatically remaps changing remote BusIDs (e.g., Android `usbfs` re-enumeration or USB hub port shifts) by `VID:PID` in `ConnectionMonitorService` and manual favorite connects, with a per-favorite **Match by VID:PID** context-menu toggle across all 15 languages (`326/326` client tests, `202/202` server tests).
- **Better device names**: an extra USB ID database (`usb.ids.extra`) plus a fallback to the device's own descriptor strings when a `VID:PID` is unknown.
- **Right-to-left fixes**: bus IDs, device names and IPs keep their bracket order in Arabic; the scan log shows the number of servers found.
- **.NET 9 runtime compatibility & Android lint hardening**: aligned `Microsoft.Extensions.*` (`10.0.5`) and `System.Management` (`9.0.0`) with `net9.0`, fixed `ContextCompat.registerReceiver` (`RECEIVER_NOT_EXPORTED`) and 15-language resource lint (`88/88` Android unit tests, 0 lint errors), normalized `SHA256SUMS.txt` to LF, and bounded test/tooling subprocess calls with timeouts.
- **Docs**: redesigned Hallmark landing and laser / 3D printer guide pages.

## [1.4.8] - 2026-12-10

### Added & Fixed
- **Smarter CLI targets for Moonlight / Sunshine / Apollo (`CliTargetResolver`)**: `--connect` / `--attach` now accept an IP, **hostname / mDNS** (`usbip-host.local`), saved server name or **MAC address** (resolved via the local ARP table), and a BusID **or `VID:PID`** (`045e:02fe`), resolving the active remote BusID automatically. `--disconnect-all` detaches everything for clean stream *Undo* commands.
- **Right-click disconnect fix (`ConnectedDeviceMatcher`)**: The main device list now matches attached ports reliably when disconnecting from the context menu.
- **USB ID database refresh (`usb.ids` 2026.11.25)**: Updated vendor/product names (new SDRplay RSP1B / nRSP-ST / RSPdxR2, Casio fx-CG50, Dell Control Vault fingerprint reader and more).
- **Linux server maintenance (`snakeusbip-ctl update`)**: New one-command updater; the installer no longer performs Arch/Manjaro partial upgrades (`pacman -Syu`), the systemd unit recovers cleanly on restart, and Steam Controller / Valve dongles (`28de`) are reset from `hid-steam` before binding.
- **macOS `IOUSBHost` transport hardening**: `TCP_NODELAY` on USB/IP sockets for lower input latency, an Objective-C exception guard (`MacObjCGuard`) so IOKit exceptions no longer take down the daemon, and keepalive-aware idle handling that releases captured hardware when a client really disappears.
- **Visible HID / UVC diagnostics (`ServerTab`, `UsbDeviceDiagnostics`)**: Each device shows its USB Host permission state, `VID:PID`, interface class breakdown and readable rootless limitations, with a 1-tap **Copy Diagnostic** button for bug reports.
- **TCP keepAlive on USB/IP sockets**: Dead Wi-Fi peers are detected and their devices released instead of staying captured.
- **Laser engraver & 3D printer guide**: New LightBurn / GRBL / OctoPrint walkthrough (`docs/laser-3d-printing.html`, EN/ES) plus a Scoop packaging manifest.
- **Security & CI**: Resolved CodeQL / Scorecard findings, fixed the macOS Swift and Android JDK 21 CI jobs.

## [1.4.7] - 2026-12-08

### Fixed & Hardened (Windows Client, Windows Server, macOS & Android)
- **macOS `IOUSBHost` Short-Packet Underrun Fix (`IOUSBHostSession.swift`)**: Accept `kIOReturnUnderrun` (`0xE00002E8`) when `actualLength > 0` on IN transfers instead of aborting valid short packets, verified with new `ProtocolTests.swift` unit tests.
- **Android Native `usbfs` & Device-Gone Hardening (`usbfs_bridge.c`, `UrbSession.kt`, `UsbIpServerLogicTest.kt`)**: Added explicit `EOVERFLOW` (`-75`), `EACCES`, and `EPERM` handling in the native `usbfs` bridge and `isFatalDeviceGoneError` classification so transient errors no longer drop active USB sessions prematurely.
- **Windows 11 24H2/25H2 & VBoxUSB 7.2.x Driver Advisories (`DriverService.cs`, `DriverInstaller.cs`)**: Added proactive driver/kernel compatibility advisories for Windows 11 24H2/25H2 (`26100+` / `26300+`) and VirtualBox `VBoxUSB.inf 7.2.x` with full unit test coverage.
- **Portable Thread Pool & Server Hardening**: Consolidated portable thread pool limits, macOS/ACL hardening, OLED Keep-Awake dim mode, and 100% test parity across Client, Server, and Android.

## [1.4.6] - 2026-12-08

### Added & Hardened (Android Server)
- **Rootless Native `usbfs` Isochronous & `CLEAR_HALT` Engine (`usbfs_bridge.c`, `NativeUsbfsBridge`, `UrbSession`)**:
  - Added a clean-room C JNI bridge compiled across all 4 Android ABIs (`arm64-v8a`, `armeabi-v7a`, `x86`, `x86_64`) with 16 KB page alignment (`-Wl,-z,max-page-size=16384`).
  - Routes all async transfers (Bulk, Interrupt, and Isochronous) through a unified native `usbfs` reaper on `UsbDeviceConnection.fileDescriptor`, enabling real USB Audio / UVC Isochronous streaming and kernel `USBDEVFS_CLEAR_HALT` without root permissions, with automatic Java `UsbRequest` fallback in JVM test environments.
  - Implements `DisconnectOnDeviceGone` resilience (transient `EIO` returns `EPIPE` per-URB without dropping the session; only `ENODEV` terminates), manual ISO `actual_length` summation across packets, and contiguous ISO IN compaction.
- **Persistent Remembered USB Devices & Settings UI (`SharedDeviceHistory`, `UsbHostManager`, `SettingsTab`)**:
  - Persists device share preferences by `VID:PID:serial`, restores share state across reconnects/reboots, auto-requests permission on reconnect when opted in, and adds a **Remembered USB Devices** management card + native `usbfs` engine indicator in Settings.
- **Protocol, Hub & Lifecycle Hardening (`UrbSession`, `UsbIpServerWorker`, `UsbHostManager`, `AndroidManifest.xml`)**:
  - Atomic duplicate `seqNum` rejection (`pending.putIfAbsent`), strict `number_of_packets` framing bounds before reading ISO descriptors, `wValue` validation on `SET_CONFIGURATION`/`SET_INTERFACE`, zero-payload guarantee on error `RET_SUBMIT` replies, pure `USB_CLASS_HUB` filtering, and `singleTask` + `configChanges` Activity stability.

## [1.4.5] - 2026-12-08

### Added & Improved
- **1-Click Detailed Diagnostic Log Export Across Every Platform**:
  - **Windows Client (`KernelDiagnosticsService`, `MainWindow`)**: Added visible **`🩺 Export Log`** button in the Activity Log bar (with `SaveFileDialog`, Explorer `/select`, optional GitHub Issues prompt), fixed portable-mode log inclusion (`_env.LogsPath`) and locked `.log` reads (`FileShare.ReadWrite`), and added `--export-diagnostics [path] [--json]` CLI support.
  - **Windows Server (`ServerDiagnosticsService`, `MainWindow`)**: Added **`🩺 Export Log`** button + quick export prompt in `🔍 Diagnostics` packaging `summary.txt`, `ui_activity.log`, `usbipd_list.txt`, and recent `.log` files with `PIN`/`ControlToken`/`WebhookUrl` redacted.
  - **macOS Server (`DiagnosticsExporter`)**: Added **`Export`** button in *Live Server Activity* (revealing the `.zip` in Finder) and `diagnostics` / `export-logs` CLI subcommands.
  - **Android (`AndroidDiagnosticsExporter`, `SettingsTab`)**: Added **`Export`** (`FileProvider` `.zip` with `summary.txt`, `app_logs.txt`, own-PID `logcat.txt`, USB inventory) and 1-tap **`Copy`** clipboard summary.
  - **Linux/macOS CLI (`snakeusbip-ctl v1.4.5`)**: Added `export-logs` / `diagnostics [-o path] [--json]` and interactive dashboard `[e] Export Diagnostic ZIP`.

## [1.4.4] - 2026-12-04

### Added & Fixed
- **Active Stream Detection (`#30`), Dynamic Context Menu (`#31`) & macOS `IOUSBHost` Transport (`#14`)**:
  - Verified active Sunshine/Vibepollo/Apollo/Vibeshine streams via dual-stack UDP listeners (`47998–48000`), gated context menu items cleanly, added Valve/Pimax low-latency guards, and hardened macOS `IOUSBHost` per-endpoint FIFO queues and abortable IN pipes.

## [1.4.3] - 2026-12-03

### Added & Fixed
- **Instant `asInvoker` Server Launch & On-Demand Elevation (`app.manifest`, `App.xaml.cs`, `UsbipdService`, `FirewallService`, `DriverInstaller`, `SnakeUSBIP-Server.iss`)**:
  - Switched Windows Server manifest from `requireAdministrator` to `asInvoker` and installer post-install launch to `runascurrentuser`, eliminating hidden UAC startup delays.
  - Elevates `usbipd` bind/unbind, in-place `msiexec`/`winget` driver setup, and single-UAC batched `netsh -f` firewall rules on demand, plus clickable `USER`/`ADMIN` header badge (`App.TryRestartAsAdmin()`).
- **Automatic Logitech Unifying DJ-to-HID Fix (`LogitechUnifyingQuirk`, `UsbipService`, `MainWindow`)**:
  - Automatically switches virtualized Logitech Unifying receivers (`046d:c52b`, `046d:c532`) from Linux `hid-logitech-dj` mode back to standard Windows HID mode right after attach and on kernel-persistent reconnects, filtered via PnP parents (`CM_Get_Parent`) to USB/IP VHCI devices only.
- **Strict Portable `usbipd-win` Detection, Game Controller OEM Names & Sim-Rig Icons (`DriverInstaller`, `UsbipdService`, `GameControllerNameService`, `DeviceIconHelper`)**:
  - Requires `HKLM\SOFTWARE\usbipd-win\Devices` + `APPLICATIONFOLDER\usbipd.exe` before polling, resolves real wheel/pedal/throttle/HOTAS names from the Windows Joystick OEM registry, and adds SimRacing/Flight-Sim vendor icons (`CAMMUS`, `Moza`, `Thrustmaster`, `Fanatec`, `VKB`, `VIRPIL`, `WinWing`).
- **Verification**: `294/294` .NET xUnit tests (`188` Client + `106` Server) + Android `testDebugUnitTest` passing.
- **Community Credits**:
  - Thanks to the **[r/UsbAnywhere community post ("Fix for Logitech K400 connecting but not working")](https://www.reddit.com/r/UsbAnywhere/comments/1y9ctvj/fix_for_logitech_k400_connecting_but_not_working/)** for diagnosing the `hid-logitech-dj` state persistence and sharing the HID output report fix.
  - Thanks to **[@drowhunter](https://github.com/drowhunter)** for the Windows Server Game Controller OEM name, SimRacing/Flight-Sim icon, and portable `usbipd-win` detection improvements.

## [1.4.2] - 2026-12-02

### Fixed
- **English Translations & Bilingual Installers (`#27`)**: Removed duplicate `btn_pair` dictionary entry overriding English text, localized `PairServerDialog` and runtime pairing/API-token/attach-mode log messages, and localized Client and Server Inno Setup tasks/shortcuts via `[CustomMessages]`.
- **CIDR-Aware Subnet Discovery (`#28`)**: Replaced hardcoded `/24` assumption with actual interface `IPv4Mask` detection (`NetworkScanner.BuildCidrFromInterface`), real subnet broadcast UDP `3241` probing, bounded TCP scan concurrency (`96`), and a `4094`-host window centered on the local IP for large subnets.

### Added
- **Dynamic Version Display**: Unified version display across Client, Server, macOS, and Android (`3e89865`).

## [1.4.1] - 2026-11-28

> **Migration Notice:** `SnakeUSBIP` is being migrated into [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere). `SnakeUSBIP` acts as the staging branch for new improvements prior to full stabilization, while `USBAnywhere` is the final production product.

### Fixed
- **Windows Client `MainWindow` Layout & ES/EN Localization (`MainWindow.xaml`, `MainWindow.xaml.cs`, `LocalizationService.cs`)**:
  - Expanded window dimensions to `780x820` (`MinWidth=760`, `MinHeight=780`), converted the title bar to a 3-column responsive grid, widened the server IP box/toolbar buttons, and separated bottom status-bar checkboxes (`chkSessionIsolation` on its own row) from `btnReceiveMode` / driver buttons to eliminate overlapping controls.
  - Added full ES/EN localization for `btnPair`, `chkLocalApi`, `btnCopyApiToken`, `chkSessionIsolation`, and the `menuAttachMode` context submenu.
- **GitHub Pages & Documentation Parity (`docs/index.html`, `docs/*.md`, `SECURITY*.md`)**:
  - Updated GitHub Pages, refreshed `capture_01_mainwindow_dark.png`, and updated all user/security manuals for `v1.4.0`/`v1.4.1`.

## [1.4.0] - 2026-11-27

> **Migration Notice:** `SnakeUSBIP` is being migrated into [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere). `SnakeUSBIP` acts as the staging branch for new improvements prior to full stabilization, while `USBAnywhere` is the final production product.

### Added
- **Zero-Config 6-Digit / `UA2:` Pairing & Pinned TLS 1.3 Tunnel (`PairingService`, `TlsTunnelService`, `PairServerDialog`, `TlsTunnelBridge`)**:
  - End-to-end 6-digit pairing codes, `UA2:` QR/tokens, SHA-256 certificate pinning, automatic client TLS loopback bridging in `UsbipService`, and `BindAddress` scoping across Windows Client/Server, Linux (`snakeusbip-ctl`), and Android.
- **Multi-Provider Streaming Handoff, Multi-Session Isolation & Automation (`StreamingSessionMonitor`, `SessionIsolationService`, `LocalControlApiService`, `snakeusbip-mcp.py`)**:
  - Added support for **Sunshine, Apollo, Vibeshine, Vibepollo, Parsec, and Steam Remote Play**, `only-during-stream` device modes, WTS session isolation, loopback REST API (`127.0.0.1:13241`), 6-tool stdio MCP server, and `docs/HOME_ASSISTANT.md`.
- **Smart Favorites `[Rev:XXXX]` Disambiguation, Driver `0.9.8.2` Dual-ABI & macOS `IOUSBHost` (`SnakeUSBIP.Server.Mac`)**:
  - Added hardware revision disambiguation + Server `Rev` column, `IOUSBHost` & `AVAudioEngine` virtual microphone support on macOS, Linux automatic USB autosuspend disablement + systemd `usbipd` drop-ins, and 8-frame square high-DPI `.ico` bundles (`16..256 px`).

### Fixed
- **Pre-Release E2E & Stress Hardening (`App.xaml.cs`, `LocalControlApiService`, `UsbipService`, `TlsTunnelService`, `DiscoveryResponderService`, `snakeusbip-ctl`, `snakeusbip-mcp.py`, Android)**:
  - Enabled non-elevated headless `--status --json` / `--doctor --json` execution with pure JSON output, `SemaphoreSlim` concurrency bounds, 5s/10s socket & TLS timeouts, HTTP `400` on malformed JSON, `TOKEN` control header propagation, and bounded `ST_NODEV` attach retries.
  - Restricted remote `PAIR_CREATE` on Linux TCP `3241` to loopback unless `control_token` is set, persisted pairing state (`0o600`), raised `listen(64)`, added non-blocking `logs` defaults, and isolated MCP `stdout`.
  - Added strict Android `busId` validation (`^\d+-[\d.]+$`), pairing payload aliases, and off-main-thread UI/QR initialization.

## [1.3.0] - 2026-11-26

> **Migration Notice:** `SnakeUSBIP` is being migrated into [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere). `SnakeUSBIP` acts as the staging branch for new improvements prior to full stabilization, while `USBAnywhere` is the final production product.

### Added
- **Windows Kernel Boot Persistence & Custom USB Serials (`VhciNativeClient.cs`, `KernelConfigService.cs`)**:
  - Added native VHCI IOCTL support for kernel-level persistent device attachments across reboots (`SetKernelPersistentDevicesAsync`, `GetKernelPersistentDevicesAsync`), custom per-device USB serial strings, and configurable Virtual Hub USB 2.0 / USB 3.0 port counts.
- **One-Click Diagnostics Bundle Export (`KernelDiagnosticsService.cs`)**:
  - Exports a ZIP diagnostics archive containing driver state, imported VHCI ports, hub configuration, and recent logs.
- **Control Plane Hardening & UAS Storage Detection (`snakeusbip-ctl`, `ControlServer.swift`, `USBIPServer.swift`)**:
  - Added optional IP allowlist (`allowed_ips`) and constant-time HMAC `control_token` authentication (`policy allow-ip|deny-ip|set-token|clear-token`), plus UAS (`usb-storage` / `uas`) detection warnings for external SSDs.
- **Android Sunshine Webhook Token Auth & Dynamic Inventory Parser (`SunshineHandoffServer.kt`)**:
  - Added optional webhook bearer/`X-USBAnywhere-Token` authentication, HTTP header size bounds, and structured JSON inventory parsing.
- **Linux `snakeusbip-ctl` Interactive `sudo`, Dashboard Modes & Client Sleep Guard (PR #10 by @50P15)**:
  - Preserves `sudo` re-exec properly, adds `client-guard` sleep inhibitor, and adds native Linux unit tests.

### Fixed
- **Wi-Fi Dynamic Bind Resilience, `0xE102xxxx` Error Mapping & Localization (`UsbipService.cs`, `VhciNativeClient.cs`, `MainWindow.xaml.cs`)**:
  - Added retry recovery for transient `ST_NA` / `ST_DEV_BUSY` / `ST_NODEV` attach responses, human-readable `0xE102xxxx` error mapping, CLI custom serial forwarding, and ES/EN menu localization.

## [1.2.0] - 2026-11-15

### Added
- **Direct Native Windows VHCI IOCTL Client & Push Events (`VhciNativeClient.cs`)**:
  - Eliminated repeated `usbip.exe` subprocess spawning, stdout regex parsing, and per-call directory SHA-256 hashing on Windows by communicating directly with `usbip2_ude` (`GUID_DEVINTERFACE_USBIP_VHCI`) via P/Invoke `DeviceIoControl` (`GET_IMPORTED_DEVICES`, `PLUGIN_HARDWARE`, `PLUGIN_HARDWARE_ONCE`, `PLUGOUT_HARDWARE`, `STOP_ATTACH_ATTEMPTS`) with automatic multi-revision VHCI ABI compatibility and clean `usbip.exe` fallback when the kernel interface is absent.
  - Added asynchronous overlapped `ReadFile` / `CancelIoEx` push event monitoring (`RunDeviceStateListenerAsync`) to update connected device trees immediately on plug/unplug transitions.
- **Global Emergency Hotkey, Headless CLI & Tray Disconnect All (Issue #10)**:
  - Added configurable global hotkey (default `Ctrl+Alt+D`), Tray `Disconnect All`, and headless single-instance CLI commands (`--disconnect-all`, `--disconnect <port>`, `--quit`).
  - Fixed offline favorites monitor (`initiallyConnected = false`) and added background reconnect telemetry.

### Fixed
- **Windows 11 24H2/25H2 Multi-Size Tray Icon Sizing**:
  - Updated both Client and Windows Server `NotifyIcon` loaders to resolve icons at `SystemInformation.SmallIconSize` instead of a fixed `32x32` resource size, preventing blank tray slots on Windows 11.
- **Linux `usbip-host` Control IN `URB_SHORT_NOT_OK` Rejection**:
  - Added `server/patches/rpi-dwc-usbip-host/04-clear-short-not-ok.patch` restricting `URB_SHORT_NOT_OK` in `masking_bogus_flags()` to Bulk and Interrupt IN endpoints so Control IN variable-length transfers (HID feature reports, FIDO/security keys) do not fail with `-EREMOTEIO`.
- **Android String Descriptor Fallback & `bInterval == 0` Sanitizer**:
  - Added `0x03` (`USB_DT_STRING`) synthesis in `UrbSession.extractDescriptorFallback` and `sanitizeConfigDescriptor()` clamping `bInterval == 0` -> `1` on Interrupt/Isochronous endpoints for Windows `USBHUB3.sys` compatibility.

## [1.1.1] - 2026-11-11

### Fixed
- **Client Instant TCP `UNBIND` & Replug Backoff (Issue #9)**:
  - `UsbipService.DetachDeviceAsync` now dispatches an asynchronous fire-and-forget `UNBIND <busid>` to TCP `3241` alongside `usbipw detach` so Linux servers release shared devices immediately instead of waiting for the kernel status transition.
  - `ConnectionMonitorService` tracks progressive reconnect delays (`3s`, `6s`, `12s`, capped at `30s`) while `BindRemoteDeviceAsync` is retried cleanly during slow USB re-enumeration.
- **Linux Server `snakeusbip-ctl` Bind/Unbind Race & `SDEV_ST_ERROR` Recovery (Issue #9)**:
  - Added per-`busid` `threading.Lock`, `udevadm settle`, and real `/sys/bus/usb/drivers/usbip-host/<busid>/usbip_status` verification in `share_device()`.
  - Waits for `SDEV_ST_USED` (`2`) / `SDEV_ST_ERROR` (`3`) settlement and automatically unbinds/retries stalled `SDEV_ST_ERROR` devices, fixing re-attach failures after USBIP detach.
- **Raspberry Pi `dwc_otg` Kernel Patch (`usbip-host` Isochronous/DMA Fix, Issue #9)**:
  - Added `server/patches/rpi-dwc-usbip-host/` (`usbip-host-dwc-otg-dma-contig.patch`, `build-patched-usbip-host.sh`, `SHA256SUMS.txt`, and guide) eliminating `-EILSEQ` (`-71`) / kernel panics on Raspberry Pi `dwc_otg` hosts and fixed `usbip-host-y` Kbuild objects (`stub_dev.o stub_main.o stub_rx.o stub_tx.o`, omitting `usbip_common.o`).
  - Updated Release packaging so `SnakeUSBIP-Server-Linux-v*.tar.gz` bundles `patches/` out of the box.

## [1.1.0] - 2026-11-10

### Added
- **Universal Linux Client Mode (`snakeusbip-ctl` v1.1.0)**:
  - Full client support on Linux (Ubuntu, Debian, Mint, Arch, Fedora, SteamOS, Bazzite) via the kernel `vhci_hcd` virtual host controller.
  - Seamless compatibility with **On-Demand Dynamic Binding (`TCP 3241`)**: `snakeusbip-ctl` automatically queries `LIST` on TCP 3241, dispatches `BIND <busid>` prior to `usbip attach`, and sends `UNBIND <busid>` on `disconnect` to return the peripheral to the remote host.
  - New CLI commands (`scan [subnet]`, `remote <ip>`, `connect <ip> <busid>`, `disconnect [port|all]`, `ports`) and interactive Control Dashboard options (`[9]` Connect Remote Device, `[0]` Disconnect Client Port).
- **Android TV / Nvidia Shield D-Pad & Gamepad Navigation (`TvFocus.kt`)**:
  - Full remote control and gamepad navigation across all tabs, top bar actions, switches, buttons, and device cards with high-contrast focus borders (`#D2F800`) and subtle scaling (`1.02x`).

### Fixed
- **Android USB Keyboard & Pure HID Enumeration (`UrbSession.kt`, `UsbHostManager.kt`)**:
  - Fixed `USB\VID_0000&PID_0002` enumeration failure on Windows UDE clients when attaching USB keyboards and composite HID devices exported from Android (Issue #8):
    - Accurate USB speed deduction (`USB_SPEED_LOW` / `USB_SPEED_FULL` / `USB_SPEED_HIGH`) instead of hardcoding `USB_SPEED_HIGH`.
    - Cleared `URB_SHORT_NOT_OK` (`0x0001`) on USBDEVFS Bulk/Interrupt IN URBs to prevent short-packet stalls on `usbip2_ude.sys`.
    - Skipped `0x0600` (`DEVICE_QUALIFIER`) control probes on pure HID devices in `UsbHostManager.refineDevice`.
    - Added `extractDescriptorFallback` serving cached `0x01` (Device), `0x02` (Configuration), and `0x21` (HID) descriptors from `UsbDeviceConnection.getRawDescriptors()`, plus synthesized `0x22` HID Report Descriptors (Boot Keyboard, Boot Mouse, Gamepad) and benign `USBIP_STATUS_OK` completion for stalled `SET_IDLE` / `SET_PROTOCOL` requests.
- **DualSense Audio Interface De-Authorization & Raspberry Pi `dwc_otg` Diagnostics (Issue #6)**:
  - Updated `99-snakeusbip-dualsense-fix.rules` to match `ENV{DEVTYPE}=="usb_interface"` using parent `ATTRS{idVendor}=="054c"` and `ATTR{bInterfaceClass}=="01", ATTR{authorized}="0"` for both `0ce6` (DualSense) and `0df2` (DualSense Edge), plus automatic `dwc_otg` warning in `snakeusbip-ctl doctor`.
- **Unix LF Line-Ending Enforcement**:
  - Added `.gitattributes` enforcing `eol=lf` across all shell scripts (`*.sh`), `udev` rules (`*.rules`), `snakeusbip-ctl`, and `gradlew`.

---

## [1.0.1] - 2026-11-01

### Added
- **Multiplatform CI/CD Automation ($0 FOSS)**:
  - CodeQL SAST security pipeline inspecting C# (.NET 9) and Android (Java/Kotlin).
  - Automated Secret Scanning (Gitleaks) on pull requests and commits.
  - Dependabot automated weekly security updates for NuGet, Gradle, and GitHub Actions.
  - ShellCheck validation for Linux & macOS shell scripts.
  - Code hygiene and formatting gates via dotnet format.
- **Packaging Parity**:
  - Inno Setup dynamic version override via #ifndef MyAppVersion guards.
  - Verified portable win-x64, macOS Apple Silicon/Intel tarball, Linux systemd tarball, and Android APK assets.

### Fixed
- **Inno Setup Version Stamp**:
  - Fixed Windows installer compilation to respect dynamic /DMyAppVersion parameter in GitHub Actions.
- **Node.js 24 Runner Compatibility**:
  - Upgraded Java setup actions to actions/setup-java@v5 eliminating deprecation warnings.

---

## [1.0.0] - 2026-11-01

### Security & Hardening (Zero-Trust Audit Remediation)
- **Zero-Trust Remediation Across 55 Vectors**:
  - Socket isolation enforcing ExclusiveAddressUse = true and 127.0.0.1 binding on Android ADB / Serial bridges.
  - Memory bounds and DoS buffer protection restricting incoming network packets to 1 MB limits.
  - Command execution sanitization replacing arbitrary cmd.exe /c invocations with explicit arguments.
  - Native binary integrity verification ensuring fail-closed execution on tampered drivers or helper executables.
  - Whitelist fail-closed access control on dynamic server endpoints.
- **Unified Ecosystem Architecture**:
  - Consolidated Client (WPF .NET 9), Server (.NET 9), Mac Server (Swift), Linux scripts, and Android Server App into a single mono-repository SnakeUSBIP.
  - Standardized versioning across all platforms to 1.0.0 / 1.0.1.

---

## [3.2.0] - 2026-11-01

### Added
- **Obsidian Precision Design System (v3.2.0)**:
  - Complete visual overhaul across `MainWindow`, `SshDialog`, and `VpnDialog` featuring high-contrast dark obsidian surfaces (`#0B0C0E` / `#121418`), electric lime primary actions (`#D2F800` with `#0B0C0E` text), and dynamic theme switching (`DynamicResource` tokens for Dark and Light modes).
- **On-Demand Dynamic Control API & Zero-Config Discovery (TCP/UDP 3241)**:
  - Full client support for querying remote servers running in On-Demand mode (0 pre-exported devices on TCP 3240) via TCP 3241 `LIST`.
  - Synchronous response validation for TCP 3241 `BIND <busid>` (`OK` vs `DENIED` host policy feedback) with automatic post-bind stabilization retry on `usbip attach`.
  - Parallel UDP 3241 broadcast discovery (`SNAKEUSBIP_DISCOVERY_PROBE`) alongside TCP 3240 and TCP 3241 scanning in `NetworkScanner`.
- **Host Export Policy & Composite Interface Protection (`snakeusbip-ctl` v3.2.0)**:
  - Added `/etc/snakeusbip/policy.json` and `snakeusbip-ctl policy` CLI (`mode`, `allow`, `deny`, `protect-hid`, `protect-storage`, `reset`) across Linux and macOS servers.
  - Added child interface class inspection (`bInterfaceClass` for composite USB devices `0x00`/`0xef`/`0xff`), Valve Steam Controller (`28de:*`) recognition, and USB Hub (`0x09` / `1d6b:*`) exclusion.

### Fixed
- **Fixed On-Demand Dynamic Inventory Early Return**:
  - Removed premature return in `UsbipService.ListRemoteDevicesAsync` when `usbip.exe -l` returned empty stdout, allowing `TryQueryDynamicInventoryAsync` (TCP 3241) to enumerate physical devices on On-Demand servers.
- **Fixed Theme Startup Override & Button Contrast**:
  - Updated `MainWindow.ApplyTheme` to use Obsidian Precision v3.2.0 palettes instead of legacy colors, fixing unreadable text contrast on `Scan` and primary action buttons in both Dark and Light themes.
- **FixedCRLF Line Endings & Legacy Autobind Service on Linux**:
  - Enforced `eol=lf` via `.gitattributes` and added defense-in-depth CRLF stripping in `SshProvisioningService` before executing `/tmp/snakeusbip-install.sh`.
  - Updated Linux installer to stop and purge legacy `snakeusbip-autobind.service` units so `snakeusbip-autounbind.service` never re-binds released devices.
- **Fixed Auto-Reconnect Race on Manual Disconnect**:
  - Unregistered devices from `ConnectionMonitorService` prior to invoking `DisconnectAsync` to prevent background reconnect timers from firing during manual detachment.

---

## [3.1.0] - 2026-10-31

### Added
- **Start Minimized to System Tray (Issue #2)**:
  - Added unattended background startup support via `--minimized` (`-m`) CLI switch.
  - New `StartMinimized` option in configuration, interactive checkbox in the Status UI panel, and quick toggle directly in the System Tray context menu.
  - Seamless background auto-connection of favorite devices on system boot without stealing window focus.
- **Dynamic Multi-Tenant Engine & On-Demand Binding (TCP 3241)**:
  - Integrated dynamic device inventory discovery and on-demand `BIND` dispatch before `usbip attach` in `UsbipService.cs`.
  - Enables full visibility of physical USB devices on Linux hosts even when unbound from the kernel driver.
- **VR & High-Bandwidth Device Optimization Guides**:
  - Comprehensive hardware and streaming configuration documentation (`VR_FACIAL_TRACKER_GUIDE_ES.md` and `VR_FACIAL_TRACKER_GUIDE_EN.md`) covering HTC Vive Facial Tracker, Meta Quest, VRChat / VRCFaceTracking, zero-copy buffer sizing, and dedicated Wi-Fi 6E/LAN topologies.
- **Linux Server Improvements (`snakeusbip-ctl`)**:
  - Built-in sysfs status watcher automatically unbinding peripherals back to the local host when the remote client disconnects (fixes Steam Controller Lizard Mode and input hijacking).
  - New `dynamic-daemon` running on TCP 3241 for on-demand listing and binding.
  - Dedicated `snakeusbip-autounbind.service` systemd service unit.

---

## [3.0.1] - 2026-10-26

### Security & Hardening (Zero-Trust Audit)
- **Binary & DLL Integrity Gate (Findings C-01, F-04, A-02)**:
  - Synchronized and cryptographically verified SHA-256 hashes in `UsbipService` and `UsbipBinaryIntegrityTests` for `usbipw.exe`, `devnode.exe`, companion DLLs (`libusbip.dll`, `resources.dll`), and drivers across x64 and ARM64.
  - Implemented fail-closed execution gate blocking tampered or unverified native binaries and companion DLLs before launching sub-processes.
  - Mitigated binary planting vectors (F-01, F-05) by binding `pnputil.exe`, `cmd.exe`, and `wt.exe` strictly to absolute System32 and WindowsApps paths.
- **Linux & Container Security Hardening (Findings C-01, A-03, M-01, M-03)**:
  - Hardened `scripts/install-server.sh` with strict bash modes (`set -euo pipefail`), `curl -fsSL`, and a safe auto-export policy excluding local HID (Class 03: keyboards/mice) and Mass Storage (Class 08: USB disks) by default via `/etc/default/snakeusbip`.
  - Added root `.dockerignore` excluding 1.9 GB build caches, Git history, and `.env*` secrets from Docker daemon context.
  - Fixed Dockerfile context to copy `scripts/install-server.sh` and added `docker/entrypoint.sh` enforcing the safe class policy in containers.
- **Server Windows Hardening (Findings SW-01, SW-02)**:
  - Restricted Windows Firewall rules for TCP port 3240 to `profile=private,domain` and `remoteip=localsubnet` or explicit subnet whitelists.
  - Removed unused PIN configuration placeholder and bumped `Microsoft.NET.Test.Sdk` 17.12.0 for .NET 9 alignment.

### Fixed & Improved
- **Process & Lifecycle Robustness (Findings F-13, F-14, H-11, C-03)**:
  - Added recursive process tree termination (`Kill(entireProcessTree: true)`) on timeouts to eliminate orphaned USB/IP child handles.
  - Implemented non-blocking asynchronous driver status queries in `DriverService` eliminating UI startup freezes.
  - Exact `(ServerIP, BusId)` matching during device disconnect to prevent ambiguous port detachments across identical IP subnets.
  - Asynchronous graceful shutdown hooked into `OnClosing` and update flows, ensuring all active remote ports are cleanly detached.
- **UX & Observability Enhancements (Findings F-11, H-06, H-07, H-14)**:
  - Added Enter key shortcut on Server IP input field to trigger immediate server device enumeration.
  - Integrated `FileLoggerProvider` connecting standard `ILogger` to rolling daily disk logs in `%LOCALAPPDATA%\SnakeUSBIP\logs`.
  - Global unhandled exception handlers catching UI dispatcher, AppDomain, and unobserved task exceptions.
  - Explicit error reporting when checking for updates instead of ambiguous "You have the latest version".
- **Documentation & Packaging Parity (Findings F-18, B-06, M-09, M-10, M-11, C-02)**:
  - Added `README_ARM64.md` documenting Test Signing (`bcdedit /set testsigning on`) requirements on Windows ARM64.
  - Fixed 404 links and unified service names across English and Spanish documentation.
  - Updated Scoop and WinGet manifests with v3.0.1 release URLs and SHA-256 hashes.
  - Unified solution-wide versioning via `Directory.Build.props` (v3.0.1).

## [3.0.0] - 2026-10-24

### Added
- **Major Brand Evolution: SnakeUSBIP v3.0.0** 🌐
  - Rebranded from `SnakeUSBIP` to **`SnakeUSBIP`** — the free, open-source alternative to VirtualHere, VirtualUSB, and USB Network Gate.
  - Updated executable (`SnakeUSBIP.exe`), installer (`SnakeUSBIP_Setup_v3.0.0.exe`), portable packages (`x64` & `arm64`), UI header, system tray, and logs (`snakeusbip_YYYYMMDD.log`).
  - Automatic configuration migration from `%AppData%\SnakeUSBIP\config.json` to `%AppData%\SnakeUSBIP\config.json` on first startup.
- **1-Click Linux & Raspberry Pi Plug & Play Server Auto-Setup** ⚡
  - Added `⚡ 1-Click Auto-Setup` inside the SSH dialog and `scripts/install-server.sh` (`curl -sSL ... | sudo bash`) to automatically install `usbipd`, enable `usbip_core`/`usbip_host` kernel modules across reboots, configure `snakeusbip.service` (`systemd`), and install a `udev` hotplug rule (`99-snakeusbip-autobind.rules`) that auto-exports any plugged-in USB device.
- **Interactive Receive Mode Selector in Status Bar** 🏎️
  - Added live status bar toggle button (`⚡ Mode: Zero-Copy` / `🏎️ Mode: Low-Latency`) to switch kernel WSK receive modes on the fly and persist the preference in `config.json`.
- **Live Server Latency Meter (`[ms]`) & Custom Device Renaming (`✏️`)** 📊
  - Displays real-time TCP latency in milliseconds next to every discovered server in the `USB Hubs` tree.
  - Added `✏️ Rename` in the device context menu to assign custom friendly names per `VID:PID`.
- **Moonlight / Sunshine CLI Automation & Docker Server Support** 🎮
  - Added CLI flags `--minimized --connect <IP> <BUSID>` for seamless game-streaming automation.
  - Added `docker/docker-compose.yml` for deploying a Plug & Play USB/IP server on HomeLab/NAS systems (Proxmox, Unraid, TrueNAS, Synology).
- **Live VPN Peer Discovery (`Tailscale`, `ZeroTier`, `WireGuard`)** 🛡️
  - `VpnDialog` now performs live peer discovery and asynchronous TCP port `3240` probing (`1000 ms` timeout), importing selected peers directly into the main server tree.
- **Full HD 1080p Bilingual Video Tutorials (YouTube Edition)** 🎬
  - Included native 1080p MP4 video tutorials (`docs/youtube_tutorial_es.mp4` & `docs/youtube_tutorial_en.mp4`) with real WPF UI captures, neural voiceover, and `.srt` subtitles.
- **Expanded Zero-Trust Unit Test Suite (67 Tests)** 🧪
  - Expanded xUnit test suite to **67 passing tests** covering `UsbIdsService` hex normalization, custom device names, `LocalizationService` ES/EN parity, `InputValidator`, and atomic `ConfigService` persistence.

### Fixed & Hardened
- **Hardened Inno Setup Installer & Uninstaller (`SnakeUSBIP.iss`)** 📦
  - Added `AppMutex=SnakeUSBIP_SingleInstance_Mutex`, `CloseApplications=yes`, `UninstallDisplayIcon`, `--minimized` Windows startup argument, pre-install UDE node cleanup to prevent duplicate host controllers, synchronous `waituntilterminated` UDE cleanup on uninstall, and `[UninstallDelete]` cleanup of runtime directories (`logs`, `temp`, `data`).
- **Safe PnP Driver Lifecycle (`DriverService` & `CleanDrivers.ps1`)** 🛡️
  - Automatic detachment of active USB/IP devices prior to driver uninstallation.
  - Safe two-stage PnP driver removal (`/uninstall` followed by DriverStore `/force` fallback) that preserves physical USB 3.0 Root Hubs (`USB\ROOT_HUB30`) and third-party virtual USB adapters (e.g., `Parsec Virtual USB Adapter`).
  - Parallel `stdout`/`stderr` reading with 60-second process timeout in `DriverService.RunProcessAsync`.
- **USB Vendor/Product Hex Normalization (`UsbIdsService`)** 🔍
  - Fixed bug where `TrimStart('0', 'x')` stripped leading zeros from 4-digit hex VID/PIDs (`046d` Logitech, `0bda` Realtek, `045e` Microsoft, `05ac` Apple), and added automatic loading of the bundled 25,000+ entry `usb.ids` database.
- **Cryptographic Auto-Updater (`UpdateService`)** 🔄
  - Fixed `MainWindow` passing `updateInfo.HashUrl` (`SHA256SUMS.txt`) into `StartUpdateAsync` so mandatory SHA-256 verification succeeds.
- **Multi-Device Disconnect & Auto-Reconnect (`MainWindow` & `ConnectionMonitorService`)** 🔌
  - Fixed `DisconnectDeviceCoreAsync` matching `(ServerIP, BusId)` before `ServerIP` when multiple devices are attached from the same server.
  - Fixed `ConnectionMonitorService` executing all 3 reconnect attempts and firing `ConnectionRestored`.
  - Fixed `App.xaml.cs` tracking `_ownsMutex` before releasing the single-instance mutex on exit, and converted theme brushes to `DynamicResource` for live Dark/Light switching.

## [2.0.4] - 2026-10-19

### Added
- **Receive Mode Selection** ⚡
  - Added support for `--receive-mode=zero-copy` (high-throughput storage/webcams) and `--receive-mode=low-latency` (fast WSK event callbacks for HID devices like mice/keyboards).
  - Configurable via `DefaultReceiveMode` and per-favorite device settings.
- **Graceful Detach on Exit** 🔌
  - Application automatically releases all connected remote USB ports upon closing or system shutdown (`AutoDetachOnExit`), preventing the Linux server bus from remaining in a locked/busy state.
- **UDE Virtual Node Creator Integration** 🛠️
  - Integrated `devnode.exe` with SHA-256 integrity validation (`5B9C...6806`) for instantiating the `ROOT\USBIP_WIN2\UDE` virtual host controller in Windows PnP.
- **Active Device Detection** 🔍
  - Real-time PnP device queries via `pnputil /enum-devices /class USB` verifying active controller state rather than just staged DriverStore packages.
- **Unit Test Suite** 🧪
  - Added unit test coverage for `ConfigService` (atomic saving, corruption recovery, settings persistence). 49/49 tests passing.

### Fixed
- **Visual Driver Status False Positive** 🐛
  - Fixed bug in `MainWindow.xaml.cs` where missing drivers returning `"FALTANTE"` evaluated to true and displayed "Installed ✓". Now strictly checks for `"INSTALADO"`.
- **Connection Monitor Timer Re-entrancy** ⏱️
  - Fixed race conditions in `ConnectionMonitorService` by disabling `AutoReset` and ensuring sequential ticks with thread synchronization.
- **Atomic Configuration Persistence** 💾
  - Replaced direct file write with atomic `.tmp` + `File.Move(..., overwrite: true)` and file-level lock, eliminating 0-byte config corruptions on sudden exit.
- **Legacy Driver Conflicts** 🛡️
  - Completely removed obsolete 2022 `usbip_vhci` driver files to prevent dual-controller conflicts and ensure 100% compatibility with Windows 11 Core Isolation / Memory Integrity.
- **Uninstaller Device Node Cleanup** 🧹
  - Inno Setup uninstaller now removes the `ROOT\USBIP_WIN2\UDE` device node cleanly on uninstallation.

## [2.0.3] - 2025-12-27

### Added
- **Single Instance** 🔒 - Mutex prevents multiple app instances from running
- **Full Translation** 🌐 - Activity Log messages now translate when switching language

### Fixed
- **Tray Icon Cleanup** 🧹 - Fixed ghost tray icon when closing application
- **OnClosing Handler** - Proper disposal of NotifyIcon and ConnectionMonitor

### Added - SnakeUSBIP Server (Windows) 🖥️
- **New Component:** SnakeUSBIP Server - GUI wrapper for usbipd-win
  - Auto-installation of usbipd-win driver (bundled MSI)
  - One-click Share/Stop buttons for USB devices
  - Admin manifest (single UAC prompt at startup)
  - WMI-enriched device names (shows "CruzerBlade" instead of generic)
  - Uninstall option to clean up drivers

### Improved
- **Client Device Names** 📛
  - Now uses `usb.ids` database for descriptive remote device names
  - Shows "SanDisk Corp. : CruzerBlade" instead of generic text

## [2.0.2] - 2025-12-26

### Fixed
- **Auto-Update** 🐛
  - Fixed a critical bug where the application failed to parse release tags from GitHub API due to case sensitivity.
  - Added proper JSON property mapping for reliability.

## [2.0.1] - 2025-12-26

### Improved
- **Notifications** 🔔
  - Implemented hybrid notification system:
    - **Visible Window:** Custom WPF Toast popup (non-intrusive, auto-hides).
    - **Minimized:** Standard Windows BalloonTip (ensures visibility).
  - Notifications no longer accumulate in Windows Action Center.
- **Device Persistence** 💾
  - Application now detects devices that were already connected before startup.
  - Connected devices are prominently displayed with full descriptions.
- **Connection Monitor** ⚡
  - Reduced monitoring interval from 10s to 2s for faster disconnect detection.
  - Improved device matching logic (OR -> AND condition) to avoid false positives.
- **UI UX** ✨
  - Connected devices node now shows full device name and ID (e.g., `1-1: Camera (046d:0825)`).

## [2.0.0] - 2025-12-25

### Added
- **Revamped Architecture (Migration)** 🏗️
  - Complete codebase migration from PowerShell to **.NET 9 (C# / WPF)**.
  - Delivers higher performance, stability, and an ultra-fast native GUI.
- **Rename USB Devices** ✏️
  - New "Rename" context menu in the device list.
  - Allows assigning friendly names (e.g., "Laser Camera") that are persistently saved.
  - Your custom names take precedence over automatic hardware detection.
- **Updated Hardware Database** 📚
  - Updated `usb.ids` to the December 2025 version.
  - Native recognition of +17,000 new devices.
- **Complete x64 Distribution** 📦
  - Available as both **Portable** (ZIP) and **Installer** (EXE).

### Fixed
- **Identification:** Fixed hardware ID conflict for `0bda:5100` (Acmer Camera vs Realtek Adapter).
- **Logging:** Cleanup of redundant activity log messages.
- **Installer:** Fixed installer compilation errors.
