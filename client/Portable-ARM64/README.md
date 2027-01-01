# 🌐 SnakeUSBIP — The Free, Open-Source VirtualHere Alternative for Windows

🌐 **Language / Idioma:** **English** | [Español](README_ES.md)

**v2.0.2** | [🌍 Official Website](https://oscarlosu-lab.github.io/SnakeUSBIP/) | [📦 Releases & Downloads](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest) | [🌐 USBAnywhere (Final Product)](https://github.com/oscarlosu-lab/USBAnywhere) | [💬 Reddit Community](https://www.reddit.com/r/UsbAnywhere/) | [📖 User Manual](docs/USAGE_EN.md) | [🌐 VPN Connection](docs/VPN_INTERNET_EN.md)

> [!IMPORTANT]
> **SnakeUSBIP is now [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere).** `v2.0.2` is the last version of SnakeUSBIP: its update notice takes you to USBAnywhere, where development continues. On Windows, the USBAnywhere installer keeps your settings. New users should install [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere) directly.

> [!CAUTION]
> **Security Warning — Official Downloads Only:** Official releases are distributed **exclusively** via [oscarlosu-lab/USBAnywhere/releases](https://github.com/oscarlosu-lab/USBAnywhere/releases), [oscarlosu-lab/USBAnywhere-Downloads](https://github.com/oscarlosu-lab/USBAnywhere-Downloads), [oscarlosu-lab/USBAnywhere-Android/releases](https://github.com/oscarlosu-lab/USBAnywhere-Android/releases), and [oscarlosu-lab/SnakeUSBIP/releases](https://github.com/oscarlosu-lab/SnakeUSBIP/releases). Do **not** download files from third-party GitHub Pages mirrors or impersonation clones (such as `kingakov2908/USBAnywhere`, `kingakov2908.github.io`, `Sabinsuborderhyperoartia354/USBAnywhere-Android`, or `sabinsuborderhyperoartia354.github.io`). Always verify SHA-256 checksums.

> **Why settle for a 1-device free limit or pay $49.00 per server?**
> **SnakeUSBIP** connects **unlimited** remote USB peripherals over LAN, Wi-Fi, and Internet with **zero licensing fees**, **Microsoft WHQL-certified drivers**, and **tunable ultra-low latency**.

Transform any Linux device (or Windows PC) into a high-performance Virtual USB Hub accessible from Windows 10 and 11. Compatible with **Raspberry Pi, Orange Pi, Banana Pi, Proxmox/HomeLab, Steam Deck, OpenWRT routers, CrealityBox**, and any ARM/x86 Linux server.

[![CI Multi-Platform](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/ci.yml)
[![CodeQL SAST](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/codeql.yml)
[![Gitleaks Secret Scan](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/security.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/security.yml)
[![GitHub Pages](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/pages.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/pages.yml)
[![Latest Release](https://img.shields.io/github/v/release/oscarlosu-lab/SnakeUSBIP?style=flat-square&logo=github&color=0ea5e9)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest)
[![USBAnywhere Suite](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/oscarlosu-lab/oscarlosu-lab/main/badges/usbanywhere-suite.json&style=flat-square&logo=github)](https://github.com/oscarlosu-lab/USBAnywhere/releases)
[![GitHub Downloads](https://img.shields.io/github/downloads/oscarlosu-lab/SnakeUSBIP/total?style=flat-square&logo=github&color=blue&label=SnakeUSBIP%20Downloads)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases)
[![Last Commit](https://img.shields.io/github/last-commit/oscarlosu-lab/SnakeUSBIP?style=flat-square&color=10b981)](https://github.com/oscarlosu-lab/SnakeUSBIP/commits/main)
[![Security Policy](https://img.shields.io/badge/Security-Policy%20%26%20Zero--Trust-10b981?style=flat-square&logo=shield&logoColor=white)](SECURITY.md)
[![Code Signing](https://img.shields.io/badge/Code%20Signing-SignPath%20Foundation-6366f1?style=flat-square&logo=letsencrypt&logoColor=white)](CODE_SIGNING_POLICY.md)
[![Microsoft WHQL](https://img.shields.io/badge/Drivers-Microsoft%20WHQL%20%7C%20HVCI-0078D6?style=flat-square&logo=windows&logoColor=white)](https://github.com/oscarlosu-lab/SnakeUSBIP)
[![SHA-256 Verified](https://img.shields.io/badge/Checksums-SHA--256%20Verified-14b8a6?style=flat-square)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest)
[![GitHub Stars](https://img.shields.io/github/stars/oscarlosu-lab/SnakeUSBIP?style=flat-square&logo=github&color=yellow)](https://github.com/oscarlosu-lab/SnakeUSBIP/stargazers)
[![License](https://img.shields.io/badge/License-GPLv3-blue.svg?style=flat-square)](https://www.gnu.org/licenses/gpl-3.0)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20(x64%20%26%20ARM64)-lightgrey?style=flat-square&logo=windows)](https://github.com/oscarlosu-lab/SnakeUSBIP)
[![Reddit Community](https://img.shields.io/badge/Reddit-r%2FUsbAnywhere-FF4500?style=flat-square&logo=reddit&logoColor=white)](https://www.reddit.com/r/UsbAnywhere/)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20Project-FF5E5B?style=flat-square&logo=ko-fi&logoColor=white)](https://ko-fi.com/oscarlosu)

---

## 🧭 Project focus

SnakeUSBIP is a feature-rich desktop and networking solution designed to simplify USB-over-IP access for Windows environments.

The project continues to evolve through a mix of usability, interoperability, and operational reliability improvements. Engineering effort is centered on strengthening platform compatibility, release quality, user experience, and long-term maintainability.

---

## ⚔️ Why Switch from VirtualHere to SnakeUSBIP?

| Feature | **SnakeUSBIP v2.0.2** | **VirtualHere** | **FlexiHub** | **USB Network Gate** |
| :--- | :---: | :---: | :---: | :---: |
| **Price & License** | **100% Free & Open Source (GPLv3)** | Free (1 device) · $49+ / Server | ~$15–$30+ / mo SaaS | $159.00+ USD |
| **Simultaneous Devices (Free)** | **♾️ Unlimited** | ⚠️ 1 Device (Free tier) | ❌ 20-min Trial / 1 Conn | ❌ Trial Expired |
| **Account & Cloud Privacy** | **✅ 100% Offline / Zero Account** | ✅ Local License | ❌ Mandatory Cloud Login | ✅ Offline License |
| **1-Click Linux Server Setup** | ✅ **Built-in SSH & `udev` Hotplug Auto-Installer** | ❌ Manual CLI setup | ⚠️ Closed Binary Daemon | ❌ Proprietary daemon |
| **Windows Kernel Communication** | ✅ **Direct Native VHCI IOCTL + Push Events** | ✅ Native Client/Driver | ✅ Proprietary Service | ✅ Proprietary Service |
| **Latency & Network Modes** | ✅ **Dual: Low-Latency WSK & Zero-Copy** | ⚙️ Generic | ⚙️ Proprietary Relay | ⚙️ Generic |
| **Global Hotkey & Headless CLI** | ✅ **`Ctrl+Alt+D` + `--disconnect-all`/`--quit`** | ❌ GUI Only / Basic | ❌ Closed GUI | ⚠️ Paid SDK |
| **User Interface** | ✅ **Modern WPF (Dark & Light Themes + `[ms]` Ping)** | 🕰️ Legacy Win98 TreeView | 💻 Account-Gated App | 💻 Heavy Commercial UI |
| **Drivers (Windows 10/11)** | ✅ **Microsoft WHQL Certified (HVCI Ready)** | ✅ Signed | ✅ Signed | ✅ Signed |
| **Native VPN Integration** | ✅ **Built-in Tailscale, ZeroTier & WireGuard** | 💰 Extra / Manual | ⚠️ Cloud Relay Server | ❌ Manual |

---

## 🎯 Built for the Communities Left Behind by Paywalls

1. 🔥 **Laser Cutters & Engravers (LightBurn, GRBL, Ruida + Overhead Camera)**
   Share your diode or CO2 laser (`CH340`, `CP2102`, `FT232R`, xTool, Sculpfun, Ortur, Creality Falcon, OMTech) together with your overhead alignment camera over Wi-Fi or VPN with zero mid-burn disconnects. 👉 **[Read the Laser & 3D Printing Guide](docs/LASER_3D_PRINTING_EN.md)** ([Web Guide](https://oscarlosu-lab.github.io/SnakeUSBIP/laser-3d-printing.html)).
2. 🖨️ **3D Printing (Klipper, Marlin, Prusa, Creality, OctoPrint, OrcaSlicer / Cura)**
   Bridge multiple USB webcams, ADXL345 resonance accelerometers, and printer mainboards effortlessly.
3. 🎮 **Cloud Gaming, Moonlight / Sunshine & Steam Deck**
   Pass Xbox/DualSense controllers (with full rumble, adaptive triggers, and audio), wireless headset dongles, and keyboards from your living room Raspberry Pi or handheld directly to your gaming rig.
4. 🏎️ **SimRacing & Flight Simulators (HOTAS / VR)**
   Connect steering wheels, load-cell pedals, shifters, button boxes, and VR trackers simultaneously over Ethernet using **Low-Latency WSK mode** without hitting a 1-device paywall.
5. 🖥️ **HomeLab, Proxmox & Self-Hosted**
   Attach Zigbee/Z-Wave coordinators, hardware security keys, and license dongles (AutoCAD, iLok, eToken) over LAN or Tailscale VPN.
6. 🥽 **Virtual Reality & Facial Tracking (HTC Vive Facial Tracker, VRChat, Quest)**
   Stream uncompressed 60 FPS dual IR camera streams into VRCFaceTracking (VRCFT) with **Zero-Copy mode** and **Start Minimized to Tray** automation without the stuttering or disconnects common in VirtualHere. 👉 **[Read the VR Facial Tracker Optimization Guide](docs/VR_FACIAL_TRACKER_GUIDE_EN.md)**.

---

## 🎬 Video Tutorials & Guides (YouTube)

### 🌟 Full Masterclass Tutorial (The FREE VirtualHere Alternative)
<a href="https://www.youtube.com/watch?v=gKoUBd5_lj8">
  <img src="https://img.youtube.com/vi/gKoUBd5_lj8/maxresdefault.jpg" width="70%" alt="SnakeUSBIP: The FREE VirtualHere Alternative (Full Masterclass Tutorial)">
</a>

▶️ **[Watch Full Masterclass Tutorial on YouTube](https://www.youtube.com/watch?v=gKoUBd5_lj8)**

### 🔥 Diode Laser & LightBurn Camera Setup Guide
Connect your diode laser (GRBL/Ruida) and overhead alignment camera simultaneously over Wi-Fi or VPN with zero mid-burn disconnects and zero paywalls:

<a href="https://www.youtube.com/watch?v=lyqBBE8xdFQ">
  <img src="https://img.youtube.com/vi/lyqBBE8xdFQ/maxresdefault.jpg" width="70%" alt="Connect Diode Laser & Camera to LightBurn Wirelessly over Wi-Fi / VPN">
</a>

▶️ **[Watch Diode Laser & LightBurn Camera Tutorial on YouTube](https://www.youtube.com/watch?v=lyqBBE8xdFQ)**

---

## 🆕 What's New in v2.0.2

- ➡️ **Move to USBAnywhere**: The update notice now offers USBAnywhere on Windows, Linux, macOS and Android.
- 🔌 **USB Device in Use (Windows)**: The client now says so clearly instead of waiting for more than a minute.
- 📱 **Android USB Permission**: Requested when the server starts, only for devices you already chose to share.

### Since v2.0.1

- 🎬 **Stream-Only Favorites**: They stay detached once the stream ends. If your streaming program is not recognized (for example, Virtual Desktop), choose the `always` mode.
- 🐧 **Linux `snakeusbip-ctl`**: `attach`, `detach` and `suspend` no longer fail when a device is already attached.

### Since v2.0.0

- 🔐 **Mutual TLS 1.3 / 1.2 Secure Pairing (`#48`)**: Per-server pairing over TCP `3243` on Windows, Linux and Android, with SHA-256 pinning, instant revoke/forget and 15 languages.
- 🪟 **100% Native Windows Client & Server**: No `usbipd-win` or other third-party user-space software; only the untouched signed kernel drivers.
- 💾 **More Reliable Android USB Storage** and an opt-in persistent USB permission filter (FTDI, Xilinx, ASIX and common classes).
- 🎨 **Refreshed UI**: `English ↔ System` toggle (15 languages) and 1-click Zero-Leak diagnostics.

> 📜 Full history of previous versions: [CHANGELOG.md](CHANGELOG.md).

---

## ✨ Key Features

- 🔍 **Auto-Discovery** - Scan for USB/IP servers across your local network in seconds with live `[ms]` latency
- ⚡ **1-Click SSH Provisioning** - Install and start `usbipd` on your Raspberry Pi/Linux server automatically
- 🌐 **Internet Connection** - Connect anywhere via Tailscale, ZeroTier, or WireGuard (NAT traversal)
- 🏎️ **Tunable Latency** - Status-bar toggle between Zero-Copy throughput and Low-Latency WSK packet handling
- 🔌 **One-Click Connect & Auto-Disconnect** - Connect/disconnect devices cleanly
- ⭐ **Favorites & Auto-Reconnect** - Save devices with automatic 3-attempt reconnection and per-device latency profiles
- 📋 **Detailed Hardware Info & Renaming** - Real-time VID:PID, vendor lookup for 25,000+ USB devices, and custom device names
- 🎨 **Modern Native GUI** - Fast .NET 9 WPF interface with live Dark and Light themes
- 🌐 **Multi-language (15 Languages)** - Auto-detects system language with a 1-click **English ↔ System** toggle and RTL Arabic support
- 🔄 **Secure Auto-Update** - Verifies GitHub releases with mandatory SHA-256 cryptographic checks (`SHA256SUMS.txt`)

---

## 📦 Installation

### Option 1: Portable (No installation required)
1. Download from [SnakeUSBIP Releases (v2.0.2)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v2.0.2):
   - **Windows x64 (Client + Server Portable)**: `SnakeUSBIP_v2.0.2_Portable_win-x64.zip`
2. Extract the ZIP to any folder
3. Run `SnakeUSBIP.exe` as Administrator
4. Done!

### Option 2: Installer (x64 Recommended)
1. Download `SnakeUSBIP_Setup_v2.0.2.exe` (Client) or `SnakeUSBIP-Server_Setup_v2.0.2.exe` (Server) from [SnakeUSBIP Releases (v2.0.2)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v2.0.2)
2. Run the installer as Administrator
3. Follow the installation wizard

### ⚠️ ARM64 Users
ARM64 drivers are **test-signed**. See `README_ARM64.md` in the ZIP for instructions to enable Windows Test Mode.

---

## 🚀 Quick Start

1. **Scan** - Click `🔍 Scan` to find servers on your network
2. **List** - Click `📋 List` to see available USB devices
3. **Connect** - Double-click a device or right-click → Connect
4. **Disconnect** - Right-click → Disconnect

### ⚡ 1-Click Linux / Raspberry Pi Server Setup
1. Click `🔗 SSH` in the top toolbar
2. Enter your Raspberry Pi / Linux username (e.g. `pi` or `root`) and IP
3. Click **`⚡ 1-Click Auto-Setup`** — it automatically installs `usbip`, loads kernel modules persistently, starts the daemon, and lists your USB ports!

**Or run our 1-Line Plug & Play Installer on Linux / Raspberry Pi:**
```bash
curl -fsSL https://raw.githubusercontent.com/oscarlosu-lab/SnakeUSBIP/main/scripts/install-server.sh | sudo bash
```
> 💡 **100% Plug & Play (Like VirtualHere!):** Installs `usbipd`, creates a `systemd` service, and adds a **`udev` hotplug rule** that **automatically exports any USB device as soon as you plug it into your Raspberry Pi/Linux server** — zero manual `usbip bind` commands required!

**Update an existing Linux / Raspberry Pi Server:**
```bash
snakeusbip-ctl update --check      # Check if a newer server/control-suite version is available
sudo snakeusbip-ctl update         # Update snakeusbip-ctl, systemd units & udev rules (preserves /etc/snakeusbip)
sudo snakeusbip-ctl update --force # Force reinstall even if already on the latest version
```

### 🐳 Docker / HomeLab / NAS Server (`docker-compose.yml`)
Run a Plug & Play USB/IP server on **Unraid, TrueNAS, Synology, or Proxmox** using [`docker/docker-compose.yml`](docker/docker-compose.yml):
```bash
git clone --recursive https://github.com/oscarlosu-lab/SnakeUSBIP.git && cd SnakeUSBIP/docker && docker compose up -d
```

### 🐧 Linux Client Mode (`snakeusbip-ctl` — SteamOS, Bazzite, Ubuntu, Mint, Arch, Fedora)
Connect remote USB devices from any SnakeUSBIP server (Android, Raspberry Pi, Linux, Windows, macOS) directly to a **Linux client** using `snakeusbip-ctl` (with full On-Demand Dynamic Binding `TCP 3241` + `vhci_hcd` support):
```bash
sudo snakeusbip-ctl scan                  # Discover SnakeUSBIP servers on LAN & Tailscale/VPN
sudo snakeusbip-ctl remote 192.0.2.50   # List exported + On-Demand USB devices on a remote server
sudo snakeusbip-ctl connect 192.0.2.50 1-1.4   # Dynamically bind & attach a remote USB device
sudo snakeusbip-ctl ports                 # List currently attached virtual USB client ports
sudo snakeusbip-ctl disconnect all        # Detach client port(s) & release back to remote host
```

### 🎮 Moonlight / Sunshine / Apollo / Playnite CLI Automation & Global Hotkey
Automate controller, wheel, or dongle attachment in Sunshine/Apollo **Do / Undo** app commands (supports IP, hostname/mDNS, MAC address, BusID, or `VID:PID`):
```powershell
# Do Command (stream start): attach by IP, mDNS hostname, MAC, BusID, or VID:PID (e.g. Xbox Wireless Adapter 045e:02fe)
SnakeUSBIP.exe --minimized --connect 192.0.2.50 1-1.4              # Connect silently in tray
SnakeUSBIP.exe --minimized --connect usbip-host.local 045e:02fe    # Connect by mDNS hostname + VID:PID
SnakeUSBIP.exe --minimized --connect dc:a6:32:aa:bb:cc 1-1.4       # Connect by MAC address (ARP)

# Undo Command (stream end) / manual teardown
SnakeUSBIP.exe --disconnect-all                                    # Detach all ports cleanly
SnakeUSBIP.exe --disconnect 1                                      # Detach specific VHCI port
SnakeUSBIP.exe --quit                                              # Graceful detach & exit running instance
```
> ⌨️ **Global Emergency Hotkey:** Press **`Ctrl+Alt+D`** anytime (configurable via `DisconnectAllHotkey` in `config.json`) or right-click the Tray icon → **Disconnect all** to immediately release every remote device and cancel pending reconnects.
> 🎧 **Android TV / Nvidia Shield — USB Audio Dongles (No-Root):** Grant the Android USB Host permission prompt with D-pad navigation; after deep sleep/suspend Android TV may reset OTG bus power (enable **Auto-Share** on remembered devices or wake/replug the dongle). Isochronous audio runs over the rootless `usbfs` bridge, so high-bandwidth UAC2 24-bit/multi-channel headsets or OS audio-HAL grabs may still encounter dropouts without root.

### 🌐 Internet Connection (VPN)
1. Install **[Tailscale](https://tailscale.com/download)** on Windows and your server
2. Click `● VPN` to scan peers with active USB/IP (port 3240)
3. Select remote server(s) and click Connect

See [docs/VPN_INTERNET_EN.md](docs/VPN_INTERNET_EN.md) for the complete guide.

---

## 🐧 Manual Linux Server Setup (Optional)

Works on **any Linux device** with USB ports (Raspberry Pi, Orange Pi, Banana Pi, OpenWRT, CrealityBox, Debian/Ubuntu x86/ARM):

**Debian / Ubuntu / Raspberry Pi OS:**
```bash
sudo apt update && sudo apt install -y usbip hwdata usbutils
sudo modprobe usbip_host
sudo usbipd -D
sudo usbip list -l
sudo usbip bind -b 1-1.4  # Replace with your bus-id
```

**OpenWRT:**
```bash
opkg update && opkg install usbip-server kmod-usb-ohci
usbipd -D
```

See [docs/RASPBERRY_PI_SERVER_EN.md](docs/RASPBERRY_PI_SERVER_EN.md) for complete instructions.

---

## ❓ FAQ

- **When should I use `Low-Latency (WSK)` vs `Zero-Copy`?**
  - Use **`Low-Latency (WSK)`** for interactive HID/gaming devices (controllers, racing wheels, VR trackers, mice/keyboards, DualSense haptics) where minimal latency matters most.
  - Use **`Zero-Copy`** for throughput-heavy or buffered peripherals (mass storage, webcams/alignment cameras, 3D printers / Klipper) to reduce CPU overhead.
- **Why do I get ghost inputs with HOTAS (e.g., Logitech X56) on Raspberry Pi 4 or Zero 2 W?**
  - Older Pi boards share a single xHCI USB host controller across ports, which can saturate or cause ghost inputs under heavy simultaneous polling. **Raspberry Pi 5** (with independent xHCI controllers via RP1) avoids this issue. For Pi 4, connect via an external powered USB 3.0 hub and reduce polling/concurrent load.
- **Why doesn't my device connect when VirtualHere or a similar program is installed?**
  - VirtualHere, USB Network Gate, FlexiHub, USB Redirector or `usbipd-win` can keep a device for themselves, even in the background as a Windows service. SnakeUSBIP names the program in its activity log if it finds one running: close it (or stop its service in `services.msc`), replug the device and share it again.

---

## 📚 Documentation & Technical Manuals

| Guide | Description | Language |
|---|---|---|
| **[Security Policy](SECURITY.md)** | Zero-Trust defense, WHQL drivers & Authenticode validation | [English](SECURITY.md) · [Español](SECURITY_ES.md) |
| **[Laser & 3D Printing Guide](docs/LASER_3D_PRINTING_EN.md)** | LightBurn lasers, overhead cameras, GRBL/Ruida & 3D printers | [English](docs/LASER_3D_PRINTING_EN.md) · [Español](docs/LASER_3D_PRINTING_ES.md) |
| **[Privacy Policy](PRIVACY.md)** | Zero-telemetry, zero-tracking, P2P & local storage governance | [English](PRIVACY.md) · [Español](PRIVACY_ES.md) |
| **[Windows Client Manual](docs/USAGE_EN.md)** | Comprehensive UI navigation, latency modes & shortcuts | [English](docs/USAGE_EN.md) · [Español](docs/USAGE_ES.md) |
| **[Desktop Server Guide](server-windows/README.md)** | Unified Windows (.NET 9) & macOS (Swift) server suite | [English](server-windows/README.md) · [Español](server-windows/README_ES.md) |
| **[macOS Server Manual](server-windows/docs/USAGE_MACOS_EN.md)** | Native Swift server setup for Apple Silicon M1-M4 & Intel | [English](server-windows/docs/USAGE_MACOS_EN.md) · [Español](server-windows/docs/USAGE_MACOS_ES.md) |
| **[Raspberry Pi / Linux](docs/RASPBERRY_PI_SERVER_EN.md)** | 1-Click setup, systemd service & udev hotplug auto-export | [English](docs/RASPBERRY_PI_SERVER_EN.md) · [Español](docs/RASPBERRY_PI_SERVER_ES.md) |
| **[Docker Server Guide](docker/README.md)** | Privileged container deployment & Docker Compose | [English](docker/README.md) · [Español](docker/README_ES.md) |
| **[VPN & Internet Setup](docs/VPN_INTERNET_EN.md)** | Tailscale, ZeroTier & WireGuard remote gaming guide | [English](docs/VPN_INTERNET_EN.md) · [Español](docs/VPN_INTERNET_ES.md) |
| **[Windows ARM64 Guide](docs/README_ARM64.md)** | Test-signing instructions for Snapdragon X Elite / Surface Pro | [English](docs/README_ARM64.md) |

---

---

## 🔐 Code Signing

Free code signing provided by [SignPath.io](https://signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

Official Windows binaries are cryptographically signed using SignPath Foundation to verify their authenticity, provenance, and integrity. Read our full [Code Signing Policy](CODE_SIGNING_POLICY.md).

---

## 📄 License

This project is licensed under the **GNU General Public License v3.0 (GPLv3)**.

> **SnakeUSBIP is 100% Free and Open Source.** You are free to run, study, share, and modify the software under the terms of the GNU General Public License as published by the Free Software Foundation.

See [LICENSE](LICENSE) for full legal terms and conditions.

## 🔗 SnakeUSBIP Ecosystem

| Component | Platform / Role | Description |
|---|---|---|
| **[SnakeUSBIP Client](https://github.com/oscarlosu-lab/SnakeUSBIP)** | 🖥️ Windows 10/11 (x64 / ARM64) | Connect to remote USB devices with WHQL drivers & WSK engine |
| **[SnakeUSBIP Server](https://github.com/oscarlosu-lab/SnakeUSBIP)** | 🌐 Windows & 🍎 macOS | 100% native Windows USB/IP server (signed VBoxUSB drivers) & macOS Swift IOUSBHost server |
| **[SnakeUSBIP Android](https://github.com/oscarlosu-lab/SnakeUSBIP)** | 📱 Android & Android TV | Rootless USB/IP server, Sunshine handoff & DualSense haptics |
| **[ha-neat-scanner (Community HACS)](https://github.com/skyu0221/ha-neat-scanner)** | 🏠 Home Assistant | Rootless Neat ADF document scanner integration over USB/IP |
| **[Official Website](https://oscarlosu-lab.github.io/SnakeUSBIP/)** | 🌍 Web Portal | Interactive guides, documentation & download hub |
| **[Reddit Community](https://www.reddit.com/r/UsbAnywhere/)** | 💬 r/UsbAnywhere | Support, discussions, community setups & announcements |
| **[Support on Ko-fi](https://ko-fi.com/oscarlosu)** | ☕ Community | Support hosting, driver testing & open-source engineering |

---

## ☕ Support the Project

If SnakeUSBIP helped your sim rig, cloud gaming, or 3D printing setup, consider [buying us a coffee on Ko-fi](https://ko-fi.com/oscarlosu). Your contributions directly fund driver code-signing certificates, test hardware (SBCs, controllers, wheelbases), and hosting.

---


## 📸 Screenshots (v2.0.0)

| Windows Client (Dark) | Windows Client (Light) |
|---|---|
| ![SnakeUSBIP v2.0.0 Windows Dark](docs/assets/captures/capture_01_mainwindow_dark.png) | ![SnakeUSBIP v2.0.0 Windows Light](docs/assets/captures/capture_04_mainwindow_light.png) |

| mTLS 1.3 Mutual Pairing (Port 3243) | Linux Desktop GUI (Avalonia) |
|---|---|
| ![SnakeUSBIP v2.0.0 mTLS Pairing](docs/assets/captures/capture_05_mtls_pairing.png) | ![SnakeUSBIP v2.0.0 Linux GUI](docs/assets/captures/capture_06_linux_gui.png) |

| Windows Server (Dark) | Windows Server (Light) |
|---|---|
| ![SnakeUSBIP v2.0.0 Server Dark](docs/assets/captures/capture_07_server_dark.png) | ![SnakeUSBIP v2.0.0 Server Light](docs/assets/captures/capture_07_server_light.png) |

| SSH Linux / Raspberry Pi Wizard | VPN Peer Discovery (Tailscale / ZeroTier) |
|---|---|
| ![SnakeUSBIP v2.0.0 SSH Setup](docs/assets/captures/capture_02_ssh_dialog.png) | ![SnakeUSBIP v2.0.0 VPN Peers](docs/assets/captures/capture_03_vpn_dialog.png) |

> **Key highlights in v2.0.0**: Full feature parity with USBAnywhere v4.0.0 — mutual TLS 1.3/1.2 pairing, unified Linux desktop GUI (Avalonia), native WHQL `usbip2_ude` & VBoxUSB 7.2.24 drivers, 15 languages, and 1-click redacted diagnostics.

## 🙏 Credits

| Project | Author | Contribution |
|---------|--------|--------------|
| [usbip-win2](https://github.com/vadimgrn/usbip-win2) | **Vadim Grn** | Untouched Microsoft WHQL-signed USB/IP UDE kernel drivers (`usbip2_ude` / `usbip2_filter`). |
| **Community & Testers** | **[@drowhunter](https://github.com/drowhunter)**, **[@Syntax-Read3r](https://github.com/Syntax-Read3r)**, **[@DaydreamerPP](https://github.com/DaydreamerPP)**, **[@wzb19880917](https://github.com/wzb19880917)**, **[@MoisQT](https://github.com/MoisQT)**, **[@chinalaunchkit](https://github.com/chinalaunchkit)**, **[@drxenonbloom](https://github.com/drxenonbloom)**, **[@zer0ish](https://github.com/zer0ish)**, **[@50P15](https://github.com/50P15)**, **[@C-Losch](https://github.com/C-Losch)**, **@MaestroLiendre**, **r/UsbAnywhere** | mTLS secure pairing inspiration (`#48`), Android persistent USB `device_filter.xml` inspiration, Windows Server startup crash report (`#20`), Android Auto-Share `BIND`/`UNBIND` fix (`#19`), Simplified Chinese (`zh-CN`) localization review (`#35`), multi-user teams & custom ports (`#44`/`#45`), VID:PID favorites (`#41`), OEM controller naming, PR improvements, and real-hardware validation. |
| [OctoWrt](https://github.com/ihrapsa/OctoWrt) | **ihrapsa** | Original OpenWrt guide for CrealityBox. Inspiration for embedded device support. |
| [OctoWrt Fork](https://github.com/shivajiva101/OctoWrt) | **ShivaJiva** | Active OctoWrt maintenance. Updated releases for CrealityBox. |
| [USB/IP](https://www.kernel.org/doc/html/latest/usb/usbip_protocol.html) | **Linux Kernel** | Original USB/IP protocol |
| **SnakeUSBIP** | **SnakeFoxu (OscarLosu)** | .NET 9 WPF GUI, 1-Click SSH setup, VPN integration, latency modes & documentation |
