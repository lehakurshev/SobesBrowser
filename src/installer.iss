[Setup]
AppName=SharpBrowser
AppVersion=1.0
DefaultDirName={pf}\SharpBrowser
DefaultGroupName=SharpBrowser
OutputDir=installer
OutputBaseFilename=SharpBrowserSetup
Compression=lzma
SolidCompression=yes

[Files]
Source: "bin\net8.0-windows\publish\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs

[Icons]
; Ярлык в меню Пуск
Name: "{group}\SharpBrowser"; Filename: "{app}\SharpBrowser.exe"; WorkingDir: "{app}"; IconFilename: "{app}\SharpBrowser.exe"

; Ярлык на рабочем столе
Name: "{commondesktop}\SharpBrowser"; Filename: "{app}\SharpBrowser.exe"; WorkingDir: "{app}"; IconFilename: "{app}\SharpBrowser.exe"
