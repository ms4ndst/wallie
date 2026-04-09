import json
from pathlib import Path
from dataclasses import dataclass, field, asdict

CONFIG_PATH = Path(__file__).parent / "config.json"

FIT_MODES = ["fill", "fit", "stretch", "center", "tile", "span"]

FIT_MODE_LABELS = {
    "fill":    "Fill",
    "fit":     "Fit",
    "stretch": "Stretch",
    "center":  "Center",
    "tile":    "Tile",
    "span":    "Span",
}


@dataclass
class WallieConfig:
    folders: list = field(default_factory=list)
    fit_mode: str = "fill"
    last_wallpaper: str = ""


def load_config() -> WallieConfig:
    if CONFIG_PATH.exists():
        try:
            data = json.loads(CONFIG_PATH.read_text(encoding="utf-8"))
            return WallieConfig(
                folders=data.get("folders", []),
                fit_mode=data.get("fit_mode", "fill"),
                last_wallpaper=data.get("last_wallpaper", ""),
            )
        except Exception:
            pass
    return WallieConfig()


def save_config(config: WallieConfig) -> None:
    CONFIG_PATH.write_text(
        json.dumps(asdict(config), indent=2, ensure_ascii=False),
        encoding="utf-8",
    )
