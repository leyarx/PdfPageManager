[Setup]
AppId=8037936C-9F4D-436A-88BF-EF8718BBED89
AppName=PDF Page Manager
AppVersion=1.0.0
AppPublisher=LEYARX
AppPublisherURL=-
AppSupportURL=-
AppUpdatesURL=-
DefaultDirName={commonappdata}\Autodesk\ApplicationPlugins\PdfPageManager.bundle
DisableDirPage=yes
DefaultGroupName=LEYARX
DisableProgramGroupPage=yes
OutputBaseFilename=PdfPageManager
OutputDir="Installer"
Compression=lzma2
SolidCompression=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl";

[Messages]
SetupWindowTitle =  Setup {#SetupSetting("AppName")} Version: {#SetupSetting("AppVersion")}

[Files]
Source: "..\.bundle\*"; Excludes: "*.pdb"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\.bundle\*"; Excludes: "*.pdb"; DestDir: "{commonpf64}\Autodesk\ApplicationPlugins\PdfPageManager.bundle"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: IsForAllUsers

[Code]
var
  OptionPage: TInputOptionWizardPage;

procedure InitializeWizard();
begin
  OptionPage :=
    CreateInputOptionPage(
      wpWelcome,
      'Choose installation options',
      'Who should this application be installed for?',
      'Please select whether you wish to make this software available ' +
        'for all users or just yourself.',
      True, False);

  OptionPage.Add('&Anyone who uses this computer');
  OptionPage.Add('&Only for me');

  // If you use the code in IS6, use IsAdminInstallMode here
  if IsAdminInstallMode then
  begin
    OptionPage.Values[0] := True;
  end
    else
  begin
    OptionPage.Values[1] := True;
    OptionPage.CheckListBox.ItemEnabled[0] := False;
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  if CurPageID = OptionPage.ID then
  begin
    if OptionPage.Values[1] then
    begin
      WizardForm.DirEdit.Text := ExpandConstant('{userappdata}\Autodesk\ApplicationPlugins\PdfPageManager.bundle')
    end
      else
    begin
      WizardForm.DirEdit.Text := ExpandConstant('{commonappdata}\Autodesk\ApplicationPlugins\PdfPageManager.bundle');
    end;
  end;
  Result := True;
end;

function IsOnlyForMe(): Boolean;
begin
  Result := OptionPage.Values[1];
end;

function IsForAllUsers(): Boolean;
begin
  Result := OptionPage.Values[0];
end;

