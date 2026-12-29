# 🌐 SnakeUSBIP — La Alternativa Libre y Gratuita a VirtualHere para Windows

🌐 **Idioma / Language:** [English](README.md) | **Español**

**v2.0.0** | [🌍 Web Oficial](https://oscarlosu-lab.github.io/SnakeUSBIP/) | [📦 Releases y Descargas](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/latest) | [🌐 USBAnywhere (Producto Final)](https://github.com/oscarlosu-lab/USBAnywhere) | [💬 Comunidad Reddit](https://www.reddit.com/r/UsbAnywhere/) | [📖 Manual de Usuario](docs/USAGE_ES.md) | [🌐 Conexión VPN](docs/VPN_INTERNET_ES.md)

> [!IMPORTANT]
> **Aviso de Migración — Transición hacia [USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere):** `SnakeUSBIP` se está migrando a **[USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere)**. `SnakeUSBIP` es el repositorio donde se prueban e integran primero las mejoras antes de su validación final, mientras que **[USBAnywhere](https://github.com/oscarlosu-lab/USBAnywhere)** es el producto final recomendado.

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

| Característica | **SnakeUSBIP v2.0.0** | **VirtualHere** | **FlexiHub** | **USB Network Gate** |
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

## 🆕 Novedades en v2.0.0

- 🔍 **Detección Universal de 6 Capas (Nombre, `Rev` y Clase USB-IF)**: Resolución independiente del idioma de Windows mediante SetupAPI (`FriendlyName`, drivers `oem*.inf`, `iProduct` con fallback `&MI_xx`), registro Joystick OEM, base offline `usb.ids` + `usb.ids.extra` empaquetada en el servidor y códigos USB-IF `CompatibleIds` (`275/275` tests de servidor).
- 💡 **Iconos y `Rev` Precisos**: Extracción de `REV_xxxx` desde `HardwareIds`, corrección de controladoras RGB/LED para que no salgan como mandos, y detección exacta de teclados, micrófonos, cámaras y pantallas.

## 🆕 Novedades en v1.6.0

- 👥 **Multiusuario y Equipos Compartidos**: Apodos en servidor, modo estricto *Solo compartidos*, seguimiento de ocupante con ventana `CLAIM` de 15 s y flujo de solicitud de liberación en los 15 idiomas.
- 🔌 **Puerto TCP USB/IP Personalizado**: Corregida la propagación de puerto en `VhciNativeClient` y soporte configurable en Cliente/Servidor Windows y CLI Linux.
- 🛡️ **Endurecimiento TLS, macOS y Android**: Keep-alive (`20/5/3`), `AllowRenegotiation = false` y timeout TLS de 10 s; binario universal macOS (`arm64` + `x86_64`) con cuotas URB y cola acotada; Android `EAGAIN`, backpressure, `ReplyWriteQueue` y botón compacto *Desconectar* en `ServerTab`.
- 🐧 **Correcciones de Servidores y Linux**: Eliminadas entradas de servidores obsoletas, endurecida la enumeración USB en Linux y metadato Avahi `platform=linux`.

## 🆕 Novedades en v1.5.1

- 🛡️ **Guarda de Protocolo Cero-Alloc y Framing TCP Fragmentado**: Validación estricta de límites URB/payload (`UsbipWireGuard`), buffering de streams TCP fragmentados (`readFully` / `FragmentedStreamBuffer`) y acotación de `bInterval` High-Speed en Windows, macOS y Android.
- 🍎 **Paquete `.app` de macOS, LaunchAgent y Protección `EP0`**: Empaquetado de `SnakeUSBIP Server.app` con firma/notarización condicional Developer ID, LaunchAgent de usuario, reintento `EINTR` y `EndpointPauseCoordinator` protegiendo transferencias de control `EP0`.
- 🖥️ **Autoarranque y Notificaciones en Bandeja (15 Idiomas)**: Añadidos interruptores de **Iniciar con Windows** y **Notificaciones de escritorio** en la bandeja del sistema, traducidos a los 15 idiomas.

## 🆕 Novedades en v1.5.0

- 🩺 **Huella Hardware Anónima (Android y macOS)**: `AndroidDiagnosticsExporter` y `DiagnosticsExporter` de macOS ahora incluyen `hardware_fingerprint.json` en los paquetes de diagnóstico sin exponer IPs, hostnames, rutas ni números de serie.
- 🐧 **Empaquetado Linux Client en Releases**: El pipeline de release ahora compila y publica los paquetes `.tar.gz` y `.deb` de `SnakeUSBIP.Linux` junto al servidor Linux.
- 🔄 **Actualización de Dependencias y Toolchain**: Actualizados `Microsoft.Extensions.*` y `System.Management` a `10.0.16`, Gradle Wrapper a `9.9.4` y `gradle/actions/setup-gradle` v6.

## 🆕 Novedades en v1.4.9

- 🌐 **Interfaz en 15 Idiomas y Soporte RTL**: Autodetección del idioma del sistema con botón rápido **Inglés ↔ Sistema** en español, inglés, chino simplificado, japonés, coreano, alemán, francés, portugués, hindi, árabe (RTL con orden correcto de corchetes), ruso, italiano, indonesio, turco y polaco.
- 🔄 **Favoritos y Reconexión por `VID:PID`**: Los favoritos y la reconexión automática remapean el `BusID` remoto cuando cambia en Android o hubs USB (`Coincidir por VID:PID` en el menú contextual).
- 🏷️ **Mejor Identificación USB (`usb.ids.extra` + Fallback por Descriptores)**: Base extendida de IDs USB y respaldo con las cadenas del propio descriptor si el `VID:PID` no figura en `usb.ids`.
- 🛡️ **Compatibilidad .NET 9 y Android**: Alineación de paquetes `.NET 9` (`Microsoft.Extensions.* 10.0.5`, `System.Management 9.0.0`), cumplimiento lint Android (`RECEIVER_NOT_EXPORTED`) y web/guía de láser e impresión 3D rediseñada.

## 🆕 Novedades en v1.4.8

- 🔌 **Destinos CLI más inteligentes para Moonlight / Sunshine / Apollo (`CliTargetResolver`)**: `--connect` / `--attach` aceptan ahora IP, **hostname / mDNS** (`usbip-host.local`), nombre de servidor guardado o **dirección MAC** (resuelta por la tabla ARP local), y BusID **o `VID:PID`** (`045e:02fe`), resolviendo automáticamente el BusID remoto activo. `--disconnect-all` desconecta todo para comandos *Undo* limpios al cerrar el stream.
- 🖱️ **Corrección de desconexión con clic derecho (`ConnectedDeviceMatcher`)**: La lista principal empareja correctamente los puertos conectados al desconectar desde el menú contextual.
- 🐧 **Mantenimiento del servidor Linux (`snakeusbip-ctl update`)**: Nuevo actualizador en un comando; el instalador ya no hace actualizaciones parciales en Arch/Manjaro (`pacman -Syu`), la unidad systemd se recupera limpiamente al reiniciar y los Steam Controller / dongles Valve (`28de`) se liberan de `hid-steam` antes del bind.
- 🍎 **Robustez del transporte `IOUSBHost` en macOS**: `TCP_NODELAY` en los sockets USB/IP para menor latencia de entrada, guarda de excepciones Objective-C (`MacObjCGuard`) para que una excepción de IOKit no tumbe el daemon, y gestión de inactividad basada en keepalive que libera el hardware capturado cuando el cliente desaparece de verdad.
- 🩺 **Diagnóstico HID / UVC visible (`ServerTab`, `UsbDeviceDiagnostics`)**: Cada dispositivo muestra el estado del permiso USB Host, `VID:PID`, el desglose de clases de interfaz y las limitaciones sin root en lenguaje claro, con un botón **Copiar diagnóstico** para reportar fallos.
- 📶 **TCP keepAlive en los sockets USB/IP**: Los clientes Wi-Fi caídos se detectan y sus dispositivos se liberan en lugar de quedarse capturados.
- 🔥 **Guía para grabadoras láser e impresoras 3D**: Nuevo tutorial LightBurn / GRBL / OctoPrint (`docs/laser-3d-printing.html`, EN/ES) y manifiesto de empaquetado para Scoop.
- 🔒 **Seguridad y CI**: Resueltos avisos de CodeQL / Scorecard y corregidos los jobs de CI de Swift macOS y Android JDK 21.

## 🆕 Novedades en v1.4.7

- ⚡ **Motor Nativo `usbfs` sin Root para Isochronous y `CLEAR_HALT` (Android)**: Streaming isócrono real (Audio USB / UVC) y `USBDEVFS_CLEAR_HALT` sin root (4 ABIs + alineación 16 KB), resiliencia `DisconnectOnDeviceGone` y *fallback* automático en Java.
- 🧠 **Dispositivos Recordados, Filtro de Hubs y Endurecimiento de Protocolo (Android)**: Persiste preferencias `VID:PID:serial`, filtra hubs USB puros, rechaza `seqNum` duplicados / framing ISO inválido y evita recrear `MainActivity` (`singleTask` + `configChanges`).
- 🩺 **Exportación de Logs de Diagnóstico en 1 Clic (v1.4.5+)**: Botón **`🩺 Exportar log`** / `export-logs` unificado en Cliente y Servidor Windows, macOS, Android y CLI Linux.

## 🆕 Novedades en v1.4.4

- ⚡ **Arranque Instantáneo (`asInvoker`) y Elevación Bajo Demanda en Servidor**: El Servidor Windows abre al instante como usuario estándar y solo eleva permisos cuando hace falta (`usbipd`, lote único `netsh -f` o MSI), con badge interactivo `USUARIO`/`ADMIN`.
- ⌨️ **Fix Automático Logitech Unifying / K400 (`LogitechUnifyingQuirk`)**: Saca automáticamente a los receptores Logitech Unifying (`046d:c52b`, `046d:c532`) del modo Linux `hid-logitech-dj` al modo HID estándar de Windows tras conectar o reconectar (acotado al bus VHCI).
- 🎮 **Nombres OEM de Simuladores y Detección del Driver Portable**: Resuelve nombres reales de volantes/pedales/HOTAS desde el registro Joystick OEM, añade iconos SimRacing/Flight-Sim y comprueba `HKLM\SOFTWARE\usbipd-win\Devices`.
- 🙏 **Créditos**: Gracias al **[post en r/UsbAnywhere sobre el K400](https://www.reddit.com/r/UsbAnywhere/comments/1y9ctvj/fix_for_logitech_k400_connecting_but_not_working/)** y a **[@drowhunter](https://github.com/drowhunter)**!

## 🆕 Novedades en v1.4.2

- 🌐 **Localización EN/ES Completa (`#27`)**: Corregida la clave duplicada `btn_pair`, localizados `PairServerDialog` y los logs en tiempo de ejecución, y añadidos `[CustomMessages]` a los instaladores Windows de Cliente y Servidor.
- 🔍 **Escaneo de Subred CIDR Real (`#28`)**: Usa la máscara real `IPv4Mask` (`/22`, `/23`, `/25`, etc.) para enumerar hosts y probes UDP al broadcast real en lugar de asumir `/24`.
- 🏷️ **Versión Dinámica Unificada**: Muestra la versión real del ensamblado en Cliente, Servidor, macOS y Android.

## 🆕 Novedades en v1.4.0
- 🔐 **Emparejamiento 6 dígitos / `UA2:` y Túnel TLS 1.3 con Certificate Pinning** - UI y CLI unificados (`PairServerDialog`, `WanMeshCard`, `snakeusbip-ctl pair`), `BindAddress` y puente TLS automático.
- 🎬 **Handoff Multi-Streaming y Aislamiento Multi-Sesión** - Soporte para **Sunshine, Apollo, Vibeshine, Vibepollo, Parsec y Steam Remote Play**, modos por dispositivo y propiedad de sesión WTS.
- 🧩 **API REST Local, Servidor MCP y macOS `IOUSBHost`** - API loopback (`127.0.0.1:13241`), `snakeusbip-mcp.py`, `SnakeUSBIP.Server.Mac` con `IOUSBHost` + micro `AVAudioEngine`, Smart Favorites `[Rev:XXXX]` y dual-ABI `0.9.8.2`.

## 🆕 Novedades en v1.3.0

- 📌 **Persistencia en Kernel al Arrancar y Control de Reintentos (`VhciNativeClient.cs`)** - Persiste dispositivos USB en `usbip2_ude` entre reinicios de Windows y detén reintentos activos desde el menú contextual.
- 🏷️ **Números de Serie USB Personalizados y Puertos del Hub Virtual (`KernelConfigService.cs`)** - Asigna un `Serial` persistente por dispositivo y ajusta la capacidad USB 2.0 / USB 3.0 del hub virtual (`30` / `30` por defecto).
- 🩺 **Paquete de Diagnóstico en 1 Clic (`KernelDiagnosticsService.cs`)** - Exporta un archivo `.zip` con el estado del driver, puertos VHCI importados, configuración del hub y logs.
- 🔒 **Endurecimiento de Control y Android (`snakeusbip-ctl`, `ControlServer.swift`, `SunshineHandoffServer.kt`)** - Lista blanca `allowed_ips` y token HMAC `control_token` opcionales en TCP `3241`, avisos `uas` en SSDs externos y autenticación opcional por token en webhook Sunshine (`3242`).

## 🆕 Novedades en v1.2.0 (Suite Multiplataforma SnakeUSBIP)

- ⚡ **IOCTL Directo al Kernel VHCI y Eventos Push en Tiempo Real (`VhciNativeClient.cs`)** - Comunicación nativa por `DeviceIoControl` y lectura asíncrona `ReadFile` contra `usbip2_ude` (eliminando subprocesos `usbip.exe`, regex y hashes SHA-256 repetidos, con fallback automático a CLI y ajuste de icono en bandeja Windows 11).
- ⌨️ **Atajo Global (`Ctrl+Alt+D`) y Control CLI Headless** - Libera al instante todos los USB remotos desde el atajo configurable, el menú de bandeja `Desconectar todo` o la línea de comandos (`--disconnect-all`, `--disconnect <puerto>`, `--quit`).
- 🐧 **Modo Cliente Universal para Linux (`snakeusbip-ctl` v1.2.0)** - Soporte completo como cliente en Linux (SteamOS, Bazzite, Ubuntu, Debian, Mint, Arch, Fedora) mediante `vhci_hcd` con **On-Demand Dynamic Binding (`TCP 3241` `LIST`/`BIND`/`UNBIND`)** automático (`scan`, `remote`, `connect`, `disconnect`, `ports` + opciones `[9]` / `[0]` en el Dashboard interactivo).
- ⌨️ **Fix de Enumeración HID, Cadenas String e Intervalo en Android (`UrbSession.kt`)** - Deducción exacta de velocidad (`USB_SPEED_LOW`/`FULL`/`HIGH`), limpieza de `URB_SHORT_NOT_OK`, respaldo `rawDescriptors` (`0x01`/`0x02`/`0x03`/`0x21`), saneado de `bInterval == 0`, síntesis `0x22` HID y tolerancia ante stalls de `SET_IDLE`/`SET_PROTOCOL` para clientes Windows UDE.
- 📺 **Navegación D-Pad y Gamepad en Android TV / Nvidia Shield (`TvFocus.kt`)** - Control completo con mando a distancia o gamepad en todas las pestañas, interruptores y tarjetas de dispositivos.
- 🎮 **Desautorización de Interfaces de Audio DualSense y Diagnóstico `dwc_otg`** - Regla `udev` por clase (`ENV{DEVTYPE}=="usb_interface", ATTRS{idVendor}=="054c", ATTR{bInterfaceClass}=="01", ATTR{authorized}="0"`) compatible con todas las revisiones de firmware de DualSense (`0ce6`/`0df2`).
- ⚡ **Auto-Instalador SSH y Plug & Play en 1-Click** - Convierte cualquier Raspberry Pi, Debian o Ubuntu en un servidor USB/IP con exportación dinámica bajo demanda.
- 🏎️ **Selector Interactivo de Modos de Rendimiento (`⚡ Modo: Zero-Copy` / `🏎️ Modo: Low-Latency`)** - Alterna en vivo desde la barra de estado entre `zero-copy` y `low-latency` (callbacks WSK en kernel).
- 🛡️ **Drivers Certificados WHQL** - Controladores oficiales firmados por Microsoft para Windows 10/11 x64 compatibles con Aislamiento de Núcleo (Core Isolation / HVCI).
- 📦 **Modo Portable e Instalador Híbrido** - Las versiones ZIP guardan la configuración localmente; el instalador Inno Setup usa `%AppData%\SnakeUSBIP` e inicia silenciosamente en bandeja (`--minimized`).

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
1. Descarga desde [SnakeUSBIP Releases (v2.0.0)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v2.0.0):
   - **Windows x64 (Cliente + Servidor Portable)**: `SnakeUSBIP_v2.0.0_Portable_win-x64.zip`
2. Extrae el ZIP en cualquier carpeta
3. Ejecuta `SnakeUSBIP.exe` como Administrador
4. ¡Listo!

### Opción 2: Instalador (x64 Recomendado)
1. Descarga `SnakeUSBIP_Setup_v2.0.0.exe` (Cliente) o `SnakeUSBIP-Server_Setup_v2.0.0.exe` (Servidor) desde [SnakeUSBIP Releases (v2.0.0)](https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v2.0.0)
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
sudo snakeusbip-ctl remote 192.168.1.50   # Listar dispositivos USB remotos (exportados + On-Demand)
sudo snakeusbip-ctl connect 192.168.1.50 1-1.4   # Vincular dinámicamente y conectar el USB remoto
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

## 🙏 Créditos

| Proyecto | Autor | Contribución |
|----------|-------|--------------|
| [usbip-win2](https://github.com/vadimgrn/usbip-win2) | **Vadim Grn** | Drivers de kernel USB/IP UDE firmados por Microsoft (WHQL) sin modificar (`usbip2_ude` / `usbip2_filter`). |
| **Comunidad y Testers** | **[@drowhunter](https://github.com/drowhunter)**, **[@Syntax-Read3r](https://github.com/Syntax-Read3r)**, **[@DaydreamerPP](https://github.com/DaydreamerPP)**, **[@drxenonbloom](https://github.com/drxenonbloom)**, **[@zer0ish](https://github.com/zer0ish)**, **[@50P15](https://github.com/50P15)**, **[@C-Losch](https://github.com/C-Losch)**, **@MaestroLiendre**, **r/UsbAnywhere** | Inspiración de emparejamiento seguro mTLS (`#48`), inspiración de `device_filter.xml` USB persistente en Android, equipos multiusuario y puertos personalizados (`#44`/`#45`), favoritos VID:PID (`#41`), nombres OEM de mandos, mejoras de PR y validación en hardware real. |
| [OctoWrt](https://github.com/ihrapsa/OctoWrt) | **ihrapsa** | Guía original para OpenWrt en CrealityBox. Inspiración para soporte de dispositivos embebidos. |
| [OctoWrt Fork](https://github.com/shivajiva101/OctoWrt) | **ShivaJiva** | Mantenimiento activo de OctoWrt. Releases actualizados para CrealityBox. |
| [USB/IP](https://www.kernel.org/doc/html/latest/usb/usbip_protocol.html) | **Linux Kernel** | Protocolo original USB/IP |
| **SnakeUSBIP** | **SnakeFoxu (OscarLosu)** | GUI .NET 9 WPF, Auto-Setup SSH 1-Click, integración VPN, modos de latencia y documentación |
