import ctypes
import random
import winreg
from pathlib import Path

IMAGE_EXTENSIONS = {".jpg", ".jpeg", ".png", ".bmp", ".webp", ".tiff"}

SPI_SETDESKWALLPAPER = 0x0014
SPIF_UPDATEINIFILE = 0x01
SPIF_SENDCHANGE = 0x02

# WallpaperStyle, TileWallpaper
_REGISTRY_VALUES = {
    "fill":    ("10", "0"),
    "fit":     ("6",  "0"),
    "stretch": ("2",  "0"),
    "center":  ("1",  "0"),
    "tile":    ("1",  "1"),
    "span":    ("22", "0"),
}


def set_wallpaper(image_path: str, fit_mode: str = "fill") -> None:
    style, tile = _REGISTRY_VALUES.get(fit_mode, ("10", "0"))
    key = winreg.OpenKey(
        winreg.HKEY_CURRENT_USER,
        r"Control Panel\Desktop",
        0,
        winreg.KEY_SET_VALUE,
    )
    winreg.SetValueEx(key, "WallpaperStyle", 0, winreg.REG_SZ, style)
    winreg.SetValueEx(key, "TileWallpaper", 0, winreg.REG_SZ, tile)
    winreg.CloseKey(key)

    ctypes.windll.user32.SystemParametersInfoW(
        SPI_SETDESKWALLPAPER, 0, image_path,
        SPIF_UPDATEINIFILE | SPIF_SENDCHANGE,
    )


def collect_images(folders: list) -> list:
    images = []
    for folder in folders:
        p = Path(folder)
        if p.is_dir():
            for f in p.rglob("*"):
                if f.suffix.lower() in IMAGE_EXTENSIONS:
                    images.append(str(f))
    return images


def pick_random(folders: list, exclude: str = "") -> str | None:
    images = collect_images(folders)
    if not images:
        return None
    if len(images) > 1 and exclude in images:
        images.remove(exclude)
    return random.choice(images)
