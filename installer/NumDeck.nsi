; Num Deck installer (per-user install, no administrator rights needed)

Unicode true
!include "MUI2.nsh"

SetCompressor /SOLID lzma
SetCompressorDictSize 32

!define PRODUCT_NAME "Num Deck"
!define PRODUCT_VERSION "1.0.0"
!define PRODUCT_PUBLISHER "Num Deck"
!define PRODUCT_EXE "NumDeck.exe"
!define UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\NumDeck"
!define RUN_KEY "Software\Microsoft\Windows\CurrentVersion\Run"

!ifndef SOURCE_EXE
  !define SOURCE_EXE "..\dist\publish\NumDeck.exe"
!endif
!ifndef ICON_PATH
  !define ICON_PATH "NumDeck.ico"
!endif
!ifndef OUTFILE
  !define OUTFILE "..\dist\Num Deck Setup.exe"
!endif

Name "${PRODUCT_NAME} ${PRODUCT_VERSION}"
Caption "${PRODUCT_NAME} Setup"
BrandingText "${PRODUCT_NAME} ${PRODUCT_VERSION}"
OutFile "${OUTFILE}"
InstallDir "$LOCALAPPDATA\Programs\Num Deck"
InstallDirRegKey HKCU "${UNINST_KEY}" "InstallLocation"
RequestExecutionLevel user
ShowInstDetails show
ShowUninstDetails show

VIProductVersion "1.0.0.0"
VIAddVersionKey /LANG=1033 "ProductName" "${PRODUCT_NAME}"
VIAddVersionKey /LANG=1033 "FileDescription" "${PRODUCT_NAME} Setup"
VIAddVersionKey /LANG=1033 "CompanyName" "${PRODUCT_PUBLISHER}"
VIAddVersionKey /LANG=1033 "FileVersion" "${PRODUCT_VERSION}"
VIAddVersionKey /LANG=1033 "ProductVersion" "${PRODUCT_VERSION}"
VIAddVersionKey /LANG=1033 "LegalCopyright" "Num Deck"

!define MUI_ICON "${ICON_PATH}"
!define MUI_UNICON "${ICON_PATH}"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Install Num Deck"
!define MUI_WELCOMEPAGE_TEXT "Num Deck turns your keyboard's numpad into a customizable stream deck.$\r$\n$\r$\nIt stays light in the tray, keeps your number row untouched, and gives every numpad key two actions: one for Num Lock ON and one for Num Lock OFF.$\r$\n$\r$\nClick Next to install Num Deck for your Windows account. No administrator rights are needed."
!define MUI_FINISHPAGE_TITLE "Num Deck is ready"
!define MUI_FINISHPAGE_TEXT "Num Deck is installed. Click Finish to open it.$\r$\n$\r$\nClosing the window hides Num Deck in the system tray, where your numpad deck keeps working. Right-click the tray icon to pause or exit. You can change every key, the theme, and startup behavior inside the app."
!define MUI_FINISHPAGE_RUN "$INSTDIR\${PRODUCT_EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "Run Num Deck now"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "English"

Section "Num Deck" SecMain
  SectionIn RO

  ; Close a running copy so an update can replace the executable.
  nsExec::Exec 'taskkill /IM NumDeck.exe /F'

  SetOutPath "$INSTDIR"
  SetOverwrite on
  File "${SOURCE_EXE}"
  WriteUninstaller "$INSTDIR\uninstall.exe"

  CreateDirectory "$SMPROGRAMS\Num Deck"
  CreateShortcut "$SMPROGRAMS\Num Deck\Num Deck.lnk" "$INSTDIR\${PRODUCT_EXE}" "" "$INSTDIR\${PRODUCT_EXE}" 0
  CreateShortcut "$SMPROGRAMS\Num Deck\Uninstall Num Deck.lnk" "$INSTDIR\uninstall.exe"

  WriteRegStr HKCU "${UNINST_KEY}" "DisplayName" "${PRODUCT_NAME}"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayVersion" "${PRODUCT_VERSION}"
  WriteRegStr HKCU "${UNINST_KEY}" "Publisher" "${PRODUCT_PUBLISHER}"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayIcon" "$INSTDIR\${PRODUCT_EXE}"
  WriteRegStr HKCU "${UNINST_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNINST_KEY}" "UninstallString" '"$INSTDIR\uninstall.exe"'
  WriteRegStr HKCU "${UNINST_KEY}" "QuietUninstallString" '"$INSTDIR\uninstall.exe" /S'
  WriteRegDWORD HKCU "${UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNINST_KEY}" "NoRepair" 1
  WriteRegDWORD HKCU "${UNINST_KEY}" "EstimatedSize" 146000

  ; Start with Windows, hidden in the tray. The app keeps this entry in sync with its Settings toggle.
  WriteRegStr HKCU "${RUN_KEY}" "NumDeck" '"$INSTDIR\${PRODUCT_EXE}" --minimized'
SectionEnd

Section "Uninstall"
  nsExec::Exec 'taskkill /IM NumDeck.exe /F'

  Delete "$INSTDIR\${PRODUCT_EXE}"
  Delete "$INSTDIR\uninstall.exe"
  RMDir "$INSTDIR"

  Delete "$SMPROGRAMS\Num Deck\Num Deck.lnk"
  Delete "$SMPROGRAMS\Num Deck\Uninstall Num Deck.lnk"
  RMDir "$SMPROGRAMS\Num Deck"

  DeleteRegKey HKCU "${UNINST_KEY}"
  DeleteRegValue HKCU "${RUN_KEY}" "NumDeck"
SectionEnd
