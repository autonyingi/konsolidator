; Inno Setup Script for Konsolidator Enterprise
#define AppName "Konsolidator Enterprise"
#define AppVersion "1.0.0"
#define AppPublisher "Konsolidator"
#define AppExeName "Konsolidator.Web.Api.exe"

[Setup]
AppId={{8B3A2C1D-4E5F-6G7H-8I9J-0K1L2M3N4O5P}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
LicenseFile=E:\New folder (2)\LICENSE.txt
OutputDir=E:\New folder (2)\publish\setup
OutputBaseFilename=Konsolidator_Enterprise_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "E:\New folder (2)\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
