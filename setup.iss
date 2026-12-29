[Setup]
AppId=Bakrmurshid.Muattim
AppName=Muattim
AppVersion=1.2.0
AppPublisher=Bakr
AppPublisherURL=https://github.com/Bakrmurshid/Muattim
DefaultDirName={localappdata}\Programs\Muattim
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Muattim.exe
OutputDir=dist
OutputBaseFilename=Muattim-Setup
WizardStyle=modern
Compression=lzma2
MinVersion=10.0.15063
AppMutex=Local\Muattim.16c47
CloseApplications=no

[Files]
Source: "dist\Muattim.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"

[Icons]
Name: "{userprograms}\Muattim"; Filename: "{app}\Muattim.exe"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "Muattim"; ValueData: """{app}\Muattim.exe"" /login"; Flags: uninsdeletevalue; Check: ShouldStart

[Run]
Filename: "{app}\Muattim.exe"; Description: "Launch Muattim"; Flags: nowait postinstall skipifsilent

[Code]
function ShouldStart: Boolean;
begin
  Result := not RegValueExists(HKCU, 'Software\Muattim', 'First') or
    RegValueExists(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'Muattim');
end;
