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
function IsDotNet9Installed: Boolean;
var
  InstalledVersion: String;
begin
  // Check for .NET 9.0 Desktop Runtime in Registry
  // This is the standard path for .NET Core / 5+ runtimes
  Result := RegQueryStringValue(HKEY_LOCAL_MACHINE, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedhost', 'Version', InstalledVersion);
  if Result then
  begin
    // Check if the version starts with '9.'
    Result := Pos('9.', InstalledVersion) = 1;
  end;
end;

function InitializeSetup: Boolean;
var
  ErrorCode: Integer;
begin
  Result := True;
  
  if not IsDotNet9Installed() then
  begin
    if MsgBox('Konsolidator Enterprise requires .NET 9.0 Runtime which was not detected.' + #13#10#13#10 +
              'Would you like to visit the download page now?', mbConfirmation, MB_YESNO) = IDYES then
    begin
      ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet/9.0', '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
    end;
  end;
end;
