#ifndef Payload
  #error Use the PackageManager MSBuild target
#endif

[Setup]
AppName=Praxis Manager
AppPublisher=Ruben Mannstaedt
AppVersion={#ManagerVersion}
VersionInfoVersion={#ManagerVersion}.0
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
DisableProgramGroupPage=yes
DisableDirPage=yes
UsePreviousAppDir=no
UsePreviousGroup=no
UsePreviousLanguage=no
AllowNoIcons=no
CloseApplications=no
RestartApplications=no
UninstallDisplayIcon={app}\Praxis.Manager.exe
Compression=lzma2
SolidCompression=yes
#ifdef IsolatedTrial
  #define Destination "{src}\Trial profile\Programs\Praxis Manager"
  #define Shortcut "{src}\Trial profile\Start Menu\Praxis Manager"
AppId=Praxis.Manager.IsolatedTrial
VersionInfoDescription=Praxis Manager isolated trial
CreateUninstallRegKey=no
OutputBaseFilename=Trial-PraxisManager-{#ManagerVersion}-x64
#else
  #define Destination "{localappdata}\Programs\Praxis Manager"
  #define Shortcut "{userprograms}\Praxis Manager"
AppId=Praxis.Manager
OutputBaseFilename=PraxisManager-{#ManagerVersion}-x64
#endif
DefaultDirName={#Destination}

[Files]
Source: "{#Payload}\Praxis.Manager.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\YamlDotNet-LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "Manager.install"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
#ifdef IsolatedTrial
Name: "{#Shortcut}"; Filename: "{app}\Praxis.Manager.exe"; WorkingDir: "{app}"; Parameters: "--temporary-session"; Flags: uninsneveruninstall
#else
Name: "{#Shortcut}"; Filename: "{app}\Praxis.Manager.exe"; WorkingDir: "{app}"; Flags: uninsneveruninstall
#endif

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
    not IsLink(Path + 'unins000.exe') and not IsLink(Path + 'unins000.dat');
end;

function InspectShortcut(Path, Target: String; var Owned: Boolean): Boolean;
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

function OpenForRemoval(Path: String; Access, Share: LongWord; Security: THandle;
  Disposition, Flags: LongWord; Template: THandle): THandle;
  external 'CreateFileW@kernel32.dll stdcall';
function CloseRemovalHandle(Handle: THandle): Boolean;
  external 'CloseHandle@kernel32.dll stdcall';

var
  RemovalGuards: array[0..4] of THandle;
  OwnedShortcut: Boolean;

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
  for Index := 0 to 4 do begin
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
function InspectReservedShortcut: Boolean;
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
  if not ReadReserved(RemovalGuards[0], Data, Length(Data), Received, 0) then Exit;
  if Received = Length(Data) then Exit;
  SetLength(Data, Received);
  Snapshot := ExpandConstant('{tmp}\Praxis Manager.lnk');
  if not SaveStringToFile(Snapshot, Data, False) then Exit;
#ifdef IsolatedTrial
  Blocker := THandle(-1);
  if FileExists(ExpandConstant('{app}\deny-snapshot.test')) then
    Blocker := OpenForRemoval(Snapshot, $80000000, 4, 0, 3, 0, 0);
#endif
  try
    Result := InspectShortcut(Snapshot, ExpandConstant('{app}'), OwnedShortcut);
  finally
#ifdef IsolatedTrial
    if Blocker <> THandle(-1) then CloseRemovalHandle(Blocker);
#endif
    DeleteFile(Snapshot);
  end;
end;

function InitializeUninstall: Boolean;
begin
  Result := ReserveForRemoval(0, InstalledLink) and ReserveForRemoval(1, ExpandConstant('{app}\Praxis.Manager.exe')) and
    ReserveForRemoval(2, ExpandConstant('{app}\Manager.install')) and ReserveForRemoval(3, ExpandConstant('{app}\LICENSE')) and
    ReserveForRemoval(4, ExpandConstant('{app}\YamlDotNet-LICENSE.txt'));
  if Result and (RemovalGuards[0] <> 0) then Result := InspectReservedShortcut;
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
procedure CheckLateReader(Share: LongWord);
var
  Handle: THandle;
begin
  Handle := OpenForRemoval(InstalledLink, $80000000, Share, 0, 3, 0, 0);
  if Handle <> THandle(-1) then begin
    CloseRemovalHandle(Handle);
    RaiseException('A late reader acquired the shortcut during confirmation.');
  end;
end;
#endif

procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Remove: Byte;
begin
  if Step <> usUninstall then Exit;
#ifdef IsolatedTrial
  if FileExists(InstalledLink) then begin
    CheckLateReader(1);
    CheckLateReader(4);
    Log('Trial verified both late shortcut readers were denied.');
  end;
#endif
  if OwnedShortcut then begin
    Remove := 1;
    { FileDispositionInfo on the exact file inspected above. }
    if not SetDisposition(RemovalGuards[0], 4, Remove, 1) then
      RaiseException('Could not remove the Manager shortcut. Close the file and retry removal.');
  end;
  ReleaseGuards;
#ifdef IsolatedTrial
  if OwnedShortcut then begin
    CheckLateReader(1);
    CheckLateReader(4);
    if FileExists(InstalledLink) then RaiseException('Owned shortcut remains after closing its handle.');
    Log('Trial verified the owned shortcut was gone at release.');
  end;
#endif
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Target, Shortcut: String;
  Owned: Boolean;
begin
  Result := '';
  Target := ExpandConstant('{#Destination}');
  Shortcut := ExpandConstant('{#Shortcut}.lnk');
  if CompareText(WizardDirValue, Target) <> 0 then
    Result := 'Use the standard per-user Manager directory.'
  else if not DesktopAvailable then
    Result := 'Install the Microsoft .NET 10 Desktop Runtime for Windows x64, then run setup again.'
  else if IsLink(Target) or (DirExists(Target) and not IsManagerDir(Target)) then
    Result := 'The Manager directory is linked or belongs to another installation. Preserve its contents and resolve the conflict before retrying.'
  else if IsLink(Shortcut) or (FileExists(Shortcut) and
          (not DirExists(Target) or not InspectShortcut(Shortcut, Target, Owned) or not Owned)) then
    Result := 'A different shortcut already uses the name Praxis Manager. Rename that shortcut before retrying.';
end;
