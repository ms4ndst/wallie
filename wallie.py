"""
Wallie — Windows 11 system tray wallpaper manager
Run: python wallie.py
"""
import sys
import tkinter as tk

from config import load_config
from tray import TrayApp


def main() -> None:
    # Hidden tkinter root owns the main thread
    root = tk.Tk()
    root.withdraw()
    root.title("Wallie")

    # Single-element list so tray + UI always share the same mutable config
    config_ref = [load_config()]

    tray = TrayApp(root, config_ref)
    tray.start_thread()

    try:
        root.mainloop()
    except KeyboardInterrupt:
        pass
    sys.exit(0)


if __name__ == "__main__":
    main()
