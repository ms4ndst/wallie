import tkinter as tk
from tkinter import ttk, filedialog

from config import FIT_MODES, FIT_MODE_LABELS, save_config


def open_settings(root: tk.Tk, config_ref: list) -> None:
    cfg = config_ref[0]

    win = tk.Toplevel(root)
    win.title("Wallie — Settings")
    win.geometry("520x420")
    win.resizable(False, False)
    win.wm_attributes("-topmost", True)
    win.grab_set()
    win.focus_force()

    # ---- Folders label ----
    tk.Label(win, text="Wallpaper Folders", font=("Segoe UI", 10, "bold")).pack(
        anchor="w", padx=14, pady=(12, 0)
    )

    # ---- Folder list ----
    list_frame = tk.Frame(win)
    list_frame.pack(fill="both", expand=True, padx=14, pady=(4, 0))

    sb = tk.Scrollbar(list_frame, orient="vertical")
    sb.pack(side="right", fill="y")

    folder_lb = tk.Listbox(
        list_frame,
        yscrollcommand=sb.set,
        selectmode=tk.SINGLE,
        activestyle="dotbox",
        height=10,
        font=("Segoe UI", 9),
    )
    folder_lb.pack(side="left", fill="both", expand=True)
    sb.config(command=folder_lb.yview)

    for f in cfg.folders:
        folder_lb.insert(tk.END, f)

    # ---- Add / Remove buttons ----
    btn_row = tk.Frame(win)
    btn_row.pack(fill="x", padx=14, pady=4)

    def add_folder():
        path = filedialog.askdirectory(title="Select Wallpaper Folder", parent=win)
        if path and path not in folder_lb.get(0, tk.END):
            folder_lb.insert(tk.END, path)

    def remove_folder():
        sel = folder_lb.curselection()
        if sel:
            folder_lb.delete(sel[0])

    tk.Button(btn_row, text="Add Folder…", width=12, command=add_folder).pack(side="left", padx=(0, 4))
    tk.Button(btn_row, text="Remove Selected", width=14, command=remove_folder).pack(side="left")

    # ---- Fit mode ----
    style_row = tk.Frame(win)
    style_row.pack(fill="x", padx=14, pady=(8, 0))

    tk.Label(style_row, text="Wallpaper Style:", font=("Segoe UI", 9)).pack(side="left")

    fit_var = tk.StringVar(value=cfg.fit_mode)
    fit_labels = [FIT_MODE_LABELS[m] for m in FIT_MODES]
    fit_combo = ttk.Combobox(
        style_row,
        textvariable=fit_var,
        values=fit_labels,
        state="readonly",
        width=12,
    )
    fit_combo.pack(side="left", padx=8)

    # Map label back to key on selection
    label_to_key = {v: k for k, v in FIT_MODE_LABELS.items()}

    # ---- Save / Cancel ----
    bottom = tk.Frame(win)
    bottom.pack(fill="x", padx=14, pady=12, side="bottom")

    def save():
        cfg.folders = list(folder_lb.get(0, tk.END))
        cfg.fit_mode = label_to_key.get(fit_var.get(), "fill")
        config_ref[0] = cfg
        save_config(cfg)
        win.destroy()

    tk.Button(bottom, text="Save", width=10, command=save).pack(side="right", padx=(4, 0))
    tk.Button(bottom, text="Cancel", width=10, command=win.destroy).pack(side="right")
