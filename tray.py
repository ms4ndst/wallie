import threading
from pathlib import Path

import pystray
from PIL import Image, ImageDraw


def _make_icon_image() -> Image.Image:
    icon_path = Path(__file__).parent / "assets" / "icon.png"
    if icon_path.exists():
        return Image.open(icon_path).resize((64, 64))

    # Generate a simple landscape icon
    img = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Sky
    d.rectangle([0, 0, 63, 63], fill=(30, 120, 210))
    # Sun
    d.ellipse([6, 6, 22, 22], fill=(255, 220, 50))
    # Hills
    d.polygon([(0, 48), (18, 28), (36, 44), (52, 30), (63, 40), (63, 63), (0, 63)], fill=(40, 160, 70))
    # White border
    d.rectangle([0, 0, 63, 63], outline=(255, 255, 255), width=2)
    return img


class TrayApp:
    def __init__(self, root, config_ref: list):
        # config_ref is a single-element list so we always read the latest config
        self.root = root
        self.config_ref = config_ref
        self.icon: pystray.Icon | None = None

    # ------------------------------------------------------------------ menu actions
    def _dispatch(self, fn):
        """Marshal a callback to the tkinter main thread."""
        self.root.after(0, fn)

    def on_next(self, icon, item):
        self._dispatch(self._do_next)

    def on_browse(self, icon, item):
        self._dispatch(self._do_browse)

    def on_settings(self, icon, item):
        self._dispatch(self._do_settings)

    def on_exit(self, icon, item):
        self._dispatch(self._do_exit)

    # ------------------------------------------------------------------ actions
    def _do_next(self):
        from config import save_config
        import wallpaper as wp
        cfg = self.config_ref[0]
        chosen = wp.pick_random(cfg.folders, cfg.last_wallpaper)
        if chosen:
            wp.set_wallpaper(chosen, cfg.fit_mode)
            cfg.last_wallpaper = chosen
            save_config(cfg)
        else:
            import tkinter.messagebox as mb
            mb.showwarning("Wallie", "No wallpaper folders configured.\nAdd folders in Settings.")

    def _do_browse(self):
        from ui.browser import open_browser
        open_browser(self.root, self.config_ref)

    def _do_settings(self):
        from ui.settings import open_settings
        open_settings(self.root, self.config_ref)

    def _do_exit(self):
        if self.icon:
            self.icon.stop()
        self.root.quit()

    # ------------------------------------------------------------------ run
    def run(self):
        menu = pystray.Menu(
            pystray.MenuItem("Next Random Wallpaper", self.on_next),
            pystray.MenuItem("Browse & Select...", self.on_browse),
            pystray.MenuItem("Settings...", self.on_settings),
            pystray.Menu.SEPARATOR,
            pystray.MenuItem("Exit", self.on_exit),
        )
        self.icon = pystray.Icon("wallie", _make_icon_image(), "Wallie", menu)
        self.icon.run()

    def start_thread(self):
        t = threading.Thread(target=self.run, daemon=True, name="wallie-tray")
        t.start()
        return t
