; ==============================================================================
; INNO SETUP SCRIPT FOR SUPERVMS PRO
; ==============================================================================
#define AppName "SuperVms Pro"
#define AppVersion "1.0.0"
#define AppPublisher "VMS Solutions"
#define AppExeName "Vms.Desktop.exe"
#define DistPath "..\\dist"

[Setup]
AppId={{D3D11-VMS-PRO-2026-B87W-OXI}}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
OutputDir={#DistPath}
OutputBaseFilename=SuperVms_Pro_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; 1. Desktop Client Files
Source: "{#DistPath}\Desktop\*"; DestDir: "{app}\Desktop"; Flags: ignoreversion recursesubdirs createallsubdirs
; 2. Bridge Service Files
Source: "{#DistPath}\Bridge\*"; DestDir: "{app}\Bridge"; Flags: ignoreversion recursesubdirs createallsubdirs
; 3. Documentation
Source: "{#DistPath}\README.md"; DestDir: "{app}"; Flags: isreadme

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\Desktop\{#AppExeName}"
Name: "{group}\Start TVT Bridge Service"; Filename: "{app}\Bridge\TvtBridge.exe"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\Desktop\{#AppExeName}"; Tasks: desktopicon

[Run]
; Option to start the application after setup
Filename: "{app}\Desktop\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
; Stop the bridge if it was running as a service
Filename: "{sys}\sc.exe"; Parameters: "stop TvtBridge"; Flags: runhidden
Filename: "{sys}\sc.exe"; Parameters: "delete TvtBridge"; Flags: runhidden

[Code]
// Helper to check for .NET 9 during install
function InitializeSetup(): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;
  // You could add .NET 9 Desktop Runtime check here
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
begin
  if CurStep = ssPostInstall then
  begin
    // Optional: Auto-register the bridge as a service during installation
    // Exec('sc.exe', 'create TvtBridge binPath= "' + ExpandConstant('{app}') + '\Bridge\TvtBridge.exe --environment Production" start= auto', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
    // Exec('sc.exe', 'description TvtBridge "SuperVms Pro - Core Bridge Service"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  end;
end;
