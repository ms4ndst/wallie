# Wallie

A lightweight Windows 11 wallpaper manager that lives in the system tray. Set wallpaper folders, cycle through random wallpapers, browse your image collection, and control how wallpapers are displayed — all from a tray icon.

---

## Table of Contents

- [Features](#features)
- [Screenshots](#screenshots)
- [Requirements](#requirements)
- [Installation](#installation)
- [Running Wallie](#running-wallie)
- [Usage](#usage)
  - [Tray Menu](#tray-menu)
  - [Settings Window](#settings-window)
  - [Browser Window](#browser-window)
- [Wallpaper Fit Modes](#wallpaper-fit-modes)
- [Configuration File](#configuration-file)
- [Project Structure](#project-structure)
- [How It Works](#how-it-works)
  - [Threading Model](#threading-model)
  - [Setting Wallpapers on Windows](#setting-wallpapers-on-windows)
  - [Fit Mode Registry Keys](#fit-mode-registry-keys)
- [Running on Startup](#running-on-startup)
- [Troubleshooting](#troubleshooting)

---

## Features

- **System tray icon** — Wallie runs silently in the background with no taskbar window.
- **Next Random Wallpaper** — Instantly cycle to a random image from your configured folders. Will not repeat the same wallpaper twice in a row.
- **Browse & Select** — Open a visual browser showing all images in a folder with a live preview pane. Click once to preview, then apply.
- **Settings** — Add or remove wallpaper source folders. Change the display style (Fill, Fit, Stretch, Center, Tile, Span).
- **Persistent config** — All settings are saved to `config.json` and restored on next launch.
- **Recursive folder scanning** — All subfolders within a wallpaper folder are scanned automatically.
- **Supported formats** — JPG, JPEG, PNG, BMP, WEBP, TIFF.

---

## Screenshots

> The tray icon appears in the Windows notification area (bottom-right corner of the taskbar). Right-click it to open the menu.

```
┌─────────────────────────────┐
│  Next Random Wallpaper      │
│  Browse & Select...         │
│  Settings...                │
│ ─────────────────────────── │
│  Exit                       │
└─────────────────────────────┘
```

---

## Requirements

| Requirement | Version |
|-------------|---------|
| Windows     | 10 / 11 |
| Python      | 3.10 or newer |
| pystray     | 0.19 or newer |
| Pillow      | 9.0 or newer |

> **Note:** `tkinter` is included with the standard CPython Windows installer. No separate install is needed.

---

## Installation

### 1. Clone or download the repository

```bash
git clone https://github.com/yourname/wallie.git
cd wallie
```

Or download and extract the ZIP, then open a terminal in the `wallie` folder.

### 2. (Optional) Create a virtual environment

Using a virtual environment keeps Wallie's dependencies isolated from other Python projects.

```bash
python -m venv .venv
.venv\Scripts\activate
```

### 3. Install dependencies

```bash
pip install -r requirements.txt
```

This installs:

- **pystray** — Creates and manages the Windows system tray icon.
- **Pillow** — Image processing library used for generating the tray icon and rendering wallpaper previews in the browser.

Both `ctypes` and `winreg` — used to apply wallpapers and write registry values — are part of Python's standard library and require no installation.

---

## Running Wallie

```bash
python wallie.py
```

A small landscape icon will appear in the Windows system tray (notification area). Right-click it to open the menu.

To run without a console window appearing, you can use `pythonw.exe` instead:

```bash
pythonw wallie.py
```

---

## Usage

### Tray Menu

Right-click the Wallie tray icon to open the menu.

| Menu Item | Description |
|-----------|-------------|
| **Next Random Wallpaper** | Picks a random image from all configured wallpaper folders and sets it as the desktop wallpaper immediately. Will not select the same image that is currently set. |
| **Browse & Select…** | Opens the wallpaper browser window where you can navigate folders, preview images, and manually select a wallpaper. |
| **Settings…** | Opens the settings window to manage wallpaper folders and display style. |
| **Exit** | Stops the tray icon and closes the application. |

---

### Settings Window

Open via **Settings…** from the tray menu.

**Wallpaper Folders**

The folder list shows all directories Wallie will scan for wallpapers. Subfolders are scanned recursively, so adding a top-level `Wallpapers` folder is enough — all images nested inside it will be included.

| Button | Action |
|--------|--------|
| **Add Folder…** | Opens a folder picker dialog. The selected folder is added to the list. |
| **Remove Selected** | Removes the currently highlighted folder from the list. |

**Wallpaper Style**

A dropdown to control how the image is displayed on the desktop. See [Wallpaper Fit Modes](#wallpaper-fit-modes) for details.

Click **Save** to apply and persist changes, or **Cancel** to discard them.

---

### Browser Window

Open via **Browse & Select…** from the tray menu.

- **Folder dropdown** — Select from your configured wallpaper folders, or click **Browse…** to navigate to any folder on your system.
- **Image list** — All supported image files in the selected folder **and all its subfolders** are listed on the left. Files inside subfolders are shown with their relative path (e.g., `nature/mountains/alps.jpg`) so you can see at a glance where each image lives. Click any entry to load a preview.
- **Preview pane** — A scaled preview of the selected image is shown on the right. The image is resized to fit the preview area without stretching.
- **Set as Wallpaper** — Applies the currently previewed image using the fit mode configured in Settings.

> The Browser window does not close after applying a wallpaper, so you can quickly try several images before settling on one.

---

## Wallpaper Fit Modes

| Mode | Description |
|------|-------------|
| **Fill** | Scales the image so it covers the entire screen. Crops edges if the aspect ratio does not match. This is the default and works best for most wallpapers. |
| **Fit** | Scales the image so it fits entirely within the screen. Leaves black bars on the sides or top/bottom if the aspect ratio does not match. |
| **Stretch** | Stretches the image to exactly fill the screen, ignoring the original aspect ratio. May distort the image. |
| **Center** | Displays the image at its original resolution, centered on the screen. Does not scale. Works best for images that are the same resolution as your display. |
| **Tile** | Repeats the image like a tile pattern to fill the screen. Useful for small textures or patterns. |
| **Span** | Stretches the image across all monitors as a single panoramic wallpaper. Useful for ultrawide setups or dual-monitor configurations. |

---

## Configuration File

Wallie stores its settings in `config.json`, located in the same directory as `wallie.py`. This file is created automatically on first run (or first save from Settings).

**Example `config.json`:**

```json
{
  "folders": [
    "C:/Users/yourname/Pictures/Wallpapers",
    "D:/Photos/Landscapes"
  ],
  "fit_mode": "fill",
  "last_wallpaper": "C:/Users/yourname/Pictures/Wallpapers/mountain.jpg"
}
```

| Key | Type | Description |
|-----|------|-------------|
| `folders` | list of strings | Absolute paths to wallpaper source folders. |
| `fit_mode` | string | One of: `fill`, `fit`, `stretch`, `center`, `tile`, `span`. |
| `last_wallpaper` | string | Path to the most recently applied wallpaper. Used to avoid repeating the same image when cycling. |

You can edit this file manually if needed. Wallie reads it fresh each time an action is triggered.

---

## Project Structure

```
wallie/
├── wallie.py               # Entry point. Starts the hidden tkinter root and tray thread.
├── tray.py                 # Tray icon, menu definition, and action dispatch.
├── wallpaper.py            # Wallpaper setting via ctypes/winreg. Image collection and random selection.
├── config.py               # WallieConfig dataclass. load_config() and save_config() functions.
├── requirements.txt        # Python dependencies (pystray, Pillow).
├── config.json             # Runtime-generated. Stores user settings.
├── start_wallie.vbs        # Silent launcher (no console window). Used by the startup shortcut.
├── install_startup.bat     # Adds Wallie to the Windows Startup folder (run once).
├── uninstall_startup.bat   # Removes Wallie from the Windows Startup folder.
├── assets/
│   └── icon.png            # Optional. Custom 64×64 tray icon. Auto-generated if absent.
└── ui/
    ├── __init__.py
    ├── settings.py         # Settings Toplevel window.
    └── browser.py          # Wallpaper browser Toplevel window (recursive subfolder scan).
```

---

## How It Works

### Threading Model

Wallie uses two threads:

1. **Main thread** — Runs a hidden `tkinter` root window (`root.withdraw()`). The `tkinter` event loop (`root.mainloop()`) must own the main thread on Windows; calling tkinter from any other thread causes crashes or silent failures.

2. **Tray thread** — A daemon thread runs `pystray`'s `icon.run()`, which starts the Win32 message pump for the notification area icon. This thread blocks for the lifetime of the app.

When the user clicks a tray menu item, the callback runs on the tray thread. To safely open a tkinter window, the callback uses `root.after(0, fn)` to schedule the window-open function on the main thread. This is the only reliable way to mix `pystray` and `tkinter` on Windows.

```
Tray thread (pystray)          Main thread (tkinter)
─────────────────────          ─────────────────────
user clicks "Settings"
  → on_settings() called
  → root.after(0, open_settings)  →  open_settings() runs
                                     Toplevel window created ✓
```

### Setting Wallpapers on Windows

Windows exposes two mechanisms for changing the desktop wallpaper:

1. **Registry** — `HKEY_CURRENT_USER\Control Panel\Desktop` stores the display style via `WallpaperStyle` and `TileWallpaper` string values. These must be written **before** the API call, otherwise Windows applies the change with the old style.

2. **Win32 API** — `SystemParametersInfoW` with the flag `SPI_SETDESKWALLPAPER` (0x0014) tells the Desktop Window Manager to reload and apply the wallpaper. The flags `SPIF_UPDATEINIFILE | SPIF_SENDCHANGE` ensure the change is persisted and broadcast to all running applications.

```python
ctypes.windll.user32.SystemParametersInfoW(
    0x0014,   # SPI_SETDESKWALLPAPER
    0,
    "C:/path/to/image.jpg",
    0x01 | 0x02  # SPIF_UPDATEINIFILE | SPIF_SENDCHANGE
)
```

### Fit Mode Registry Keys

The display style is stored as two string values in the registry:

| Mode     | `WallpaperStyle` | `TileWallpaper` |
|----------|-----------------|-----------------|
| Fill     | `10`            | `0`             |
| Fit      | `6`             | `0`             |
| Stretch  | `2`             | `0`             |
| Center   | `1`             | `0`             |
| Tile     | `1`             | `1`             |
| Span     | `22`            | `0`             |

---

## Running on Startup

Wallie includes three scripts to manage automatic startup:

| Script | Purpose |
|--------|---------|
| `start_wallie.vbs` | Silent launcher — runs Wallie with no console window. |
| `install_startup.bat` | Adds Wallie to the Windows Startup folder (run once). |
| `uninstall_startup.bat` | Removes Wallie from the Windows Startup folder. |

### Automatic install (recommended)

Double-click `install_startup.bat`. It creates a shortcut in your Windows Startup folder that points to `start_wallie.vbs`. From the next login onwards, Wallie will start silently in the background with no console window.

To stop Wallie from starting automatically, double-click `uninstall_startup.bat`.

### How the silent launcher works

`start_wallie.vbs` uses `WScript.Shell` to run `pythonw.exe wallie.py` with window style `0` (hidden). This means no console window flashes up at login. The script resolves its own directory at runtime, so it works correctly regardless of where the wallie folder is placed on your system.

```vbscript
oShell.Run "pythonw """ & strDir & "\wallie.py""", 0, False
```

### Manual startup — Task Scheduler (alternative)

If you prefer Task Scheduler over the Startup folder (e.g., to run before the desktop finishes loading):

1. Open **Task Scheduler** and create a new Basic Task.
2. Set the trigger to **At log on**.
3. Set the action to **Start a program**:
   - Program: `wscript.exe`
   - Arguments: `/b "C:\full\path\to\wallie\start_wallie.vbs"`
   - Start in: full path to the `wallie` folder
4. In the **Conditions** tab, uncheck "Start only if the computer is on AC power."

---

## Troubleshooting

**The tray icon does not appear**

- Make sure `pystray` and `Pillow` are installed: `pip install pystray Pillow`
- Check that no other instance of Wallie is already running (Task Manager → Python processes).

**"Next Random Wallpaper" shows a warning about no folders**

- Open **Settings…** and add at least one folder containing image files.

**The wallpaper changes but the style (fill/fit/etc.) is wrong**

- Open **Settings…**, change the style to the desired option, click **Save**, then apply the wallpaper again.
- Note: Windows may take a moment to refresh the desktop after the registry write.

**Preview images appear blank in the browser**

- This is a known Python/tkinter garbage collection issue. Wallie stores the `PhotoImage` object to prevent this. If it still occurs, try resizing the browser window to force a redraw.

**Wallie crashes on startup with a tkinter error**

- Verify your Python installation includes tkinter by running: `python -m tkinter`
- A small test window should appear. If it does not, reinstall Python and ensure the **tcl/tk** component is selected during installation.

**Images in subfolders are not found**

- Both the random picker and the browser scan recursively using `Path.rglob("*")`, so all nested subfolders are included automatically. Verify the top-level folder path in Settings is correct and that the folder is accessible (not on a disconnected network drive).
