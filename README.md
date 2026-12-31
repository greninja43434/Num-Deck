# Num Deck

**Turn your keyboard's numpad into a customizable stream deck.**

Num Deck is a native Windows app for keyboards with a numpad. Every numpad key can open an app, folder, website, or command, close all open apps, jump to your desktop, control media, send hotkeys, type text, or run a system action. Your top number row is never touched.

[Download Num Deck Setup.exe](dist/Num%20Deck%20Setup.exe) · Windows 10 / 11 (64-bit) · about 44 MB

---

## Install

1. Run **Num Deck Setup.exe**. No administrator rights are needed.
2. It installs for your Windows account in `%LOCALAPPDATA%\Programs\Num Deck`.
3. Click **Finish**, and Num Deck opens with a ready-to-use default deck.

The installer adds a Start Menu shortcut, an entry in **Installed apps**, and a startup entry for your account. The app itself never connects to the internet.

> **Windows SmartScreen:** the installer is not code-signed yet. If Windows shows "Windows protected your PC", choose **More info → Run anyway**.

To uninstall, open **Settings → Apps → Installed apps → Num Deck → Uninstall**, or use the **Uninstall Num Deck** shortcut in the Start Menu folder. Your saved setup in `%APPDATA%\Num Deck` is kept so you can reinstall later. Delete that folder yourself if you want a clean slate.

---

## Your numpad has two layers

The physical **Num Lock** key is never remapped. It switches the live layer for you.

| Numpad key | Num Lock ON · Numbers layer | Num Lock OFF · Navigation layer |
| --- | --- | --- |
| 7 (Home) | YouTube | Show desktop |
| 8 (Up) | Google | Volume up |
| 9 (PgUp) | GitHub | Screenshot |
| / | File Explorer | Windows Settings |
| * | Screenshot | Terminal |
| − | Volume down | Volume down |
| + | Volume up | Mute |
| 4 (Left) | Show desktop | Previous track |
| 5 (Clear) | Play / Pause | Play / Pause |
| 6 (Right) | Close all apps | Next track |
| 1 (End) | Calculator | Close all apps |
| 2 (Down) | Notepad | Calculator |
| 3 (PgDn) | Task Manager | Lock PC |
| 0 (Ins) | Mute | File Explorer |
| . (Del) | Next track | Task Manager |
| Enter | Lock PC | Sleep |

These defaults are just a starting point. Click any tile on the **Deck** page to change it.

- **Numbers layer (Num Lock ON):** your numpad sends digits, and those keys run this layer.
- **Navigation layer (Num Lock OFF):** your numpad sends Home, Up, PgUp, Left, Clear, Right, End, Down, PgDn, Ins, and Del, and those same physical keys run this layer.
- The layer buttons on the Deck page only change **what you are editing**. The dot in the top bar shows the real, live Num Lock state. Press Num Lock on your keyboard to switch live layers. Click the **Num Lock** tile to quickly preview the other layer.
- **Copy to other layer** copies all 16 keys from the layer you are viewing to the other one.

### What stays normal

- Your **top number row** always works, with Num Lock on or off.
- The dedicated **arrow / Home / End / PgUp / PgDn / Ins / Del** keys are not touched.
- **Ctrl, Alt, Shift, and Win** combinations pass through untouched, so Alt codes and selection shortcuts still work.
- Set any key's action to **Do nothing (pass through)** if you want that numpad key to type normally.
- Click **Pause deck** in the top bar (or right-click the tray icon) to turn the whole deck off temporarily.

Num Deck finds numpad keys by their hardware scan code and the extended-key flag. For example, the top-row `/` and the numpad `/` share a scan code, but only the numpad one is treated as numpad input.

---

## Make every key yours

Open the **Deck** page and click a key on the layout. The panel on the right edits that key on the layer you are viewing. Every change saves automatically and works immediately.

- **Button label:** what the tile shows. Leave it empty to use the action name.
- **Action:** pick one of the types below.
- **Icon:** choose from 46 built-in vector icons.
- **Tile color:** ten colors, including **Theme accent**, which follows your theme.
- **Reset key:** put this one key back to its default for the current layer.

### Actions

| Action | What it does | Options |
| --- | --- | --- |
| **Open app or file** | Launches a program, document, or shortcut. | Path (Browse), optional arguments, run as administrator. |
| **Open folder** | Opens a folder in File Explorer. | Path or a `shell:` folder such as `shell:Downloads`, `shell:My Pictures`, or `shell:RecycleBinFolder`. |
| **Open website** | Opens a link in your default browser. | Address. `https://` is added if you leave it out. |
| **Run a command** | Runs a command line hidden through Command Prompt. | Command, run as administrator. Relative paths start in your user folder. |
| **Close all apps** | Asks every open app to close. Num Deck never closes itself. | Optional **Force close after 1.5 seconds** for apps that ignore the request. |
| **Show desktop** | Jumps to your desktop so you can see your wallpaper. Run it again to bring windows back. | None. |
| **Media control** | Play / Pause, Next track, Previous track, Stop, Volume up, Volume down, Mute. | Media command. |
| **Send hotkey** | Sends a key combination to the active app. | Ctrl / Alt / Shift / Win modifiers plus a key (A–Z, 0–9, F1–F12, arrows, editing keys, and more). |
| **Type text** | Types a snippet into the active app. | Multi-line text. |
| **System action** | Lock PC, Sleep, Shut down, Restart, Sign out, Task Manager, Take a screenshot, Windows Settings, Terminal. | System action. |
| **Do nothing (pass through)** | Leaves that key as its normal numpad key. | None. |

### Ideas to try

- Put your daily apps on 1–6 and keep 6 as **Close all apps** when you need a clean slate.
- Put **Show desktop** on 4 so one tap shows your wallpaper, and tap again to return.
- Switch Num Lock off and use the same keys for music: 4 previous, 5 play/pause, 6 next.
- Make a **Type text** key with your email address or a common reply.
- Send `Ctrl + Shift + Esc` with **Send hotkey**, or run `shutdown /s /t 60` with **Run a command** for a one-minute shutdown timer (cancel with `shutdown /a`).
- Launch a game or work app with arguments, for example `C:\Path\App.exe` with `--fullscreen`.

> **Close all apps** closes windows politely first, so browsers and editors may ask you to save. **Force close** can lose unsaved work. **Shut down**, **Restart**, and **Sign out** happen immediately. **Run as administrator** actions show a Windows permission prompt.

---

## Themes and appearance

Open **Settings → Theme**. Six presets are included:

- **Midnight** — deep navy with soft periwinkle
- **Graphite** — charcoal with warm orange
- **Ocean** — dark teal with bright cyan
- **Forest** — deep green with fresh mint
- **Blossom** — plum night with soft pink
- **Daylight** — clean light with indigo

Pick a preset, then fine-tune **Accent color**, **Background**, **Card surface**, and **Text color** with hex values, and adjust **Corner roundness** from 6 to 24. Colors update live across the window, the deck tiles, the action pop-up, and the tray menu. When you fine-tune a preset, the theme label changes to **Custom colors**.

---

## Closing, the tray, and performance

Num Deck is built as a native .NET WPF app, not as a bundled web browser. It uses one small background worker for key actions and starts its Num Lock status timer only while the window is visible.

- **Closing the window hides Num Deck in the system tray.** Your deck keeps working, and the tray icon stays available. Click the tray icon to reopen the window, or right-click it for **Pause deck**, **Settings**, and **Exit Num Deck**.
- **Exit Num Deck** stops the keyboard hook and closes the app completely.
- **Keep working when I close the window** is on by default. Turn it off in Settings if you want the close button to quit instead.
- **Start with Windows** is on by default and starts the app hidden in the tray. Turn it off whenever you like.
- **Start hidden in the tray** controls whether the automatic Windows startup opens the window or stays hidden. Opening Num Deck yourself always shows the window.
- **Show action confirmation** controls the small click-through pop-up at the bottom of the screen. It never takes focus.

Only one copy of Num Deck runs at a time. Launching it again brings the existing window to the front.

---

## Settings and backup

**Settings → Setup & backup** contains:

- **Open settings folder** — opens `%APPDATA%\Num Deck`.
- **Export setup** — saves all keys, both layers, theme, and behavior settings to a `.numdeck.json` file.
- **Import setup** — replaces your current setup with a previously exported file.
- **Reset everything** — puts keys, theme, and behavior back to the defaults.

Your setup is stored in `%APPDATA%\Num Deck\settings.json`. If the file is damaged, Num Deck backs it up as `settings.broken-<date>.json` and starts from defaults. Errors are written to `%APPDATA%\Num Deck\numdeck.log`.

No account, cloud service, or telemetry is used.

---

## Build from source

### Requirements

- .NET 8 SDK (Linux builds need `EnableWindowsTargeting`, which the build script sets)
- [NSIS](https://nsis.sourceforge.io/) 3 (`makensis`) to create the installer
- Python 3 with Pillow only if you want to regenerate the icons

### Checks and build

```bash
# Run the core checks (450 checks; runs on Linux, macOS, and Windows)
dotnet run --project tests/NumDeck.CoreChecks/NumDeck.CoreChecks.csproj

# Build NumDeck.exe and dist/Num Deck Setup.exe
./scripts/build.sh
```

`scripts/build.sh` publishes a self-contained, single-file `win-x64` executable and compiles `installer/NumDeck.nsi` into `dist/Num Deck Setup.exe`. You can override tools with `DOTNET=/path/to/dotnet` and `MAKENSIS=/path/to/makensis`.

On Windows, if NSIS is installed and `makensis` is on your `PATH`, the same script works from Git Bash or WSL. A manual publish is also possible:

```powershell
dotnet publish src/NumDeck/NumDeck.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o dist/publish
```

To regenerate the app and installer icons:

```bash
python tools/generate_icons.py
```

### Project layout

```text
src/NumDeck.Core/       Models, defaults, icons, themes, settings storage, JSON import/export
src/NumDeck/            WPF app: window, editor, settings, guide, tray, keyboard hook, actions
tests/NumDeck.CoreChecks/  Dependency-free checks for core logic and icon path data
installer/NumDeck.nsi   NSIS installer script
scripts/build.sh        Publish + installer build
tools/generate_icons.py Icon generator
dist/Num Deck Setup.exe Built installer
```

### How it works

- **`KeyboardHookService`** installs a `WH_KEYBOARD_LL` hook. It maps numpad keys by scan code plus the extended flag, skips injected events, passes modifier combinations through, picks the Numbers or Navigation layer from the live Num Lock state, and queues a cloned key binding. Key-up events for captured keys are swallowed so the active app never sees half a key press.
- **`ActionRunner`** executes queued actions in order on one background thread, so slow actions never block the keyboard hook.
- **`AppController`** owns settings, theme, hook, tray icon, toast window, and startup registration. Single-instance handling uses a named mutex and event.
- **`SettingsStore`** writes JSON atomically and normalizes missing or invalid values on load and import.

---

## Notes and limits

- Windows 10 or Windows 11, 64-bit. The app is self-contained and does not need a separate .NET install.
- The installer is unsigned, so SmartScreen may warn on first run.
- A physical **Num Lock key** is the layer switch. On laptops without one, use your keyboard's Num Lock/Fn key or the Windows on-screen keyboard.
- Fullscreen exclusive games can block `Win + D` (Show desktop), the Windows key, or simulated input. Windowed and borderless games work normally.
- **Close all apps** cannot close elevated apps that refuse a normal close request unless Num Deck also runs elevated. **Force close** does not kill Windows shell processes or Num Deck itself.
- Num Deck does not remap the Num Lock key, the top number row, or the dedicated navigation cluster.
- The app was built and checked on Linux using the Windows targeting pack. The UI needs a real Windows run for visual review and key-hook testing.
