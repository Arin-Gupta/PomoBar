; Build using ISCC /DPackageDir=<verified portable folder> /DReleaseDir=<output>.
#ifndef PackageDir
  #error PackageDir must identify a verified portable package
#endif
#ifndef ReleaseDir
  #error ReleaseDir must identify the output directory
#endif
[Setup]
AppId={{1D4625F8-B120-4591-B10C-60E54469DC61}
AppName=PomoBar
AppVersion=1.0.0
AppPublisher=Arin Gupta
AppPublisherURL=https://github.com/Arin-Gupta/PomoBar
DefaultDirName={localappdata}\Programs\PomoBar
DefaultGroupName=PomoBar
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.22000
AppMutex=Local\PomoBar.DesktopStrip.v1
CloseApplications=no
LicenseFile={#PackageDir}\LICENSE
OutputDir={#ReleaseDir}
OutputBaseFilename=PomoBar-1.0.0-win-x64-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\PomoBar.Wpf.exe
SetupLogging=yes

[Files]
Source: "{#PackageDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Tasks]
Name: desktopicon; Description: "Create a desktop shortcut"; Flags: unchecked

[Icons]
Name: "{group}\PomoBar"; Filename: "{app}\PomoBar.Wpf.exe"
Name: "{autodesktop}\PomoBar"; Filename: "{app}\PomoBar.Wpf.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\PomoBar.Wpf.exe"; Description: "Launch PomoBar"; Flags: nowait postinstall skipifsilent unchecked

[Code]
function InitializeUninstall(): Boolean;
begin
  Result := not CheckForMutexes('Local\PomoBar.DesktopStrip.v1');
  if not Result then
    MsgBox('Exit PomoBar from its tray menu before uninstalling.', mbInformation, MB_OK);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var Command: String;
begin
  if CurUninstallStep = usUninstall then
    if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'PomoBar', Command) then
      if CompareText(Command, ExpandConstant('"{app}\PomoBar.Wpf.exe"')) = 0 then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'PomoBar');
  { User preferences are intentionally preserved. }
end;
