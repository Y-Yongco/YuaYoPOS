#ifndef LocalDbMajor
  #define LocalDbMajor "16"
#endif
[Setup]
AppId=YuaYoPOS.Standalone
AppName=YuaYoPOS
AppVersion=1.0.0
DefaultDirName={localappdata}\Programs\YuaYoPOS
DefaultGroupName=YuaYoPOS
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
MinVersion=10.0
OutputDir=Output
OutputBaseFilename=YuaYoPOS_Setup
Compression=lzma2
SolidCompression=no
WizardStyle=modern
UninstallDisplayIcon={app}\YuaYoPOS.exe
SetupLogging=yes
CloseApplications=yes
[Files]
Source: "Payload\SqlLocalDB.msi"; Flags: dontcopy
Source: "Payload\Yongco.bak"; Flags: dontcopy
Source: "Initialize-Database.ps1"; Flags: dontcopy
Source: "Staging\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\YuaYoPOS"; Filename: "{app}\YuaYoPOS.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\YuaYoPOS"; Filename: "{app}\YuaYoPOS.exe"; WorkingDir: "{app}"
[Run]
Filename: "{app}\YuaYoPOS.exe"; Description: "Launch YuaYoPOS"; Flags: postinstall nowait skipifsilent
[Code]
function InitializeSetup(): Boolean;
var Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
  if not Result then
    MsgBox('Install Microsoft .NET Framework 4.8 or later and run Setup again.', mbError, MB_OK);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var Code: Integer; Args: String;
begin
  if CurStep = ssPostInstall then begin
    WizardForm.StatusLabel.Caption := 'Preparing the local Yongco database. Please approve the LocalDB runtime installation if prompted.';
    ExtractTemporaryFile('SqlLocalDB.msi');
    ExtractTemporaryFile('Yongco.bak');
    ExtractTemporaryFile('Initialize-Database.ps1');
    Args := '-NoProfile -NonInteractive -ExecutionPolicy Bypass -File "' + ExpandConstant('{tmp}\Initialize-Database.ps1') + '" -BackupPath "' + ExpandConstant('{tmp}\Yongco.bak') + '" -MsiPath "' + ExpandConstant('{tmp}\SqlLocalDB.msi') + '" -LocalDbMajor {#LocalDbMajor}';
    if not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'), Args, '', SW_HIDE, ewWaitUntilTerminated, Code) then
      RaiseException('Could not start database setup.');
    if Code <> 0 then
      RaiseException('Database setup failed. See %LOCALAPPDATA%\YuaYoPOS\DatabaseSetup.log. Correct the issue and rerun Setup.');
  end;
end;
