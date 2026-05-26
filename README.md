# Wallie

<div align="center">

**A lightweight, elegant wallpaper manager for Windows 11**

Built with C# and WPF • Catppuccin Mocha Design System • System Tray Integration

[Features](#-features) • [Installation](#-installation) • [Usage](#-usage) • [Building](#-building-from-source) • [Documentation](#-documentation)

</div>

---

## 📖 Overview

Wallie is a minimalist wallpaper manager that lives quietly in your system tray, giving you instant access to your wallpaper collection. Set multiple source folders, cycle through random wallpapers with a single click, or browse your entire collection with a beautiful preview interface.

Originally built as a Python application, Wallie has been completely rewritten in C# to provide native Windows integration, better performance, and professional MSIX packaging for clean installation and uninstallation.

---

## ✨ Features

### Core Functionality
- **🖼️ Next Random Wallpaper** — Cycle through your collection with one click; never shows the same image twice in a row
- **🔍 Visual Browser** — Browse all images in a folder with live preview and instant application
- **⚙️ Flexible Settings** — Add multiple source folders, choose from 6 display modes (Fill, Fit, Stretch, Center, Tile, Span)
- **🚀 Start with Windows** — Optionally launch automatically on system startup
- **💾 Persistent Configuration** — All settings saved automatically to `%LocalAppData%\Wallie\config.json`

### Technical Highlights
- **System Tray Integration** — Runs silently in the background with no taskbar window
- **Recursive Scanning** — Automatically includes all subfolders in your wallpaper directories
- **Multiple Formats** — Supports JPG, JPEG, PNG, BMP, WEBP, and TIFF
- **MSIX Packaging** — Professional installer with clean uninstallation
- **Catppuccin Mocha** — Beautiful, carefully crafted dark theme throughout the UI

---

## 🎨 Design Philosophy

Wallie embraces the **Catppuccin Mocha** design system, featuring:
- **Consistent Color Palette** — Carefully selected colors for UI elements, actions, and states
- **Smooth Interactions** — Intuitive hover states and responsive controls
- **Dark-First Design** — Easy on the eyes during extended use
- **Typography** — Clean Inter font for UI elements, JetBrains Mono for technical content

---

## 🚀 Installation

### Quick Install (Recommended)

1. **Download the latest release**
   - Get `Wallie.msix` and `Wallie.cer` from the [releases page](#) or build folder

2. **Trust the certificate** (first-time only, requires administrator):
   ```powershell
   Import-Certificate -FilePath Wallie.cer -CertStoreLocation Cert:\LocalMachine\Root
   ```

3. **Install the MSIX package**:
   ```powershell
   Add-AppxPackage -Path Wallie.msix
   ```

4. **Launch Wallie** from the Start menu

### Requirements

- **Runtime:** Windows 10 (version 1809+) or Windows 11
- **Build:** .NET 8 SDK, Windows 10/11 SDK (for building from source)

---

## 💡 Usage

### First Launch

1. Look for the **Wallie** icon in your system tray (bottom-right corner)
2. Right-click the icon to open the context menu
3. Select **Settings...** to configure your wallpaper folders

### Tray Menu

**Right-click the tray icon** to access:

- **Next Random Wallpaper** (⭐ Default action) — Instantly switch to a random image
- **Browse & Select...** — Open the visual browser
- **Settings...** — Configure folders and preferences
- **Exit** — Close Wallie

**Double-click the tray icon** to quickly change wallpaper (same as "Next Random Wallpaper").

### Settings Window

**Wallpaper Folders:**
- Click **Add Folder...** to select directories containing wallpapers
- Click **Remove Selected** to remove a folder from the list
- All subfolders are scanned automatically

**Wallpaper Style:**
- **Fill** (Default) — Fills the screen, cropping if necessary
- **Fit** — Fits the entire image, adding letterboxing if needed
- **Stretch** — Stretches to fill the screen (may distort aspect ratio)
- **Center** — Centers the image at its original size
- **Tile** — Repeats the image as tiles
- **Span** — Spans the image across multiple monitors

**Start with Windows:**
- Check this box to launch Wallie automatically when Windows starts
- Uses a registry entry in `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`

### Browser Window

1. **Select a folder** from the dropdown menu
2. **Click an image** in the list to preview it
3. **Click "Apply Wallpaper"** to set it as your background
   - The wallpaper applies instantly and the window closes

---

## 🛠️ Building from Source

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Windows 10/11 SDK](https://developer.microsoft.com/windows/downloads/windows-sdk/) (for MSIX packaging)
- Git (for cloning the repository)

### Build Commands

```batch
# Clone the repository
git clone https://github.com/yourusername/wallie.git
cd wallie

# Debug build
build.bat

# Release build
build.bat release

# Create signed MSIX package
build.bat msix

# Clean build artifacts
build.bat clean
```

### MSIX Packaging

The first MSIX build automatically creates a self-signed certificate:
- **Wallie.pfx** — Private key (keep secret, gitignored)
- **Wallie.cer** — Public certificate (distribute to users)
- Default password: `Wallie!dev`

To recreate the certificate:
```batch
recreate-cert.bat
```

For detailed build documentation, see [BUILD-MSIX.md](BUILD-MSIX.md).

---

## 📖 Documentation

- **[README-CSHARP.md](README-CSHARP.md)** — Complete user guide with troubleshooting
- **[BUILD-MSIX.md](BUILD-MSIX.md)** — MSIX packaging process and certificate management

---

## 📂 Project Structure

```
Wallie/
├── Wallie.sln                  # Visual Studio solution
├── Wallie.Core/                # Core library
│   ├── ConfigManager.cs        # Configuration persistence
│   ├── WallpaperManager.cs     # Windows wallpaper API
│   └── StartupManager.cs       # Start with Windows registry management
├── Wallie.App/                 # WPF application
│   ├── App.xaml                # Application entry point
│   ├── MainWindow.xaml         # Hidden main window + system tray
│   ├── Views/
│   │   ├── SettingsWindow.xaml # Settings dialog
│   │   └── BrowserWindow.xaml  # Image browser with preview
│   ├── Themes/
│   │   └── Catppuccin.xaml     # Catppuccin Mocha color system
│   ├── Assets/                 # MSIX logos and icons (auto-generated)
│   └── Package.appxmanifest    # MSIX manifest
├── scripts/
│   ├── build-all.ps1           # Full MSIX build pipeline
│   ├── build-msix.ps1          # MSIX packaging script
│   ├── create-certificate.ps1  # Self-signed certificate generator
│   ├── generate-assets.ps1     # Placeholder asset generator
│   └── generate-icon.ps1       # Tray icon generator
├── build.bat                   # Build wrapper script
├── recreate-cert.bat           # Certificate recreation helper
└── dist/                       # Build output (gitignored)
```

---

## 🎯 Roadmap

Future enhancements being considered:

- [ ] Wallpaper scheduling (time-based automatic changes)
- [ ] Favorites/collections system
- [ ] Multiple monitor individual control
- [ ] Slideshow mode with customizable intervals
- [ ] Image filters and effects
- [ ] Wallpaper download from online sources
- [ ] Context menu thumbnail previews

---

## 🤝 Contributing

Contributions are welcome! Whether it's bug reports, feature requests, or code contributions, feel free to open an issue or pull request.

### Development Setup

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/amazing-feature`
3. Make your changes and test thoroughly
4. Commit with clear messages: `git commit -m 'Add amazing feature'`
5. Push to your fork: `git push origin feature/amazing-feature`
6. Open a Pull Request

---

## 📝 License

**MIT License**

Copyright (c) 2026 Wallie Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

---

## 🙏 Credits & Acknowledgments

### Design System
- **[Catppuccin](https://github.com/catppuccin/catppuccin)** — The soothing pastel theme that powers Wallie's beautiful UI
  - Mocha flavor for the default dark theme
  - Carefully crafted color palette for excellent readability and aesthetics

### Libraries & Dependencies
- **[H.NotifyIcon.Wpf](https://github.com/HavenDV/H.NotifyIcon)** — System tray icon implementation for WPF
- **[CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)** — MVVM helpers and utilities
- **[.NET 8](https://dotnet.microsoft.com/)** — Microsoft's cross-platform development framework
- **[Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)** — Modern Windows development platform

### Typography
- **[Inter](https://rsms.me/inter/)** — UI font family by Rasmus Andersson
- **[JetBrains Mono](https://www.jetbrains.com/lp/mono/)** — Monospace font for code and technical content

### Inspiration
- Original **Wallie Python implementation** — The proof-of-concept that validated the idea
- **[meeting-reminder-win](https://github.com/yourusername/meeting-reminder-win)** — Reference project for MSIX packaging patterns

### Tools
- **[Visual Studio](https://visualstudio.microsoft.com/)** / **[VS Code](https://code.visualstudio.com/)** — Development environments
- **[Windows SDK](https://developer.microsoft.com/windows/downloads/windows-sdk/)** — For makeappx.exe and signtool.exe
- **[Git](https://git-scm.com/)** — Version control

---

## 📧 Support

Having issues or questions?

- 📖 Check the [documentation](README-CSHARP.md) and [troubleshooting guide](README-CSHARP.md#troubleshooting)
- 🐛 [Open an issue](https://github.com/yourusername/wallie/issues) for bug reports
- 💡 [Start a discussion](https://github.com/yourusername/wallie/discussions) for feature ideas
- ⭐ Star the project if you find it useful!

---

<div align="center">

**Made with ❤️ and powered by Catppuccin Mocha**

*Wallie • Simple • Beautiful • Functional*

</div>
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
