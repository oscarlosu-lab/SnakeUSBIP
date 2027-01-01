# 🌐 SnakeUSBIP — La Alternativa Libre y Gratuita a VirtualHere para Windows

🌐 **Idioma / Language:** [English](README.md) | **Español**

**v2.0.2** | [🌍 Web Oficial](https://oscarlosu-lab.github.io/SnakeUSBIP/) | [📦 Releases y Descargas](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest) | [🌐 USBAnywhere (Producto Final)](https://github.com/oscarlosu-lab/USBAnywhere) | [💬 Comunidad Reddit](https://www.reddit.com/r/UsbAnywhere/) | [📖 Manual de Usuario](docs/USAGE_ES.md) | [🌐 Conexión VPN](docs/VPN_INTERNET_ES.md)

> [!IMPORTANT]
> **SnakeUSBIP ahora es [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere).** La `v2.0.2` es la última versión de SnakeUSBIP: su aviso de actualización te lleva a USBAnywhere, donde sigue el desarrollo. En Windows, el instalador de USBAnywhere conserva tus ajustes. Si empiezas ahora, instala [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere) directamente.

> [!CAUTION]
> **Aviso de Seguridad — Solo Descargas Oficiales:** Las versiones oficiales se distribuyen **exclusivamente** a través de [oscarlosu-lab/USBAnywhere/releases](https://github.com/oscarlosu-lab/USBAnywhere/releases), [oscarlosu-lab/USBAnywhere-Downloads](https://github.com/oscarlosu-lab/USBAnywhere-Downloads), [oscarlosu-lab/USBAnywhere-Android/releases](https://github.com/oscarlosu-lab/USBAnywhere-Android/releases) y [oscarlosu-lab/SnakeUSBIP/releases](https://github.com/oscarlosu-lab/SnakeUSBIP/releases). **No** descargues archivos desde espejos de terceros ni clones de suplantación (como `kingakov2908/USBAnywhere`, `kingakov2908.github.io`, `Sabinsuborderhyperoartia354/USBAnywhere-Android` o `sabinsuborderhyperoartia354.github.io`). Verifica siempre las sumas SHA-256.

> **¿Por qué conformarte con 1 dispositivo en la edición gratuita o pagar 49,00 $ por servidor?**
> **SnakeUSBIP** conecta **ilimitados** periféricos USB remotos por LAN, Wi-Fi e Internet con **cero licencias**, **drivers certificados WHQL por Microsoft** y **latencia ultrabaja ajustable**.

Transforma cualquier dispositivo Linux (o PC Windows) en un Hub USB Virtual de alto rendimiento accesible desde Windows 10 y 11. Compatible con **Raspberry Pi, Orange Pi, Banana Pi, Proxmox/HomeLab, Steam Deck, routers OpenWRT, CrealityBox** y cualquier servidor ARM/x86 con Linux.

[![CI Multi-Platform](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/ci.yml)
[![CodeQL SAST](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/codeql.yml)
[![Gitleaks Secret Scan](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/security.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/security.yml)
[![GitHub Pages](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/pages.yml/badge.svg?branch=main)](https://github.com/oscarlosu-lab/SnakeUSBIP/actions/workflows/pages.yml)
[![Latest Release](https://img.shields.io/github/v/release/oscarlosu-lab/SnakeUSBIP?style=flat-square&logo=github&color=0ea5e9)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest)
[![USBAnywhere Suite](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/oscarlosu-lab/oscarlosu-lab/main/badges/usbanywhere-suite.json&style=flat-square&logo=github&label=Suite%20USBAnywhere)](https://github.com/oscarlosu-lab/USBAnywhere/releases)
[![GitHub Downloads](https://img.shields.io/github/downloads/oscarlosu-lab/SnakeUSBIP/total?style=flat-square&logo=github&color=blue&label=Descargas%20SnakeUSBIP)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases)
[![Last Commit](https://img.shields.io/github/last-commit/oscarlosu-lab/SnakeUSBIP?style=flat-square&color=10b981)](https://github.com/oscarlosu-lab/SnakeUSBIP/commits/main)
[![Security Policy](https://img.shields.io/badge/Security-Policy%20%26%20Zero--Trust-10b981?style=flat-square&logo=shield&logoColor=white)](SECURITY.md)
[![Code Signing](https://img.shields.io/badge/Code%20Signing-SignPath%20Foundation-6366f1?style=flat-square&logo=letsencrypt&logoColor=white)](CODE_SIGNING_POLICY.md)
[![Microsoft WHQL](https://img.shields.io/badge/Drivers-Microsoft%20WHQL%20%7C%20HVCI-0078D6?style=flat-square&logo=windows&logoColor=white)](https://github.com/oscarlosu-lab/SnakeUSBIP)
[![SHA-256 Verified](https://img.shields.io/badge/Checksums-SHA--256%20Verified-14b8a6?style=flat-square)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest)
[![GitHub Stars](https://img.shields.io/github/stars/oscarlosu-lab/SnakeUSBIP?style=flat-square&logo=github&color=yellow)](https://github.com/oscarlosu-lab/SnakeUSBIP/stargazers)
[![License](https://img.shields.io/badge/Licencia-GPLv3-blue.svg?style=flat-square)](https://www.gnu.org/licenses/gpl-3.0)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20(x64%20%26%20ARM64)-lightgrey?style=flat-square&logo=windows)](https://github.com/oscarlosu-lab/SnakeUSBIP)
[![Reddit Community](https://img.shields.io/badge/Reddit-r%2FUsbAnywhere-FF4500?style=flat-square&logo=reddit&logoColor=white)](https://www.reddit.com/r/UsbAnywhere/)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-Apoyar%20Proyecto-FF5E5B?style=flat-square&logo=ko-fi&logoColor=white)](https://ko-fi.com/oscarlosu)

---

## ⚔️ ¿Por qué cambiar de VirtualHere a SnakeUSBIP?

| Característica | **SnakeUSBIP v2.0.2** | **VirtualHere** | **FlexiHub** | **USB Network Gate** |
| :--- | :---: | :---: | :---: | :---: |
| **Precio y Licencia** | **100% Gratis y Código Abierto (GPLv3)** | Gratis (1 disp.) · 49+ USD / Serv. | ~15–30+ USD / mes SaaS | +159,00 USD |
| **Dispositivos Simultáneos (Free)** | **♾️ Ilimitados** | ⚠️ Solo 1 (Edición gratuita) | ❌ Trial 20 min / 1 Conex. | ❌ Trial limitado |
| **Privacidad y Cero Cuentas** | **✅ 100% Local / Sin Cuentas Cloud** | ✅ Licencia Local | ❌ Cuenta Cloud Obligatoria | ✅ Licencia Offline |
| **Instalación Servidor en 1-Click** | ✅ **Auto-Instalador SSH y `udev` Hotplug** | ❌ Manual por consola | ⚠️ Demonio Cerrado | ❌ Demonio privativo |
| **Comunicación Kernel Windows** | ✅ **IOCTL Nativo VHCI + Eventos Push** | ✅ Driver Nativo | ✅ Servicio Privativo | ✅ Servicio Privativo |
| **Modos de Latencia de Red** | ✅ **Dual: Low-Latency WSK y Zero-Copy** | ⚙️ Genérico | ⚙️ Relay Privativo | ⚙️ Genérico |
| **Atajo Global y CLI Headless** | ✅ **`Ctrl+Alt+D` + `--disconnect-all`/`--quit`** | ❌ Solo GUI / Básico | ❌ GUI Cerrada | ⚠️ SDK de Pago |
| **Interfaz de Usuario** | ✅ **WPF Moderna (Temas Oscuro/Claro + Ping `[ms]`)** | 🕰️ Árbol clásico Win98 | 💻 App con Login | 💻 Pesada |
| **Drivers (Windows 10/11)** | ✅ **Certificados WHQL (Soporte HVCI)** | ✅ Firmados | ✅ Firmados | ✅ Firmados |
| **Integración VPN Nativa** | ✅ **Detección Tailscale, ZeroTier y WireGuard** | 💰 Extra / Manual | ⚠️ Servidores Relay Cloud | ❌ Manual |

---

## 🎯 Diseñado para las Comunidades cansadas de Muros de Pago

1. 🔥 **Cortadores y Grabadores Láser (LightBurn, GRBL, Ruida + Cámara Cenital)**
   Comparte tu láser de diodo o CO2 (`CH340`, `CP2102`, `FT232R`, xTool, Sculpfun, Ortur, Creality Falcon, OMTech) junto con tu cámara cenital por Wi-Fi o VPN sin cortes a mitad de grabado. 👉 **[Leer la Guía de Láser e Impresión 3D](docs/LASER_3D_PRINTING_ES.md)** ([Guía Web](https://oscarlosu-lab.github.io/SnakeUSBIP/laser-3d-printing.html)).
2. 🖨️ **Impresión 3D (Klipper, Marlin, Prusa, Creality, OctoPrint, OrcaSlicer / Cura)**
   Comparte múltiples cámaras USB, acelerómetros ADXL345 y placas de impresoras 3D sin cables.
3. 🎮 **Cloud Gaming, Moonlight / Sunshine y Steam Deck**
   Conecta mandos Xbox/DualSense (con vibración completa, gatillos adaptativos y audio), dongles de auriculares inalámbricos y teclados desde la Raspberry Pi de tu salón directamente a tu PC Gaming.
4. 🏎️ **SimRacing y Simuladores de Vuelo (HOTAS / VR)**
   Conecta volante, pedalera, caja de cambios, botonera y trackers VR simultáneamente por Ethernet usando el modo **Low-Latency WSK** sin pagar licencias por superar 1 dispositivo.
5. 🖥️ **HomeLab, Proxmox y Self-Hosted**
   Pasa coordinadores Zigbee/Z-Wave, llaves de seguridad física y dongles de licencia (AutoCAD, iLok, eToken) por LAN o VPN Tailscale.
6. 🥽 **Realidad Virtual y Seguimiento Facial (HTC Vive Facial Tracker, VRChat, Quest)**
   Transmite streams duales de cámaras infrarrojas a 60 FPS sin comprimir hacia VRCFaceTracking (VRCFT) usando el modo **Zero-Copy** y arranque minimizado en bandeja sin los congelamientos ni cortes habituales de VirtualHere. 👉 **[Leer la Guía de Optimización para VR y Facial Tracker](docs/VR_FACIAL_TRACKER_GUIDE_ES.md)**.

---

## 🎬 Vídeos Tutoriales y Guías (YouTube)

### 🌟 Masterclass Completa (La Alternativa GRATIS a VirtualHere)
<a href="https://www.youtube.com/watch?v=gKoUBd5_lj8">
  <img src="https://img.youtube.com/vi/gKoUBd5_lj8/maxresdefault.jpg" width="70%" alt="SnakeUSBIP: Tutorial Completo Alternativa a VirtualHere">
</a>

▶️ **[Ver Masterclass Completa en YouTube](https://www.youtube.com/watch?v=gKoUBd5_lj8)**

### 🔥 Tutorial Especializado: Láser Diodo y Cámara en LightBurn
Conecta tu grabadora láser diodo (GRBL/Ruida) y tu cámara cenital simultáneamente por Wi-Fi o VPN sin desconexiones ni límites de dispositivos:

<a href="https://www.youtube.com/watch?v=xz9jhgLx3pc">
  <img src="https://img.youtube.com/vi/xz9jhgLx3pc/maxresdefault.jpg" width="70%" alt="Conecta tu Láser Diodo y Cámara a LightBurn sin Cables">
</a>

▶️ **[Ver Tutorial de Láser y Cámara LightBurn en YouTube](https://www.youtube.com/watch?v=xz9jhgLx3pc)**

---

## 🆕 Novedades en v2.0.2

- ➡️ **Paso a USBAnywhere**: El aviso de actualización ofrece ahora USBAnywhere en Windows, Linux, macOS y Android.
- 🔌 **USB en uso (Windows)**: El cliente lo dice claramente en vez de esperar más de un minuto.
- 📱 **Permiso USB en Android**: Se pide al arrancar el servidor, solo para los dispositivos que ya elegiste compartir.

### Desde v2.0.1

- 🎬 **Favoritos solo durante el stream**: Ya no se vuelven a conectar cuando el stream termina. Si tu programa de streaming no se reconoce (por ejemplo, Virtual Desktop), elige el modo `always`.
- 🐧 **`snakeusbip-ctl` en Linux**: `attach`, `detach` y `suspend` ya no fallan cuando hay un dispositivo conectado.

### Desde v2.0.0

- 🔐 **Emparejamiento Seguro TLS Mutuo 1.3 / 1.2 (`#48`)**: Emparejamiento por servidor sobre TCP `3243` en Windows, Linux y Android, con pinning SHA-256, revocación/olvido instantáneo y 15 idiomas.
- 🪟 **Cliente y Servidor Windows 100% Nativos**: Sin `usbipd-win` ni otro software de terceros en espacio de usuario; solo los drivers de kernel firmados sin modificar.
- 💾 **Almacenamiento USB Más Fiable en Android** y filtro opcional de permiso USB persistente (FTDI, Xilinx, ASIX y clases comunes).
- 🎨 **Interfaz Renovada**: Cambio `Inglés ↔ Sistema` (15 idiomas) y diagnóstico Zero-Leak en 1 clic.

> 📜 Historial completo de versiones anteriores: [CHANGELOG.md](CHANGELOG.md).

---

## ✨ Características Principales

- 🔍 **Autodescubrimiento** - Escanea servidores USB/IP en tu red local en segundos con indicador de latencia `[ms]`
- ⚡ **Aprovisionamiento SSH 1-Click** - Instala e inicia `usbipd` en tu Raspberry Pi/Linux automáticamente
- 🌐 **Conexión por Internet** - Conecta desde cualquier lugar vía Tailscale, ZeroTier o WireGuard (NAT traversal)
- 🏎️ **Latencia Ajustable** - Botón en barra de estado para conmutar entre Zero-Copy y Low-Latency WSK
- 🔌 **Conexión en 1 Click y Desconexión Segura** - Libera puertos automáticamente al cerrar la app
- ⭐ **Favoritos y Auto-Reconexión** - Guarda dispositivos con reconexión automática (3 intentos) y perfil de latencia individual
- 📋 **Información de Hardware y Renombrado** - VID:PID, fabricante y producto de más de 25.000 dispositivos + nombres personalizados
- 🎨 **GUI Nativa WPF Moderna** - Interfaz fluida en .NET 9 con temas oscuro y claro en caliente
- 🌐 **Multi-idioma (15 Idiomas)** - Autodetección de idioma con botón **Inglés ↔ Sistema** en tiempo real y soporte RTL en árabe
- 🔄 **Auto-actualización Segura** - Descarga e instalación verificada mediante sumas criptográficas SHA-256 (`SHA256SUMS.txt`)

---

## 📦 Instalación

### Opción 1: Portable (Sin instalación)
1. Descarga desde [SnakeUSBIP Releases (v2.0.2)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v2.0.2):
   - **Windows x64 (Cliente + Servidor Portable)**: `SnakeUSBIP_v2.0.2_Portable_win-x64.zip`
2. Extrae el ZIP en cualquier carpeta
3. Ejecuta `SnakeUSBIP.exe` como Administrador
4. ¡Listo!

### Opción 2: Instalador (x64 Recomendado)
1. Descarga `SnakeUSBIP_Setup_v2.0.2.exe` (Cliente) o `SnakeUSBIP-Server_Setup_v2.0.2.exe` (Servidor) desde [SnakeUSBIP Releases (v2.0.2)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v2.0.2)
2. Ejecuta el instalador como Administrador
3. Sigue el asistente de instalación

### ⚠️ Usuarios ARM64
Los drivers ARM64 son **test-signed**. Ver `README_ARM64.md` en el ZIP para instrucciones sobre cómo habilitar Windows Test Mode.

---

## 🚀 Uso Rápido

1. **Escanear** - Click en `🔍 Escanear` para encontrar servidores en tu red
2. **Listar** - Click en `📋 Listar` para ver los dispositivos USB disponibles
3. **Conectar** - Doble-click en un dispositivo o click derecho → Conectar
4. **Desconectar** - Click derecho → Desconectar

### ⚡ Configurar Servidor Linux / Raspberry Pi en 1-Click
1. Haz click en `🔗 SSH` en la barra superior
2. Introduce el usuario de tu Raspberry Pi / Linux (ej. `pi` o `root`) y su IP
3. Pulsa **`⚡ 1-Click Auto-Instalar`** — instalará `usbip`, activará el módulo del kernel de forma persistente, iniciará el demonio y listará tus puertos USB automáticamente.

**O ejecuta el Instalador Plug & Play de 1 Línea en tu Linux / Raspberry Pi:**
```bash
curl -fsSL https://raw.githubusercontent.com/oscarlosu-lab/SnakeUSBIP/main/scripts/install-server.sh | sudo bash
```
> 💡 **100% Plug & Play (¡Igual que VirtualHere!):** Instala `usbipd`, crea el servicio `systemd` y añade una **regla `udev` hotplug** que **auto-exporta automáticamente cualquier USB en cuanto lo enchufas a la Raspberry Pi/Linux**, sin necesidad de escribir `usbip bind` a mano.

**Actualizar un Servidor Linux / Raspberry Pi ya instalado:**
```bash
snakeusbip-ctl update --check      # Comprueba si hay una versión más reciente disponible
sudo snakeusbip-ctl update         # Actualiza snakeusbip-ctl, unidades systemd y reglas udev (conserva /etc/snakeusbip)
sudo snakeusbip-ctl update --force # Fuerza la reinstalación aunque ya estés en la última versión
```

### 🐳 Servidor Docker / HomeLab / NAS (`docker-compose.yml`)
Despliega un servidor USB/IP Plug & Play en **Unraid, TrueNAS, Synology o Proxmox** usando [`docker/docker-compose.yml`](docker/docker-compose.yml):
```bash
git clone --recursive https://github.com/oscarlosu-lab/SnakeUSBIP.git && cd SnakeUSBIP/docker && docker compose up -d
```

### 🐧 Modo Cliente Linux (`snakeusbip-ctl` — SteamOS, Bazzite, Ubuntu, Mint, Arch, Fedora)
Conecta periféricos USB remotos desde cualquier servidor SnakeUSBIP (Android, Raspberry Pi, Linux, Windows, macOS) directamente en un **cliente Linux** mediante `snakeusbip-ctl` (compatible con On-Demand Dynamic Binding `TCP 3241` + `vhci_hcd`):
```bash
sudo snakeusbip-ctl scan                  # Descubrir servidores SnakeUSBIP en LAN y Tailscale/VPN
sudo snakeusbip-ctl remote 192.0.2.50   # Listar dispositivos USB remotos (exportados + On-Demand)
sudo snakeusbip-ctl connect 192.0.2.50 1-1.4   # Vincular dinámicamente y conectar el USB remoto
sudo snakeusbip-ctl ports                 # Ver puertos USB virtuales conectados localmente
sudo snakeusbip-ctl disconnect all        # Desconectar y devolver el periférico al host remoto
```

### 🎮 Automatización CLI y Atajo Global (Moonlight / Sunshine / Apollo / Playnite)
Automatiza la conexión y liberación de mandos, volantes o dongles en los comandos **Do / Undo** de Sunshine/Apollo (admite IP, hostname/mDNS, MAC, BusID o `VID:PID`):
```powershell
# Comando Do (al iniciar stream): conectar por IP, hostname mDNS, MAC, BusID o VID:PID (ej. Xbox Wireless Adapter 045e:02fe)
SnakeUSBIP.exe --minimized --connect 192.0.2.50 1-1.4              # Conectar minimizado en bandeja
SnakeUSBIP.exe --minimized --connect usbip-host.local 045e:02fe    # Conectar por hostname mDNS + VID:PID
SnakeUSBIP.exe --minimized --connect dc:a6:32:aa:bb:cc 1-1.4       # Conectar por dirección MAC (ARP)

# Comando Undo (al cerrar stream) / liberación manual
SnakeUSBIP.exe --disconnect-all                                    # Desconectar todos los puertos al instante
SnakeUSBIP.exe --disconnect 1                                      # Liberar puerto VHCI específico
SnakeUSBIP.exe --quit                                              # Liberación limpia y cierre de la instancia activa
```
> ⌨️ **Atajo Global de Emergencia:** Pulsa **`Ctrl+Alt+D`** en cualquier momento (configurable vía `DisconnectAllHotkey` en `config.json`) o clic derecho en Bandeja → **Desconectar todo** para soltar al instante todos los USB remotos y cancelar reconexiones pendientes.
> 🎧 **Android TV / Nvidia Shield — Dongles USB Audio (Sin Root):** Acepta el diálogo de permiso USB Host con el mando TV; tras suspensión profunda Android TV puede reiniciar la alimentación OTG (activa **Auto-Share** para dispositivos recordados o despierta/reconecta el dongle). El audio isócrono funciona sobre `usbfs` sin root, por lo que interfaces UAC2 de 24 bits/alto ancho de banda o bloqueos del Audio HAL del sistema pueden sufrir microcortes sin root.

### 🌐 Conexión por Internet (VPN)
1. Instala **[Tailscale](https://tailscale.com/download)** en Windows y en tu servidor
2. Click en `● VPN` para escanear peers con USB/IP activo (puerto 3240)
3. Selecciona el servidor remoto y pulsa Conectar

Ver [docs/VPN_INTERNET_ES.md](docs/VPN_INTERNET_ES.md) para la guía completa.

---

## 🐧 Configuración Manual del Servidor Linux (Opcional)

Compatible con **cualquier dispositivo Linux** con puertos USB (Raspberry Pi, Orange Pi, Banana Pi, OpenWRT, CrealityBox, Debian/Ubuntu x86/ARM):

**Debian / Ubuntu / Raspberry Pi OS:**
```bash
sudo apt update && sudo apt install -y usbip hwdata usbutils
sudo modprobe usbip_host
sudo usbipd -D
sudo usbip list -l
sudo usbip bind -b 1-1.4  # Sustituye por tu bus-id
```

**OpenWRT:**
```bash
opkg update && opkg install usbip-server kmod-usb-ohci
usbipd -D
```

Ver [docs/RASPBERRY_PI_SERVER_EN.md](docs/RASPBERRY_PI_SERVER_EN.md) para la guía detallada.

---

---

## ❓ Preguntas Frecuentes (FAQ)

- **¿Cuándo debo usar `Baja Latencia (WSK)` vs `Zero-Copy`?**
  - Usa **`Baja Latencia (WSK)`** para dispositivos HID y gaming (mandos, volantes, trackers VR, ratón/teclado, hápticos DualSense) donde prima la mínima latencia.
  - Usa **`Zero-Copy`** para periféricos de flujo continuo o almacenamiento (unidades USB, webcams/cámaras de alineación, impresoras 3D / Klipper) para reducir el uso de CPU.
- **¿Por qué aparecen *ghost inputs* con HOTAS (p. ej. Logitech X56) en Raspberry Pi 4 o Zero 2 W?**
  - Las placas anteriores comparten un único controlador host xHCI para sus puertos USB, lo que puede saturarse con *polling* intenso simultáneo. **Raspberry Pi 5** (con controladores xHCI independientes vía RP1) evita este problema. En Pi 4 ayuda usar un hub USB 3.0 con alimentación externa.
- **¿Por qué no conecta mi dispositivo si tengo VirtualHere o un programa parecido?**
  - VirtualHere, USB Network Gate, FlexiHub, USB Redirector o `usbipd-win` pueden quedarse con un dispositivo, incluso en segundo plano como servicio de Windows. SnakeUSBIP indica el programa en su registro de actividad si lo encuentra abierto: ciérralo (o detén su servicio en `services.msc`), vuelve a enchufar el dispositivo y compártelo de nuevo.

---

## 📚 Documentación y Políticas

| Guía | Descripción | Idioma |
|---|---|---|
| **[Política de Seguridad](SECURITY_ES.md)** | Defensa Zero-Trust, drivers WHQL y validación Authenticode | [Español](SECURITY_ES.md) · [English](SECURITY.md) |
| **[Guía Láser e Impresión 3D](docs/LASER_3D_PRINTING_ES.md)** | Láseres LightBurn, cámaras cenitales, GRBL/Ruida e impresoras 3D | [Español](docs/LASER_3D_PRINTING_ES.md) · [English](docs/LASER_3D_PRINTING_EN.md) |
| **[Política de Privacidad](PRIVACY_ES.md)** | Cero telemetría, cero rastreo, tráfico P2P y almacenamiento local | [Español](PRIVACY_ES.md) · [English](PRIVACY.md) |
| **[Manual de Cliente Windows](docs/USAGE_ES.md)** | Navegación de interfaz, modos de latencia y atajos | [Español](docs/USAGE_ES.md) · [English](docs/USAGE_EN.md) |
| **[Guía de Servidor Desktop](server-windows/README_ES.md)** | Suite unificada de servidor Windows (.NET 9) y macOS (Swift) | [Español](server-windows/README_ES.md) · [English](server-windows/README.md) |
| **[Raspberry Pi / Linux](docs/RASPBERRY_PI_SERVER_ES.md)** | Configuración en 1-clic, servicio systemd y auto-export udev | [Español](docs/RASPBERRY_PI_SERVER_ES.md) · [English](docs/RASPBERRY_PI_SERVER_EN.md) |
| **[VPN e Internet](docs/VPN_INTERNET_ES.md)** | Guía de juego remoto con Tailscale, ZeroTier y WireGuard | [Español](docs/VPN_INTERNET_ES.md) · [English](docs/VPN_INTERNET_EN.md) |

---

## 🔐 Firma de Código (Code Signing)

Free code signing provided by [SignPath.io](https://signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

Los binarios oficiales de Windows se firman criptográficamente utilizando la SignPath Foundation para verificar su autenticidad, procedencia e integridad. Consulta nuestra [Política de Firma de Código](CODE_SIGNING_POLICY.md).

---

## 📄 Licencia

Este proyecto está bajo la licencia **GNU General Public License v3.0 (GPLv3)**.

> **SnakeUSBIP es 100% software libre y código abierto.** Eres libre de ejecutar, estudiar, compartir y modificar el software bajo los términos de la Licencia Pública General de GNU publicada por la Free Software Foundation.

Consulta el archivo [LICENSE](LICENSE) para ver el texto completo de la licencia.

## 🔗 Ecosistema SnakeUSBIP

| Componente | Plataforma / Rol | Descripción |
|---|---|---|
| **[SnakeUSBIP Cliente](https://github.com/oscarlosu-lab/SnakeUSBIP)** | 🖥️ Windows 10/11 (x64 / ARM64) | Conecta dispositivos USB remotos con drivers WHQL y motor WSK |
| **[SnakeUSBIP Servidor](https://github.com/oscarlosu-lab/SnakeUSBIP)** | 🌐 Windows 10/11 y 🍎 macOS | Servidor USB/IP 100% nativo en Windows (drivers VBoxUSB firmados) y servidor Swift IOUSBHost en macOS |
| **[SnakeUSBIP Android](https://github.com/oscarlosu-lab/SnakeUSBIP)** | 📱 Android y Android TV | Servidor USB/IP rootless, integración Sunshine y hápticos DualSense |
| **[ha-neat-scanner (Comunidad HACS)](https://github.com/skyu0221/ha-neat-scanner)** | 🏠 Home Assistant | Integración sin root para escáneres Neat ADF sobre USB/IP |
| **[Web Oficial](https://oscarlosu-lab.github.io/SnakeUSBIP/)** | 🌍 Portal Web | Guías interactivas, documentación y centro de descargas |
| **[Comunidad Reddit](https://www.reddit.com/r/UsbAnywhere/)** | 💬 r/UsbAnywhere | Soporte, debates, configuraciones de la comunidad y anuncios |
| **[Apoyar en Ko-fi](https://ko-fi.com/oscarlosu)** | ☕ Comunidad | Apoya el hosting, pruebas de hardware y desarrollo libre |

---

## ☕ Apoya el Proyecto

Si SnakeUSBIP te ha servido para tu simulador, streaming o taller maker sin cables por el suelo, considera [invitarnos a un café en Ko-fi](https://ko-fi.com/oscarlosu). Tu aportación apoya directamente los certificados de firma digital de drivers, nuevo hardware de prueba (SBCs, volantes, mandos) e infraestructura.

---


## 📸 Capturas Reales (v2.0.0)

| Cliente Windows (Oscuro) | Cliente Windows (Claro) |
|---|---|
| ![SnakeUSBIP v2.0.0 Windows Dark](docs/assets/captures/capture_01_mainwindow_dark.png) | ![SnakeUSBIP v2.0.0 Windows Light](docs/assets/captures/capture_04_mainwindow_light.png) |

| Emparejamiento mTLS 1.3 (Puerto 3243) | Cliente/Servidor Linux (Avalonia GUI) |
|---|---|
| ![SnakeUSBIP v2.0.0 mTLS Pairing](docs/assets/captures/capture_05_mtls_pairing.png) | ![SnakeUSBIP v2.0.0 Linux GUI](docs/assets/captures/capture_06_linux_gui.png) |

| Servidor Windows (Oscuro) | Servidor Windows (Claro) |
|---|---|
| ![SnakeUSBIP v2.0.0 Server Dark](docs/assets/captures/capture_07_server_dark.png) | ![SnakeUSBIP v2.0.0 Server Light](docs/assets/captures/capture_07_server_light.png) |

| Asistente SSH Linux / Raspberry Pi | Red VPN (Tailscale / ZeroTier) |
|---|---|
| ![SnakeUSBIP v2.0.0 SSH Setup](docs/assets/captures/capture_02_ssh_dialog.png) | ![SnakeUSBIP v2.0.0 VPN Peers](docs/assets/captures/capture_03_vpn_dialog.png) |

> **Novedades clave en v2.0.0**: Paridad 100 % con USBAnywhere v4.0.0 — emparejamiento mTLS 1.3/1.2, interfaz gráfica unificada para Linux (Avalonia), drivers nativos WHQL `usbip2_ude` y VBoxUSB 7.2.24, 15 idiomas y diagnóstico en 1 clic sin fugas.

## 🙏 Créditos

| Proyecto | Autor | Contribución |
|----------|-------|--------------|
| [usbip-win2](https://github.com/vadimgrn/usbip-win2) | **Vadim Grn** | Drivers de kernel USB/IP UDE firmados por Microsoft (WHQL) sin modificar (`usbip2_ude` / `usbip2_filter`). |
| **Comunidad y Testers** | **[@drowhunter](https://github.com/drowhunter)**, **[@Syntax-Read3r](https://github.com/Syntax-Read3r)**, **[@DaydreamerPP](https://github.com/DaydreamerPP)**, **[@wzb19880917](https://github.com/wzb19880917)**, **[@MoisQT](https://github.com/MoisQT)**, **[@chinalaunchkit](https://github.com/chinalaunchkit)**, **[@drxenonbloom](https://github.com/drxenonbloom)**, **[@zer0ish](https://github.com/zer0ish)**, **[@50P15](https://github.com/50P15)**, **[@C-Losch](https://github.com/C-Losch)**, **@MaestroLiendre**, **r/UsbAnywhere** | Inspiración de emparejamiento seguro mTLS (`#48`), inspiración de `device_filter.xml` USB persistente en Android, reporte de arranque de Windows Server (`#20`), corrección de persistencia Auto-Share ante `BIND`/`UNBIND` en Android (`#19`), revisión de traducción al chino simplificado `zh-CN` (`#35`), equipos multiusuario y puertos personalizados (`#44`/`#45`), favoritos VID:PID (`#41`), nombres OEM de mandos, mejoras de PR y validación en hardware real. |
| [OctoWrt](https://github.com/ihrapsa/OctoWrt) | **ihrapsa** | Guía original para OpenWrt en CrealityBox. Inspiración para soporte de dispositivos embebidos. |
| [OctoWrt Fork](https://github.com/shivajiva101/OctoWrt) | **ShivaJiva** | Mantenimiento activo de OctoWrt. Releases actualizados para CrealityBox. |
| [USB/IP](https://www.kernel.org/doc/html/latest/usb/usbip_protocol.html) | **Linux Kernel** | Protocolo original USB/IP |
| **SnakeUSBIP** | **SnakeFoxu (OscarLosu)** | GUI .NET 9 WPF, Auto-Setup SSH 1-Click, integración VPN, modos de latencia y documentación |
