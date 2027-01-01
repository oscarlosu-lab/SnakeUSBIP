; SnakeUSBIP Server Installer Script
; Inno Setup 6
; (c) 2025-2026 oscarlosu-lab - https://github.com/oscarlosu-lab/SnakeUSBIP

#define MyAppName "SnakeUSBIP Server"
#ifndef MyAppVersion
#define MyAppVersion "2.0.2"
#endif
#define MyAppPublisher "oscarlosu-lab"
#define MyAppURL "https://github.com/oscarlosu-lab/SnakeUSBIP"
#define MyAppExeName "SnakeUSBIP-Server.exe"
#ifndef SourceDir
#define SourceDir "Portable"
#endif

[Setup]
AppId={{B2C3D4E5-F6A7-8901-BCDE-F12345678901}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=LICENSE
OutputDir=..\
OutputBaseFilename=SnakeUSBIP-Server_Setup_v{#MyAppVersion}
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=force
CloseApplicationsFilter=*.exe,*.dll
SetupIconFile=icon.ico

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
spanish.StartupTask=Iniciar con Windows
spanish.AdditionalOptionsGroup=Opciones adicionales:
english.StartupTask=Start with Windows
english.AdditionalOptionsGroup=Additional options:

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "startupicon"; Description: "{cm:StartupTask}"; GroupDescription: "{cm:AdditionalOptionsGroup}"; Flags: unchecked

[Files]
; Main application
Source: "{#SourceDir}\SnakeUSBIP-Server.exe"; DestDir: "{app}"; Flags: ignoreversion

; Bundled USB ID database (offline vendor/product resolution)
Source: "{#SourceDir}\usb.ids"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "{#SourceDir}\usb.ids.extra"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

; Bundled signed VBoxUSB kernel drivers
Source: "{#SourceDir}\drivers\*"; DestDir: "{app}\drivers"; Flags: ignoreversion recursesubdirs createallsubdirs skipifsourcedoesntexist

; Documentation
Source: "{#SourceDir}\LICENSE"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "{#SourceDir}\README.md"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "{#SourceDir}\CHANGELOG.md"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
; Start with Windows (if selected)
Root: HKCU; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "{#MyAppName}"; ValueData: """{app}\{#MyAppExeName}"" --minimized"; Flags: uninsdeletevalue; Tasks: startupicon

[Run]
; Update signed kernel drivers only when missing, legacy, or hash-mismatched
Filename: "{app}\{#MyAppExeName}"; Parameters: "--ensure-vbox-drivers"; Flags: runhidden waituntilterminated
; Launch after install
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent runascurrentuser

[UninstallRun]
; Remove scheduled startup task and firewall rules on uninstall
Filename: "{sys}\schtasks.exe"; Parameters: "/delete /tn ""SnakeUSBIP Server"" /f"; Flags: runhidden; RunOnceId: "DelStartupTask"
Filename: "{sys}\netsh.exe"; Parameters: "advfirewall firewall delete rule name=""SnakeUSBIP Server (TCP 3240)"""; Flags: runhidden; RunOnceId: "DelFwTcp"
Filename: "{sys}\netsh.exe"; Parameters: "advfirewall firewall delete rule name=""SnakeUSBIP Discovery (UDP 3241)"""; Flags: runhidden; RunOnceId: "DelFwUdp"

[UninstallDelete]
; Clean up settings and logs on uninstall
Type: filesandordirs; Name: "{app}\logs"
Type: filesandordirs; Name: "{app}\data"
Type: files; Name: "{app}\settings.json"
Type: filesandordirs; Name: "{userappdata}\SnakeUSBIP-Server\logs"

[Code]
{ Closes the server before its files are removed. A normal close first, so it releases its devices and ports. }
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  ResultCode, I: Integer;
begin
  if (CurUninstallStep <> usUninstall) or not CheckForMutexes('Global\SnakeUSBIP_Server_SingleInstance_Mutex') then
    Exit;
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/IM {#MyAppExeName}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  for I := 1 to 20 do
  begin
    if not CheckForMutexes('Global\SnakeUSBIP_Server_SingleInstance_Mutex') then
      Break;
    Sleep(250);
  end;
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#MyAppExeName}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(500);
end;
