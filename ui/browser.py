import tkinter as tk
from tkinter import ttk, filedialog, messagebox
from pathlib import Path

from PIL import Image, ImageTk

from config import save_config
import wallpaper as wp

IMAGE_EXTENSIONS = {".jpg", ".jpeg", ".png", ".bmp", ".webp", ".tiff"}

PREVIEW_W, PREVIEW_H = 460, 340


def open_browser(root: tk.Tk, config_ref: list) -> None:
    cfg = config_ref[0]

    win = tk.Toplevel(root)
    win.title("Wallie — Browse Wallpapers")
    win.geometry("760x520")
    win.resizable(True, True)
    win.wm_attributes("-topmost", True)
    win.focus_force()

    # ---- Top bar: folder selector ----
    top = tk.Frame(win)
    top.pack(fill="x", padx=10, pady=(8, 4))

    tk.Label(top, text="Folder:").pack(side="left")

    folder_var = tk.StringVar()
    folder_combo = ttk.Combobox(top, textvariable=folder_var, values=cfg.folders, width=38)
    folder_combo.pack(side="left", padx=6)

    # ---- Main area: list + preview ----
    main = tk.Frame(win)
    main.pack(fill="both", expand=True, padx=10, pady=4)

    # Left: image list
    lf = tk.Frame(main, width=220)
    lf.pack(side="left", fill="y")
    lf.pack_propagate(False)

    sb = tk.Scrollbar(lf)
    sb.pack(side="right", fill="y")

    image_lb = tk.Listbox(
        lf,
        yscrollcommand=sb.set,
        activestyle="dotbox",
        font=("Segoe UI", 9),
        selectmode=tk.SINGLE,
    )
    image_lb.pack(fill="both", expand=True)
    sb.config(command=image_lb.yview)

    # Right: preview
    pf = tk.Frame(main, bg="#1c1c2e")
    pf.pack(side="left", fill="both", expand=True, padx=(6, 0))

    preview_lbl = tk.Label(pf, bg="#1c1c2e", fg="#666", text="Select an image to preview")
    preview_lbl.pack(fill="both", expand=True)

    # Keep photo ref alive
    _state = {"photo": None, "images": [], "current": None}

    def load_folder(folder: str) -> None:
        image_lb.delete(0, tk.END)
        _state["images"] = []
        _state["current"] = None
        p = Path(folder)
        if not p.is_dir():
            return
        files = sorted(
            f for f in p.rglob("*") if f.suffix.lower() in IMAGE_EXTENSIONS
        )
        for f in files:
            _state["images"].append(str(f))
            # Show relative path so subfolders are visible in the list
            image_lb.insert(tk.END, str(f.relative_to(p)))

    def show_preview(path: str) -> None:
        try:
            img = Image.open(path)
            img.thumbnail((PREVIEW_W, PREVIEW_H), Image.LANCZOS)
            photo = ImageTk.PhotoImage(img)
            _state["photo"] = photo  # prevent GC
            preview_lbl.config(image=photo, text="")
        except Exception as exc:
            preview_lbl.config(image="", text=f"Cannot preview:\n{exc}")

    def on_select(event=None) -> None:
        sel = image_lb.curselection()
        if not sel:
            return
        path = _state["images"][sel[0]]
        _state["current"] = path
        show_preview(path)

    def on_folder_selected(event=None) -> None:
        load_folder(folder_var.get())

    def browse_folder() -> None:
        path = filedialog.askdirectory(title="Select Folder", parent=win)
        if path:
            folder_var.set(path)
            load_folder(path)

    def apply_wallpaper() -> None:
        path = _state["current"]
        if not path:
            messagebox.showinfo("Wallie", "Select an image first.", parent=win)
            return
        cfg = config_ref[0]
        wp.set_wallpaper(path, cfg.fit_mode)
        cfg.last_wallpaper = path
        config_ref[0] = cfg
        save_config(cfg)

    image_lb.bind("<<ListboxSelect>>", on_select)
    folder_combo.bind("<<ComboboxSelected>>", on_folder_selected)

    tk.Button(top, text="Browse…", command=browse_folder).pack(side="left", padx=2)
    tk.Button(top, text="Load", command=on_folder_selected).pack(side="left", padx=2)

    # ---- Bottom bar ----
    bottom = tk.Frame(win)
    bottom.pack(fill="x", padx=10, pady=(4, 8))

    tk.Button(
        bottom, text="Set as Wallpaper", width=16, command=apply_wallpaper
    ).pack(side="right", padx=(4, 0))
    tk.Button(bottom, text="Close", width=10, command=win.destroy).pack(side="right")

    # Pre-load first folder if available
    if cfg.folders:
        folder_var.set(cfg.folders[0])
        load_folder(cfg.folders[0])
        # Update combobox values in case config changed since last open
        folder_combo["values"] = cfg.folders
