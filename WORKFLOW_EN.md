# 🛡️ SnakeUSBIP: Ecosystem Protection & Hardening Workflow

**🇬🇧 English** | [🇪🇸 Español](WORKFLOW.md)

This document details the security architecture, build hardening, and **$0 cost** continuous delivery pipelines implemented across the **SnakeUSBIP** monorepo.

---

## 1. Global Hardening (`Directory.Build.props`)

Applies hardened build policies to every .NET project in the solution when compiled in `Release` mode:

* **Mandatory `.pdb` symbol stripping**: `<DebugType>none</DebugType>` and `<DebugSymbols>false</DebugSymbols>` remove debug symbol files from the final output.
* **Deterministic builds**: `<Deterministic>true</Deterministic>` ensures identical binaries produce identical hashes regardless of machine or build timestamp.
* **Internal metadata suppression**: `<GenerateDocumentationFile>false</GenerateDocumentationFile>` avoids exposing internal structures and XML comments.
* **Partial dependency trimming**: `<TrimMode>partial</TrimMode>` strips unused code to shrink executable size and attack surface.

---

## 2. Protected Build Pipeline (`tools/build-protected-ecosystem.ps1`)

Automated PowerShell 7 script for generating hardened artifacts locally and in CI/CD:

1. **Native AOT Server & CLI**:
   * Compiles to pure x64 machine code using .NET 9 Native AOT (`/p:PublishAot=true`).
   * Eliminates the CLR runtime and readable CIL assembly, hardening against decompilers such as `dnSpy` or `ILSpy`.
2. **Hardened WPF Client**:
   * Unified `ReadyToRun` single-file packaging (`/p:PublishSingleFile=true`).
   * Automatic obfuscation of classes, methods, properties, and string literals via **Obfuscar** (MIT license).
3. **Zero-Cost Cryptographic Integrity**:
   * Deterministic `SHA256SUMS.txt` generation across all installers and archives.

---

## 3. GitHub Actions CI/CD Pipeline (`.github/workflows/`)

* **`ci.yml` (Cross-Platform Matrix)**:
  * **Windows**: Builds in .NET 9.0 and runs the full automated test suite on every push/PR.
  * **macOS**: Builds and tests the native Swift server for Apple Silicon and Intel (`SnakeUSBIP.Server.Mac`).
  * **Android**: Sets up JDK and builds/tests the mobile USB/IP server APK.
* **`release.yml` (Secure Release & Attestation)**:
  * Started manually with the version to build and creates a draft; the public tag (`v*`) is created when the draft is published, after testing its files.
  * Generates official **GitHub Artifact Attestations with Sigstore** provenance at zero cost.
  * Prepares the official release with public hashes and trademark notice.
* **`pages.yml` (Continuous Website Deployment)**:
  * Automatically publishes technical documentation and the landing page (`docs/`) to GitHub Pages.

---

## 4. Zero-Trust Security Verification (`tools/verify-protection.ps1`)

The project includes an automated audit script validating 4 gates before delivery:

```powershell
./tools/verify-protection.ps1
```

* **Gate 1**: Clean Release build (0 errors).
* **Gate 2**: 100% unit tests passing.
* **Gate 3**: Zero exposed `.pdb` files.
* **Gate 4**: Zero-Leak check (ensures no private paths or local credentials).
