; Compiled by BuildInstaller.cs in a clean directory containing app/ and remove.nsh.
Unicode true
; Some Windows NSIS distributions only ship the standard 32-bit bootstrapper.
!if /FileExists "${NSISDIR}\Stubs\lzma_solid-amd64-unicode"
  Target amd64-unicode
!endif
RequestExecutionLevel user
ManifestDPIAware true
SetCompressor /SOLID lzma
AllowSkipFiles off
!include "MUI2.nsh"
!include "x64.nsh"

!define NAME "Just Another Git GUI"
!define EXE "JustAnotherGitGui.exe"
!define LOCATION "$LOCALAPPDATA\Programs\JustAnotherGitGui"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\JustAnotherGitGui"
!define LINK "$SMPROGRAMS\${NAME}.lnk"
!getdllversion "app\${EXE}" Ver
!define VERSION "${Ver1}.${Ver2}.${Ver3}"

Name "${NAME}"
OutFile "JustAnotherGitGui-win-x64-Setup.exe"
InstallDir "${LOCATION}"
VIProductVersion "${VERSION}.${Ver4}"
VIAddVersionKey "ProductName" "${NAME}"
VIAddVersionKey "ProductVersion" "${VERSION}"
VIAddVersionKey "FileVersion" "${VERSION}.${Ver4}"
VIAddVersionKey "FileDescription" "${NAME} Setup (x64)"
VIAddVersionKey "LegalCopyright" "${NAME} contributors"

!define MUI_ICON "${__FILEDIR__}\..\..\src\JustAnotherGitGui\JustAnotherGitGui.ico"
!define MUI_UNICON "${MUI_ICON}"
!define MUI_WELCOMEFINISHPAGE_BITMAP "${__FILEDIR__}\Wizard.bmp"
!define MUI_UNWELCOMEFINISHPAGE_BITMAP "${MUI_WELCOMEFINISHPAGE_BITMAP}"
!define MUI_WELCOMEPAGE_TITLE "${NAME} ${VERSION}"
!define MUI_WELCOMEPAGE_TEXT "$(Welcome)"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\${EXE}"
!define MUI_FINISHPAGE_RUN_NOTCHECKED
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "Swedish"

LangString Welcome ${LANG_ENGLISH} "Setup installs ${NAME} for your Windows account and adds a Start menu shortcut.$\r$\n$\r$\nGit must be on your PATH. Install Git for Windows separately if needed.$\r$\n$\r$\nClose the app before updating. Your settings and repositories are kept."
LangString Welcome ${LANG_SWEDISH} "Programmet installeras för ditt Windows-konto och får en genväg i Start-menyn.$\r$\n$\r$\nGit måste finnas i PATH. Installera Git för Windows separat vid behov.$\r$\n$\r$\nStäng programmet före uppdatering. Dina inställningar och Git-repon sparas."
LangString Busy ${LANG_ENGLISH} "Close ${NAME} and try again."
LangString Busy ${LANG_SWEDISH} "Stäng ${NAME} och försök igen."
LangString Arch ${LANG_ENGLISH} "This package requires 64-bit Windows."
LangString Arch ${LANG_SWEDISH} "Den här versionen kräver 64-bitars Windows."
LangString OtherFolder ${LANG_ENGLISH} "The folder or Start menu shortcut already exists outside this installation. Move it before trying again.$\r$\n$\r$\n$INSTDIR"
LangString OtherFolder ${LANG_SWEDISH} "Mappen eller genvägen i Start-menyn finns redan och tillhör en annan installation. Flytta den innan du försöker igen.$\r$\n$\r$\n$INSTDIR"
LangString Failed ${LANG_ENGLISH} "Could not finish setup in $INSTDIR. Check that the folder is writable and try again."
LangString Failed ${LANG_SWEDISH} "Installationen i $INSTDIR misslyckades. Kontrollera att du kan skriva till mappen och försök igen."
LangString RemoveFailed ${LANG_ENGLISH} "Some files could not be removed. Close any programs using files in $INSTDIR and try uninstalling again."
LangString RemoveFailed ${LANG_SWEDISH} "Vissa filer kunde inte tas bort. Stäng program som använder filer i $INSTDIR och försök avinstallera igen."

; A running Windows executable cannot be opened for writing. Do not terminate the user’s session.
!macro CheckClosed
  ${If} ${FileExists} "$INSTDIR\${EXE}"
    ClearErrors
    FileOpen $0 "$INSTDIR\${EXE}" a
    ${If} ${Errors}
      MessageBox MB_ICONSTOP|MB_OK "$(Busy)" /SD IDOK
      Abort
    ${EndIf}
    FileClose $0
  ${EndIf}
!macroend

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP|MB_OK "$(Arch)" /SD IDOK
    Abort
  ${EndIf}
  SetRegView 64
  ; Keep the destination fixed even when invoked with /D.
  StrCpy $INSTDIR "${LOCATION}"
FunctionEnd

Section "${NAME}" Main
  ; Extract first. A corrupt archive, full temp drive or interruption here must
  ; leave the previous version, its uninstaller and its registration untouched.
  ClearErrors
  InitPluginsDir
  SetOutPath "$PLUGINSDIR\app"
  File /r "app\*"
  IfErrors failed

  ${If} ${FileExists} "$INSTDIR\*.*"
  ${OrIf} ${FileExists} "${LINK}"
    ReadRegStr $0 HKCU "${KEY}" "InstallLocation"
    ${If} $0 != $INSTDIR
    ${OrIfNot} ${FileExists} "$INSTDIR\Uninstall.exe"
      MessageBox MB_ICONSTOP|MB_OK "$(OtherFolder)" /SD IDOK
      Abort
    ${EndIf}
    !insertmacro CheckClosed
    ; The previous uninstaller knows exactly which dependencies belong to that build.
    ClearErrors
    ExecWait '"$INSTDIR\Uninstall.exe" /S _?=$INSTDIR' $0
    IfErrors failed
    ${If} $0 != 0
      Goto failed
    ${EndIf}
  ${EndIf}

  ; Register the exact removal list before copying the payload. A failed
  ; copy is then a recognized installation that setup can clean up on retry.
  ClearErrors
  SetOutPath "$INSTDIR"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  IfErrors failed
  WriteRegStr HKCU "${KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${KEY}" "DisplayName" "${NAME}"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\${EXE}"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKCU "${KEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKCU "${KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${KEY}" "NoRepair" 1
  SectionGetSize ${Main} $0
  WriteRegDWORD HKCU "${KEY}" "EstimatedSize" $0
  IfErrors failed
  CopyFiles /SILENT "$PLUGINSDIR\app\*.*" "$INSTDIR"
  IfErrors failed
  CreateShortcut "${LINK}" "$INSTDIR\${EXE}"
  IfErrors failed
  Goto done
failed:
  MessageBox MB_ICONSTOP|MB_OK "$(Failed)" /SD IDOK
  Abort
done:
SectionEnd

Section "Uninstall"
  SetRegView 64
  ReadRegStr $0 HKCU "${KEY}" "InstallLocation"
  ${If} $INSTDIR != "${LOCATION}"
  ${OrIf} $INSTDIR != $0
    MessageBox MB_ICONSTOP|MB_OK "$(OtherFolder)" /SD IDOK
    Abort
  ${EndIf}
  !insertmacro CheckClosed
  ClearErrors
  !include "remove.nsh"
  ClearErrors
  Delete "${LINK}"
  IfErrors failed
  DeleteRegKey HKCU "${KEY}"
  IfErrors failed
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  Goto done
failed:
  MessageBox MB_ICONSTOP|MB_OK "$(RemoveFailed)" /SD IDOK
  Abort
done:
SectionEnd
