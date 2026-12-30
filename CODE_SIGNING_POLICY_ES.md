# Política de Firma de Código (Code Signing)

[🇬🇧 English](CODE_SIGNING_POLICY.md) | **🇪🇸 Español**

Este documento describe la política de firma de código de **SnakeUSBIP**, especificando cómo se compilan, firman y verifican criptográficamente los binarios oficiales de cada release.

## Agradecimiento a SignPath Foundation
* **Firma de código gratuita proporcionada por [SignPath.io](https://signpath.io/)**
* **Certificado emitido por [SignPath Foundation](https://signpath.org/)**

Los binarios oficiales para Windows se firman mediante el servicio de firma de código de código abierto de SignPath Foundation. Las claves privadas se gestionan de forma segura en el módulo de seguridad hardware (HSM) en la nube de SignPath, garantizando que nunca queden expuestas y que las firmas estén regidas por políticas automatizadas de CI/CD.

---

## Alcance y artefactos firmados
Esta política se aplica a los artefactos oficiales de producción distribuidos mediante GitHub Releases y canales oficiales de descarga:

| Patrón del artefacto | Formato | Plataforma destino | Descripción |
|---|---|---|---|
| `SnakeUSBIP_Setup_v*.exe` | Instalador Inno Setup | Windows x64 | Instalador de escritorio del cliente SnakeUSBIP |
| `SnakeUSBIP.exe` | Ejecutable PE32+ | Windows x64 / ARM64 | Binario independiente del cliente |
| `SnakeUSBIP-Server_Setup_v*.exe` | Instalador Inno Setup | Windows x64 | Instalador de escritorio de SnakeUSBIP Server |
| `SnakeUSBIP-Server.exe` | Ejecutable PE32+ | Windows x64 | Binario independiente del servidor |

---

## Roles del equipo y gobernanza de seguridad
* **Propietario del proyecto y responsable de lanzamientos**:
  * Oscar Losu ([@oscarlosu-lab](https://github.com/oscarlosu-lab))
* **Seguridad de cuentas y autenticación multifactor (MFA)**:
  * Todos los mantenedores con permisos de commit, release o administración tienen activada estrictamente la autenticación multifactor (MFA/2FA) en GitHub.

---

## Procedencia de compilación y lanzamientos
1. **Transparencia del código fuente**: Todo el código se desarrolla en abierto en repositorios públicos bajo la licencia **GNU General Public License v3.0 (GPL-3.0)**.
2. **Compilaciones automatizadas de confianza**: Los binarios se compilan exclusivamente mediante GitHub Actions (`.github/workflows/release.yml`).
3. **Reproducibilidad y trazabilidad**: Cada binario firmado es trazable directamente a un commit y etiqueta de release (`v*`).
4. **Verificación de integridad binaria**: Los artefactos se verifican mediante hashes SHA-256 (`SHA256SUMS.txt`).

---

## Declaración de privacidad
*Este programa no transferirá ninguna información a otros sistemas en red salvo que el usuario o la persona que lo instala u opera lo solicite explícitamente.*

---

## Verificación
1. Haz clic derecho sobre el archivo `.exe` y selecciona **Propiedades**.
2. Ve a la pestaña **Firmas digitales**.
3. Selecciona la firma y haz clic en **Detalles**.
4. Confirma que la firma es válida y cuenta con sello de tiempo RFC 3161 oficial.
