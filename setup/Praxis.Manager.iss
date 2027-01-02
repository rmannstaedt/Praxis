#ifndef Payload
  #error Use the PackageManager MSBuild target
#endif
#if ManagerVersion == "1.9.10" || ManagerVersion == "1.9.11" || ManagerVersion == "1.10.0"
  #ifndef LegacyRepair
    #error This Praxis upgrade requires the standalone legacy permission repair utility
  #endif
#endif
#define DisplayName "Praxis by Mannstaedt"
#define DesktopShortcutComment "Praxis Manager desktop shortcut installed by Setup"
#define IconSource "..\src\Praxis.Manager\Assets\Praxis.ico"
; A distinct icon path keeps Explorer from reusing the old green application icon on upgrades.
#define ShortcutIcon "Praxis-ElectricBlue.ico"
#define UserManual "Praxis User Manual.pdf"
#define AdministratorGuide "Praxis Administrator Guide.pdf"
#define PreviousUserManual "Praxis-User-Manual.pdf"
#define PreviousAdministratorGuide "Praxis-Administrators-Guide.pdf"

[Setup]
AppName={#DisplayName}
AppPublisher=Ruben Mannstaedt
AppVersion={#ManagerVersion}
VersionInfoVersion={#ManagerVersion}.0
LicenseFile={#Payload}\LICENSE
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
DisableProgramGroupPage=yes
DisableDirPage=yes
UsePreviousGroup=no
UsePreviousLanguage=no
AllowNoIcons=no
CloseApplications=no
RestartApplications=no
UninstallDisplayIcon={app}\{#ShortcutIcon}
SetupIconFile={#IconSource}
UninstallDisplayName={#DisplayName}
UninstallLogMode=append
SetupLogging=yes
Compression=lzma2
SolidCompression=yes
#ifdef IsolatedTrial
  #define Destination "{src}\Trial profile\Programs\Praxis Manager"
  #define Shortcut "{src}\Trial profile\Start Menu\Praxis Manager"
  #define DesktopShortcut "{src}\Trial profile\Desktop\Praxis Manager"
  #define LaunchParameters "--temporary-session"
AppId=Praxis.Manager.IsolatedTrial
VersionInfoDescription=Praxis Manager isolated trial
CreateUninstallRegKey=no
UsePreviousAppDir=no
OutputBaseFilename=Trial-PraxisManager-{#ManagerVersion}-x64
#else
  #define Destination "{localappdata}\Programs\Praxis Manager"
  #define Shortcut "{userprograms}\Praxis Manager"
  #define DesktopShortcut "{userdesktop}\Praxis Manager"
  #define LaunchParameters ""
AppId=Praxis.Manager
UsePreviousAppDir=yes
OutputBaseFilename=PraxisManager-{#ManagerVersion}-x64
#endif
DefaultDirName={#Destination}

[Messages]
FinishedLabel=Setup has installed {#DisplayName}. You can open it from the Start menu.

[Tasks]
Name: desktopicon; Description: "Create a &desktop shortcut"; Flags: unchecked

[Files]
Source: "{#Payload}\Praxis.Manager.exe"; DestDir: "{app}"; Flags: ignoreversion
#ifdef LegacyRepair
Source: "{#LegacyRepair}\Praxis.LegacyPermissionRepair.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall
#endif
Source: "{#IconSource}"; DestDir: "{app}"; DestName: "{#ShortcutIcon}"; Flags: ignoreversion
Source: "{#Payload}\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\YamlDotNet-LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\{#UserManual}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\{#AdministratorGuide}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\frameworks\{#FrameworkVersion}\*"; DestDir: "{app}\frameworks\{#FrameworkVersion}"; Flags: recursesubdirs onlyifdoesntexist uninsneveruninstall
Source: "Manager.install"; DestDir: "{app}"; Flags: ignoreversion
Source: "DesktopShortcut.install"; DestDir: "{app}"; Tasks: desktopicon; Flags: ignoreversion

[Icons]
Name: "{#Shortcut}"; Filename: "{app}\Praxis.Manager.exe"; WorkingDir: "{app}"; Parameters: "{#LaunchParameters}"; IconFilename: "{app}\{#ShortcutIcon}"; Flags: uninsneveruninstall
Name: "{#DesktopShortcut}"; Filename: "{app}\Praxis.Manager.exe"; WorkingDir: "{app}"; Parameters: "{#LaunchParameters}"; IconFilename: "{app}\{#ShortcutIcon}"; Comment: "{#DesktopShortcutComment}"; Tasks: desktopicon; Flags: uninsneveruninstall

[Run]
Filename: "{app}\Praxis.Manager.exe"; Parameters: "{#LaunchParameters}"; WorkingDir: "{app}"; Description: "Launch {#DisplayName}"; Flags: postinstall nowait skipifsilent unchecked
Filename: "{app}\{#UserManual}"; Description: "Open the user manual (PDF)"; Flags: postinstall shellexec skipifsilent unchecked

[Code]
function DesktopAvailable: Boolean;
var
  Location, Shared, Patch: String;
  Candidate: TFindRec;
begin
  Result := False;
  if not RegQueryStringValue(HKLM32, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64', 'InstallLocation', Location) then
    Location := ExpandConstant('{commonpf64}\dotnet');
  Shared := AddBackslash(Location) + 'shared\Microsoft.WindowsDesktop.App\';
  if FindFirst(Shared + '10.0.*', Candidate) then
  try
    repeat
      Patch := Copy(Candidate.Name, 6, Length(Candidate.Name));
      if (StrToIntDef(Patch, -1) >= 0) and FileExists(Shared + Candidate.Name + '\PresentationFramework.dll') then
      begin
        Result := True;
        Exit;
      end;
    until not FindNext(Candidate);
  finally
    FindClose(Candidate);
  end;
end;

function AttributesOf(Path: String): LongWord;
  external 'GetFileAttributesW@kernel32.dll stdcall';

function IsLink(Path: String): Boolean;
var
  Flags: LongWord;
begin
  Flags := AttributesOf(Path);
  Result := (Flags <> $FFFFFFFF) and ((Flags and $400) <> 0);
end;

function IsManagerDir(Path: String): Boolean;
var
  Marker: AnsiString;
begin
  Path := AddBackslash(Path);
  Result := FileExists(Path + 'unins000.dat') and
    LoadStringFromFile(Path + 'Manager.install', Marker) and
    (Trim(String(Marker)) = 'Praxis Manager | a5eeacd3-c897-4e4a-9b46-c067f56f589f | 1') and
    not IsLink(Path + 'Praxis.Manager.exe') and not IsLink(Path + 'LICENSE') and
    not IsLink(Path + '{#ShortcutIcon}') and not DirExists(Path + '{#ShortcutIcon}') and
    not IsLink(Path + 'YamlDotNet-LICENSE.txt') and not IsLink(Path + 'Manager.install') and
    not IsLink(Path + '{#UserManual}') and not DirExists(Path + '{#UserManual}') and
    not IsLink(Path + '{#AdministratorGuide}') and not DirExists(Path + '{#AdministratorGuide}') and
    not IsLink(Path + '{#PreviousUserManual}') and not IsLink(Path + '{#PreviousAdministratorGuide}') and
    not IsLink(Path + 'DesktopShortcut.install') and
    not IsLink(Path + 'unins000.exe') and not IsLink(Path + 'unins000.dat');
end;

function ContainsOnlyFrameworks(Path: String): Boolean;
var
  Entry: TFindRec;
begin
  Result := False;
  if IsLink(AddBackslash(Path) + 'frameworks') or not DirExists(AddBackslash(Path) + 'frameworks') then Exit;
  if not FindFirst(AddBackslash(Path) + '*', Entry) then Exit;
  try
    repeat
      if (Entry.Name <> '.') and (Entry.Name <> '..') and (CompareText(Entry.Name, 'frameworks') <> 0) then Exit;
    until not FindNext(Entry);
    Result := True;
  finally
    FindClose(Entry);
  end;
end;

function InspectShortcut(Path, Target: String; Desktop: Boolean; var Owned: Boolean): Boolean;
var
  Shell, Link: Variant;
  Destination: String;
begin
  Owned := False;
  Result := False;
  try
    Shell := CreateOleObject('WScript.Shell');
    Link := Shell.CreateShortcut(Path);
    Destination := Link.TargetPath;
    if Trim(Destination) = '' then Exit;
    Owned := CompareText(Destination, AddBackslash(Target) + 'Praxis.Manager.exe') = 0;
    if Owned and Desktop then
      Owned := (String(Link.Description) = '{#DesktopShortcutComment}') and
        (String(Link.Arguments) = '{#LaunchParameters}') and
        (CompareText(AddBackslash(String(Link.WorkingDirectory)), AddBackslash(Target)) = 0);
    Result := True;
  except
    Result := False;
  end;
end;

function InstalledLink: String;
begin
#ifdef IsolatedTrial
  Result := ExtractFileDir(ExtractFileDir(ExpandConstant('{app}'))) + '\Start Menu\Praxis Manager.lnk';
#else
  Result := ExpandConstant('{#Shortcut}.lnk');
#endif
end;

function InstalledDesktopLink: String;
begin
#ifdef IsolatedTrial
  Result := ExtractFileDir(ExtractFileDir(ExpandConstant('{app}'))) + '\Desktop\Praxis Manager.lnk';
#else
  Result := ExpandConstant('{#DesktopShortcut}.lnk');
#endif
end;

function OpenForRemoval(Path: String; Access, Share: LongWord; Security: THandle;
  Disposition, Flags: LongWord; Template: THandle): THandle;
  external 'CreateFileW@kernel32.dll stdcall';
function CloseRemovalHandle(Handle: THandle): Boolean;
  external 'CloseHandle@kernel32.dll stdcall';

const
  StartShortcutGuard = 0;
  DesktopShortcutGuard = 5;
  ShortcutIconGuard = 8;
  DesktopRecordGuard = 9;
  PreviousUserManualGuard = 10;
  PreviousAdministratorGuideGuard = 11;
  FirstFrameworkGuard = PreviousAdministratorGuideGuard + 1;
  LastRemovalGuard = FirstFrameworkGuard + {#FrameworkFileCount} - 1;

var
  RemovalGuards: array[0..LastRemovalGuard] of THandle;
  OwnedShortcut, OwnedDesktopShortcut, RemoveFramework: Boolean;

function ReserveForRemoval(Index: Integer; Path: String): Boolean;
begin
  Result := True;
  if not FileExists(Path) then Exit;
  Result := False;
  if IsLink(Path) or ((AttributesOf(Path) and 1) <> 0) then Exit;
  { Reserve both read and delete access through confirmation. A sharing
    violation must never be mistaken for an unrelated shortcut. }
  RemovalGuards[Index] := OpenForRemoval(Path, $80010000, 0, 0, 3, 0, 0);
  Result := RemovalGuards[Index] <> THandle(-1);
end;

procedure ReleaseGuards;
var
  Index: Integer;
begin
  for Index := 0 to LastRemovalGuard do begin
    if (RemovalGuards[Index] <> 0) and (RemovalGuards[Index] <> THandle(-1)) then
      CloseRemovalHandle(RemovalGuards[Index]);
    RemovalGuards[Index] := 0;
  end;
end;

{ Check destination types before setup adds missing files. Removal requires the original bytes. }
function InstalledFrameworkFileIsSafe(Root, Name, Hash: String; Reserve: Boolean;
  var Slot, Remaining: Integer): Boolean;
var
  Path, Parent: String;
begin
  Result := False;
  Path := AddBackslash(Root) + Name;
  Parent := ExtractFileDir(Path);
  while CompareText(Parent, Root) <> 0 do begin
    if IsLink(Parent) or FileExists(Parent) then Exit;
    Parent := ExtractFileDir(Parent);
  end;
  if IsLink(Path) or DirExists(Path) then Exit;
  if Reserve and FileExists(Path) then begin
    try
      if CompareText(GetSHA256OfFile(Path), Hash) <> 0 then Exit;
    except
      Exit;
    end;
    if not ReserveForRemoval(Slot, Path) then Exit;
    Remaining := Remaining + 1;
  end;
  Slot := Slot + 1;
  Result := True;
end;

function CountFrameworkFiles(Folder: String; var Count: Integer): Boolean;
var
  Entry: TFindRec;
  Path: String;
begin
  Result := False;
  if FindFirst(AddBackslash(Folder) + '*', Entry) then
    try
      repeat
        if (Entry.Name <> '.') and (Entry.Name <> '..') then begin
          Path := AddBackslash(Folder) + Entry.Name;
          if IsLink(Path) then Exit;
          if (Entry.Attributes and $10) <> 0 then begin
            if not CountFrameworkFiles(Path, Count) then Exit;
          end
          else Count := Count - 1;
          if Count < 0 then Exit;
        end;
      until not FindNext(Entry);
    finally
      FindClose(Entry);
    end;
  Result := True;
end;

function InstalledFrameworkIsSafe(Target: String; Reserve: Boolean): Boolean;
var
  Parent, Root: String;
  Slot, Remaining: Integer;
begin
  Result := False;
  Parent := AddBackslash(Target) + 'frameworks';
  Root := AddBackslash(Parent) + '{#FrameworkVersion}';
  if IsLink(Target) or IsLink(Parent) or FileExists(Parent) or IsLink(Root) or FileExists(Root) then Exit;
  if not DirExists(Root) then begin
    Result := True;
    Exit;
  end;
  Slot := FirstFrameworkGuard;
  Remaining := 0;
#include FrameworkChecks
  Result := not Reserve or (CountFrameworkFiles(Root, Remaining) and (Remaining = 0));
end;

procedure RemoveEmptyFrameworkFolders(Folder: String);
var
  Entry: TFindRec;
begin
  if IsLink(Folder) then Exit;
  if FindFirst(AddBackslash(Folder) + '*', Entry) then
    try
      repeat
        if (Entry.Name <> '.') and (Entry.Name <> '..') and ((Entry.Attributes and $10) <> 0) then
          RemoveEmptyFrameworkFolders(AddBackslash(Folder) + Entry.Name);
      until not FindNext(Entry);
    finally
      FindClose(Entry);
    end;
  RemoveDir(Folder);
end;

function ReadReserved(Handle: THandle; Buffer: AnsiString; Count: LongWord;
  var Received: LongWord; Overlapped: THandle): Boolean;
  external 'ReadFile@kernel32.dll stdcall';
function SetDisposition(Handle: THandle; Kind: LongWord; var Remove: Byte; Size: LongWord): Boolean;
  external 'SetFileInformationByHandle@kernel32.dll stdcall';

{ Inspect a bounded copy in Inno's private temp directory. Keep the actual link
  reserved until cancellation or delete-on-close, even while the shell reads it. }
function InspectReservedShortcut(Index: Integer; var Owned: Boolean): Boolean;
var
  Data: AnsiString;
  Received: LongWord;
  Snapshot: String;
#ifdef IsolatedTrial
  Blocker: THandle;
#endif
begin
  Result := False;
  SetLength(Data, 1048577);
  if not ReadReserved(RemovalGuards[Index], Data, Length(Data), Received, 0) then Exit;
  if Received = Length(Data) then Exit;
  SetLength(Data, Received);
  Snapshot := ExpandConstant('{tmp}\Praxis Manager ') + IntToStr(Index) + '.lnk';
  if not SaveStringToFile(Snapshot, Data, False) then Exit;
#ifdef IsolatedTrial
  Blocker := THandle(-1);
  if FileExists(ExpandConstant('{app}\deny-snapshot.test')) then
    Blocker := OpenForRemoval(Snapshot, $80000000, 4, 0, 3, 0, 0);
#endif
  try
    Result := InspectShortcut(Snapshot, ExpandConstant('{app}'), Index = DesktopShortcutGuard, Owned);
  finally
#ifdef IsolatedTrial
    if Blocker <> THandle(-1) then CloseRemovalHandle(Blocker);
#endif
    DeleteFile(Snapshot);
  end;
end;

function ValidDesktopRecord(Marker: AnsiString): Boolean;
begin
  Result := Trim(String(Marker)) = 'Praxis Manager | desktop shortcut | 1';
end;

function ReservedDesktopRecordIsValid: Boolean;
var
  Marker: AnsiString;
  Received: LongWord;
begin
  Result := False;
  SetLength(Marker, 129);
  if not ReadReserved(RemovalGuards[DesktopRecordGuard], Marker, Length(Marker), Received, 0) then Exit;
  if Received = Length(Marker) then Exit;
  SetLength(Marker, Received);
  Result := ValidDesktopRecord(Marker);
end;

function InitializeUninstall: Boolean;
begin
  RemoveFramework := InstalledFrameworkIsSafe(ExpandConstant('{app}'), True);
  if not RemoveFramework then begin
    ReleaseGuards;
    Log('Keeping the included framework folder because it contains changed or inaccessible files.');
  end;
  Result := ReserveForRemoval(StartShortcutGuard, InstalledLink) and ReserveForRemoval(1, ExpandConstant('{app}\Praxis.Manager.exe')) and
    ReserveForRemoval(2, ExpandConstant('{app}\Manager.install')) and ReserveForRemoval(3, ExpandConstant('{app}\LICENSE')) and
    ReserveForRemoval(4, ExpandConstant('{app}\YamlDotNet-LICENSE.txt')) and
    ReserveForRemoval(6, ExpandConstant('{app}\{#UserManual}')) and
    ReserveForRemoval(7, ExpandConstant('{app}\{#AdministratorGuide}')) and
    { Upgrades append to the existing uninstall log, which may list the previous names. }
    ReserveForRemoval(PreviousUserManualGuard, ExpandConstant('{app}\{#PreviousUserManual}')) and
    ReserveForRemoval(PreviousAdministratorGuideGuard, ExpandConstant('{app}\{#PreviousAdministratorGuide}')) and
    ReserveForRemoval(ShortcutIconGuard, ExpandConstant('{app}\{#ShortcutIcon}')) and
    ReserveForRemoval(DesktopRecordGuard, ExpandConstant('{app}\DesktopShortcut.install'));
  if Result and (RemovalGuards[DesktopRecordGuard] <> 0) then
    Result := ReservedDesktopRecordIsValid and ReserveForRemoval(DesktopShortcutGuard, InstalledDesktopLink);
  if Result and (RemovalGuards[StartShortcutGuard] <> 0) then
    Result := InspectReservedShortcut(StartShortcutGuard, OwnedShortcut);
  if Result and (RemovalGuards[DesktopShortcutGuard] <> 0) then
    Result := InspectReservedShortcut(DesktopShortcutGuard, OwnedDesktopShortcut);
  if not Result then begin
    ReleaseGuards;
    SuppressibleMsgBox('Could not verify access to the Manager files or shortcut. Close Manager and any open files, check the shortcut target and retry. No files have been removed.',
      mbError, MB_OK, IDOK);
  end;
end;

procedure DeinitializeUninstall;
begin
  ReleaseGuards;
end;

#ifdef IsolatedTrial
procedure CheckLateReader(Path: String; Share: LongWord);
var
  Handle: THandle;
begin
  Handle := OpenForRemoval(Path, $80000000, Share, 0, 3, 0, 0);
  if Handle <> THandle(-1) then begin
    CloseRemovalHandle(Handle);
    RaiseException('A late reader acquired the shortcut during confirmation.');
  end;
end;
#endif

function MarkFileRemoval(Index: Integer; Remove: Byte): Boolean;
begin
  Result := SetDisposition(RemovalGuards[Index], 4, Remove, 1);
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Index: Integer;
  Frameworks: String;
begin
  if Step <> usUninstall then Exit;
#ifdef IsolatedTrial
  if FileExists(InstalledLink) then begin
    CheckLateReader(InstalledLink, 1);
    CheckLateReader(InstalledLink, 4);
    Log('Trial verified both late shortcut readers were denied.');
  end;
  if RemovalGuards[DesktopShortcutGuard] <> 0 then begin
    CheckLateReader(InstalledDesktopLink, 1);
    CheckLateReader(InstalledDesktopLink, 4);
    Log('Trial verified both late desktop shortcut readers were denied.');
  end;
#endif
  { FileDispositionInfo on each of the exact files inspected above. }
  if OwnedShortcut and not MarkFileRemoval(StartShortcutGuard, 1) then
    RaiseException('Could not remove the Start menu shortcut. Close the file and retry removal.');
  if OwnedDesktopShortcut and not MarkFileRemoval(DesktopShortcutGuard, 1) then begin
    if OwnedShortcut and not MarkFileRemoval(StartShortcutGuard, 0) then
      RaiseException('Could not undo removal of the Start menu shortcut. Run setup again to restore the shortcut.');
    RaiseException('Could not remove the desktop shortcut. Close the file and retry removal.');
  end;
  if RemoveFramework then
    for Index := FirstFrameworkGuard to LastRemovalGuard do
      if (RemovalGuards[Index] <> 0) and not MarkFileRemoval(Index, 1) then
        Log('An included framework file could not be removed.');
  ReleaseGuards;
  if RemoveFramework then begin
    Frameworks := ExpandConstant('{app}\frameworks');
    if not IsLink(Frameworks) then begin
      RemoveEmptyFrameworkFolders(AddBackslash(Frameworks) + '{#FrameworkVersion}');
      RemoveDir(Frameworks);
    end;
  end;
#ifdef IsolatedTrial
  if OwnedShortcut then begin
    CheckLateReader(InstalledLink, 1);
    CheckLateReader(InstalledLink, 4);
    if FileExists(InstalledLink) then RaiseException('Owned shortcut remains after closing its handle.');
    Log('Trial verified the owned shortcut was gone at release.');
  end;
  if OwnedDesktopShortcut then begin
    if FileExists(InstalledDesktopLink) then RaiseException('Owned desktop shortcut remains after closing its handle.');
    Log('Trial verified the owned desktop shortcut was gone at release.');
  end;
#endif
end;

function ShortcutConflicts(Path, Target: String; Desktop: Boolean): Boolean;
var
  Owned: Boolean;
  Marker: AnsiString;
begin
  Result := True;
  if IsLink(Path) or DirExists(Path) then Exit;
  if FileExists(Path) then begin
    if not DirExists(Target) then Exit;
    if Desktop and (not LoadStringFromFile(AddBackslash(Target) + 'DesktopShortcut.install', Marker) or
        not ValidDesktopRecord(Marker)) then Exit;
    if not InspectShortcut(Path, Target, Desktop, Owned) or not Owned then Exit;
  end;
  Result := False;
end;

var
  ReplacingInstallation: Boolean;
  RepairLegacyPermissions: Boolean;
  LegacyRepairStatus: String;

#if FrameworkVersion == "1.8.0"
var
  EarlierFrameworkBackup: String;
  FrameworkInstallCompleted: Boolean;

{ The private 1.8.0 test used a different project layout under the same version.
  Preserve the entire folder, including any edits, before Setup copies the new kit. }
function PreserveEarlierFramework(Target: String): String;
var
  Root, Manifest, Backup: String;
  Attempt: Integer;
begin
  Result := '';
  Root := AddBackslash(Target) + 'frameworks\1.8.0';
  Manifest := AddBackslash(Root) + 'manifest.json';
  if not FileExists(Manifest) then Exit;
  try
    if CompareText(GetSHA256OfFile(Manifest),
        'E92868F736302C0A05F98E551A5F30A90EB37621EE49B12A9B349B5058644267') <> 0 then Exit;
  except
    Result := 'Windows could not read the installed framework manifest at ' + Manifest + '. Close any open files and try again.';
    Exit;
  end;

  Backup := Root + '.before-guidance-rename';
  Attempt := 1;
  while AttributesOf(Backup) <> $FFFFFFFF do begin
    Attempt := Attempt + 1;
    Backup := Root + '.before-guidance-rename-' + IntToStr(Attempt);
  end;
  if not RenameFile(Root, Backup) then begin
    Result := 'Windows could not move the earlier framework folder at ' + Root + '. Close Manager and any open framework files, then try again.';
    Exit;
  end;
  EarlierFrameworkBackup := Backup;
  Log('Preserved the earlier private 1.8.0 bundle at ' + Backup);
end;

procedure DeinitializeSetup;
var
  Parent, Root: String;
begin
  if FrameworkInstallCompleted or (EarlierFrameworkBackup = '') then Exit;
  Parent := ExtractFileDir(EarlierFrameworkBackup);
  Root := AddBackslash(Parent) + '1.8.0';
  if not IsLink(ExtractFileDir(Parent)) and not IsLink(Parent) and
      not IsLink(Root) and not IsLink(EarlierFrameworkBackup) and DirExists(EarlierFrameworkBackup) then begin
    { Inno has rolled back its own writes. Remove only an empty directory
      left by that attempt and put the original folder back if possible. }
    if DirExists(Root) then RemoveDir(Root);
    if not DirExists(Root) and not FileExists(Root) then
      if RenameFile(EarlierFrameworkBackup, Root) then begin
        Log('Restored the original private 1.8.0 folder after Setup stopped.');
        Exit;
      end;
  end;
  Log('Setup stopped. The saved earlier framework remains at ' + EarlierFrameworkBackup);
end;
#endif

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Target, PreviousVersion: String;
begin
  Result := '';
  Target := ExpandConstant('{#Destination}');
  if CompareText(AddBackslash(WizardDirValue), AddBackslash(Target)) <> 0 then
    Result := 'Use the standard per-user Manager directory.'
  else if not DesktopAvailable then
    Result := 'Install the Microsoft .NET 10 Desktop Runtime for Windows x64, then run setup again.'
  else if IsLink(Target) or (DirExists(Target) and not IsManagerDir(Target) and not ContainsOnlyFrameworks(Target)) then
    Result := 'The Manager directory is linked or belongs to another installation. Preserve its contents and resolve the conflict before retrying.'
  else if not InstalledFrameworkIsSafe(Target, False) then
    Result := 'Setup found a linked path or a file and folder name conflict in the included framework folder. Check the folder before retrying.'
  else if ShortcutConflicts(ExpandConstant('{#Shortcut}.lnk'), Target, False) then
    Result := 'A different Start menu shortcut already uses the name Praxis Manager. Rename that shortcut before retrying.'
  else if WizardIsTaskSelected('desktopicon') and ShortcutConflicts(ExpandConstant('{#DesktopShortcut}.lnk'), Target, True) then
    Result := 'A different desktop shortcut already uses the name Praxis Manager. Rename it or leave the desktop shortcut option unchecked.'
  else
  begin
    ReplacingInstallation := IsManagerDir(Target);
    RepairLegacyPermissions := False;
#ifdef LegacyRepair
    begin
      { A fresh install can find remnants of 1.9.9. An upgrade from 1.9.10 or later must not
        reinterpret later user customisation as legacy protection. }
      if not FileExists(AddBackslash(Target) + 'Praxis.Manager.exe') then
        RepairLegacyPermissions := True
      else if GetVersionNumbersString(AddBackslash(Target) + 'Praxis.Manager.exe', PreviousVersion) then
        RepairLegacyPermissions := (PreviousVersion = '1.9.9.0') or (PreviousVersion = '1.9.9');
    end;
#endif
#if FrameworkVersion == "1.8.0"
    Result := PreserveEarlierFramework(Target);
#endif
  end;
end;

procedure CurPageChanged(Page: Integer);
begin
  if (Page = wpFinished) and ReplacingInstallation then
    WizardForm.FinishedLabel.Caption := 'Setup replaced the existing installation of {#DisplayName}. You can open it from the Start menu.';
#if FrameworkVersion == "1.8.0"
  if (Page = wpFinished) and (EarlierFrameworkBackup <> '') then
    WizardForm.FinishedLabel.Caption := WizardForm.FinishedLabel.Caption + #13#10 + #13#10 +
      'Setup saved the earlier framework folder at ' + EarlierFrameworkBackup + '.';
#endif
  if (Page = wpFinished) and (LegacyRepairStatus <> '') then
    WizardForm.FinishedLabel.Caption := WizardForm.FinishedLabel.Caption + #13#10 + #13#10 + LegacyRepairStatus;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
  ReportPath, Parameters: String;
  Report: AnsiString;
begin
  { Inherited permissions are restored only for the specific 1.9.9 installation.
    The repair is idempotent and can also recognise remnants of a previous installation. }
  if CurStep <> ssPostInstall then Exit;
#if FrameworkVersion == "1.8.0"
  FrameworkInstallCompleted := True;
#endif
  if not RepairLegacyPermissions then Exit;
  ReportPath := ExpandConstant('{tmp}\praxis-legacy-permissions.txt');
  Parameters := '--repair-legacy-permissions "' + ReportPath + '"';
#ifdef IsolatedTrial
  Parameters := Parameters + ' "' + ExpandConstant('{src}\Trial profile') + '" --temporary-session';
#endif
  if Exec(ExpandConstant('{tmp}\Praxis.LegacyPermissionRepair.exe'), Parameters, ExpandConstant('{tmp}'), SW_HIDE,
          ewWaitUntilTerminated, ResultCode) then
  begin
    if LoadStringFromFile(ReportPath, Report) then Log(String(Report));
    if ResultCode = 0 then
      LegacyRepairStatus := 'Legacy Praxis permissions checked and eligible protections repaired.'
    else
    begin
      LegacyRepairStatus := 'Some legacy permissions could not be verified or repaired. Setup left them unchanged where possible. See the setup log and any legacy-permissions-repair report in the Manager data folder.';
      Log('Legacy permissions repair returned ' + IntToStr(ResultCode));
    end;
  end
  else
  begin
    LegacyRepairStatus := 'Windows could not start the legacy permissions repair. The Manager installation has otherwise completed.';
    Log(LegacyRepairStatus);
  end;
end;
