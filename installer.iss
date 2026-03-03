; Inno Setup Script for Konsolidator Enterprise
#define AppName "Konsolidator Enterprise"
#define AppVersion "1.0.0"
#define AppPublisher "Konsolidator"
#define AppURL "https://github.com/konsolidator/konsolidator"
#define AppExeName "Konsolidator.Web.Api.exe"
#define AppCliName "Konsolidator.Cli.exe"

[Setup]
AppId={{8B3A2C1D-4E5F-6G7H-8I9J-0K1L2M3N4O5P}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}
AppUpdatesURL={#AppURL}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
LicenseFile=LICENSE.txt
OutputDir=publish\setup
OutputBaseFilename=Konsolidator_Enterprise_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{group}\Konsolidator CLI"; Filename: "{app}\{#AppCliName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function IsDotNetInstalled: Boolean;
begin
  // Check for any .NET Core/5+ shared host
  // This usually means at least one runtime or SDK is installed
  Result := RegKeyExists(HKEY_LOCAL_MACHINE, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedhost');
end;

function InitializeSetup: Boolean;
var
  ErrorCode: Integer;
begin
  Result := True;
  
  if not IsDotNetInstalled() then
  begin
    if MsgBox('Konsolidator Enterprise requires .NET Runtime (v9.0 or later recommended) which was not detected.' + #13#10#13#10 +
              'Would you like to visit the download page now?', mbConfirmation, MB_YESNO) = IDYES then
    begin
      ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet/9.0', '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
    end;
  end;
end;
