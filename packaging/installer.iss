[Setup]
AppName=Artichaut Hotel
AppVersion=1.0.0
DefaultDirName={autopf}\Artichaut
DefaultGroupName=Artichaut Hotel
OutputDir=..\dist
OutputBaseFilename=ArtichautSetup
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Files]
Source: "..\dist\win-x64\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: recursesubdirs ignoreversion
; keeps the server address when the app is updated
Source: "..\dist\win-x64\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\Artichaut Hotel"; Filename: "{app}\Artichaut.exe"
Name: "{autodesktop}\Artichaut Hotel"; Filename: "{app}\Artichaut.exe"
