#ifndef Payload
  #error Use the PackageManager MSBuild target
#endif
#define DesktopShortcutComment "Praxis Manager desktop shortcut installed by Setup"

[Setup]
AppName=Praxis Manager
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
UninstallDisplayIcon={app}\Praxis.Manager.exe
UninstallDisplayName=Praxis Manager
UninstallLogMode=append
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
FinishedLabel=Setup has installed Praxis Manager. You can open it from the Start menu.

[Tasks]
Name: desktopicon; Description: "Create a &desktop shortcut"; Flags: unchecked

[Files]
Source: "{#Payload}\Praxis.Manager.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\YamlDotNet-LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\Praxis-User-Manual.pdf"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\Praxis-Administrators-Guide.pdf"; DestDir: "{app}"; Flags: ignoreversion
Source: "Manager.install"; DestDir: "{app}"; Flags: ignoreversion
Source: "DesktopShortcut.install"; DestDir: "{app}"; Tasks: desktopicon; Flags: ignoreversion

[Icons]
Name: "{#Shortcut}"; Filename: "{app}\Praxis.Manager.exe"; WorkingDir: "{app}"; Parameters: "{#LaunchParameters}"; Flags: uninsneveruninstall
Name: "{#DesktopShortcut}"; Filename: "{app}\Praxis.Manager.exe"; WorkingDir: "{app}"; Parameters: "{#LaunchParameters}"; Comment: "{#DesktopShortcutComment}"; Tasks: desktopicon; Flags: uninsneveruninstall

[Run]
Filename: "{app}\Praxis.Manager.exe"; Parameters: "{#LaunchParameters}"; WorkingDir: "{app}"; Description: "Launch Praxis Manager"; Flags: postinstall nowait skipifsilent unchecked
Filename: "{app}\Praxis-User-Manual.pdf"; Description: "Open the user manual (PDF)"; Flags: postinstall shellexec skipifsilent unchecked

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
    not IsLink(Path + 'YamlDotNet-LICENSE.txt') and not IsLink(Path + 'Manager.install') and
    not IsLink(Path + 'Praxis-User-Manual.pdf') and not IsLink(Path + 'Praxis-Administrators-Guide.pdf') and
    not IsLink(Path + 'DesktopShortcut.install') and
    not IsLink(Path + 'unins000.exe') and not IsLink(Path + 'unins000.dat');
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
  DesktopRecordGuard = 8;
  LastRemovalGuard = DesktopRecordGuard;

var
  RemovalGuards: array[0..LastRemovalGuard] of THandle;
  OwnedShortcut, OwnedDesktopShortcut: Boolean;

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
  Result := ReserveForRemoval(StartShortcutGuard, InstalledLink) and ReserveForRemoval(1, ExpandConstant('{app}\Praxis.Manager.exe')) and
    ReserveForRemoval(2, ExpandConstant('{app}\Manager.install')) and ReserveForRemoval(3, ExpandConstant('{app}\LICENSE')) and
    ReserveForRemoval(4, ExpandConstant('{app}\YamlDotNet-LICENSE.txt')) and
    ReserveForRemoval(6, ExpandConstant('{app}\Praxis-User-Manual.pdf')) and
    ReserveForRemoval(7, ExpandConstant('{app}\Praxis-Administrators-Guide.pdf')) and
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

function MarkShortcutRemoval(Index: Integer; Remove: Byte): Boolean;
begin
  Result := SetDisposition(RemovalGuards[Index], 4, Remove, 1);
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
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
  if OwnedShortcut and not MarkShortcutRemoval(StartShortcutGuard, 1) then
    RaiseException('Could not remove the Start menu shortcut. Close the file and retry removal.');
  if OwnedDesktopShortcut and not MarkShortcutRemoval(DesktopShortcutGuard, 1) then begin
    if OwnedShortcut and not MarkShortcutRemoval(StartShortcutGuard, 0) then
      RaiseException('Could not undo removal of the Start menu shortcut. Run setup again to restore the shortcut.');
    RaiseException('Could not remove the desktop shortcut. Close the file and retry removal.');
  end;
  ReleaseGuards;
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

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Target: String;
begin
  Result := '';
  Target := ExpandConstant('{#Destination}');
  if CompareText(AddBackslash(WizardDirValue), AddBackslash(Target)) <> 0 then
    Result := 'Use the standard per-user Manager directory.'
  else if not DesktopAvailable then
    Result := 'Install the Microsoft .NET 10 Desktop Runtime for Windows x64, then run setup again.'
  else if IsLink(Target) or (DirExists(Target) and not IsManagerDir(Target)) then
    Result := 'The Manager directory is linked or belongs to another installation. Preserve its contents and resolve the conflict before retrying.'
  else if ShortcutConflicts(ExpandConstant('{#Shortcut}.lnk'), Target, False) then
    Result := 'A different Start menu shortcut already uses the name Praxis Manager. Rename that shortcut before retrying.'
  else if WizardIsTaskSelected('desktopicon') and ShortcutConflicts(ExpandConstant('{#DesktopShortcut}.lnk'), Target, True) then
    Result := 'A different desktop shortcut already uses the name Praxis Manager. Rename it or leave the desktop shortcut option unchecked.'
  else
    ReplacingInstallation := DirExists(Target);
end;

procedure CurPageChanged(Page: Integer);
begin
  if (Page = wpFinished) and ReplacingInstallation then
    WizardForm.FinishedLabel.Caption := 'Setup replaced the existing Praxis Manager installation. You can open it from the Start menu.';
end;
