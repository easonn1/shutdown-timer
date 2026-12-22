#!/usr/bin/env python3
"""定时关机。命令行不依赖桌面或 Tk。"""
import argparse
import math
from pathlib import Path
import subprocess
import sys
import time

ASSETS = Path(__file__).resolve().parents[1] / "assets"


def minutes(value):
    if not value.isascii() or not value.isdecimal() or not 1 <= int(value) <= 5256000:
        raise ValueError(value)
    return int(value)


def execute(delay, en, dry=False):
    binary = next((p for p in ("/usr/sbin/shutdown", "/sbin/shutdown") if Path(p).is_file()),
                  "/usr/sbin/shutdown")
    cmd = [binary, "-c"] if delay is None else [binary, "-P", "+" + str(delay)]
    if dry:
        return " ".join(cmd)
    if delay is not None and Path("/run/systemd/shutdown/scheduled").exists():
        raise OSError("A shutdown is already pending." if en else "系统已有计划，请先检查。")
    result = subprocess.run(cmd, capture_output=True, text=True, errors="replace")
    if result.returncode:
        raise OSError((result.stderr or result.stdout).strip() or "shutdown: " + str(result.returncode))
    if delay is None:
        return "Cancellation requested." if en else "已请求取消关机。"
    return f"Shutdown in {delay} min." if en else f"{delay} 分钟后关机。"


class Window:
    def __init__(self, root, light, en):
        import tkinter as tk
        self.root, self.light, self.en = root, light, en
        self.deadline = None
        self.error = ""
        self.logos = [tk.PhotoImage(file=str(ASSETS / ("logo_" + name + "_128.png")))
                      for name in ("dark", "light")]
        self.small = [image.subsample(2) for image in self.logos]
        root.resizable(False, False)
        self.time = tk.StringVar(value="30")
        self.draw()
        self.tick()

    def tr(self, zh, en):
        return en if self.en else zh

    def toggle(self, key):
        setattr(self, key, not getattr(self, key))
        self.draw()

    def draw(self):
        import tkinter as tk
        root, t = self.root, self.tr
        for child in root.winfo_children():
            child.destroy()
        bg, panel, fg, muted, accent, ink, field, edge = (
            ("#f1f7fd", "white", "#132b56", "#465f7a", "#155395", "white", "#edf5ff", "#bacee6")
            if self.light else
            ("#0a1220", "#122033", "#eff8ff", "#acc4dd", "#89cdff", "#0a1220", "#1a2e46", "#375676"))
        root.configure(bg=bg)
        title = t("定时关机", "Shutdown Timer")
        root.title(title)
        root.iconphoto(True, self.logos[self.light])

        def button(parent, text, command, primary=False):
            return tk.Button(parent, text=text, command=command, relief="flat", bd=0,
                             highlightthickness=0, cursor="hand2", padx=12, pady=9,
                             bg=accent if primary else field, fg=ink if primary else fg,
                             activebackground=accent, activeforeground=ink,
                             font=("Sans", 11, "bold" if primary else "normal"))

        header = tk.Frame(root, bg=bg)
        header.pack(fill="x", padx=20, pady=15)
        tk.Label(header, image=self.small[self.light], bg=bg).pack(side="left")
        tk.Label(header, text=title, font=("Sans", 18, "bold"), fg=accent, bg=bg).pack(side="left", padx=9)
        self.language = button(header, t("EN", "中文"), lambda: self.toggle("en"))
        self.language.pack(side="right")
        self.theme = button(header, t("深色", "Dark") if self.light else t("浅色", "Light"),
                            lambda: self.toggle("light"))
        self.theme.pack(side="right", padx=8)
        box = tk.Frame(root, bg=panel, highlightbackground=edge, highlightthickness=1, padx=20, pady=16)
        box.pack(padx=20, fill="x")
        for i in range(4):
            box.columnconfigure(i, weight=1, minsize=110, uniform="col")
        tk.Label(box, text=t("倒计时（分钟）", "Delay (minutes)"), bg=panel, fg=muted,
                 font=("Sans", 11)).grid(row=0, column=0, columnspan=2, sticky="w")
        tk.Entry(box, textvariable=self.time, bg=field, fg=fg, insertbackground=fg, relief="flat",
                 font=("Sans", 16), width=10, justify="center").grid(row=0, column=2, columnspan=2, sticky="ew")
        for i, n in enumerate((15, 30, 60, 120)):
            button(box, str(n) + t(" 分钟", " min"), lambda n=n: self.time.set(str(n))).grid(
                row=1, column=i, sticky="ew", padx=3, pady=16)
        self.start = button(box, t("开始定时关机", "Start Timer"), self.schedule, True)
        self.start.grid(row=2, column=0, columnspan=2, sticky="ew", padx=3)
        self.cancel = button(box, t("取消定时", "Cancel Timer"), self.abort)
        self.cancel.grid(row=2, column=2, columnspan=2, sticky="ew", padx=3)
        self.clock = tk.Label(root, bg=bg, fg=accent, font=("Monospace", 32, "bold"))
        self.clock.pack(pady=(16, 0))
        self.status = tk.Label(root, bg=bg, fg=muted, wraplength=445, font=("Sans", 11))
        self.status.pack(pady=(5, 20))
        self.refresh()

    def schedule(self):
        try:
            delay = minutes(self.time.get().strip())
            execute(delay, self.en)
        except ValueError:
            self.error = self.tr("请输入 1 到 5256000 的整数。", "Enter 1 to 5256000 whole minutes.")
        except OSError as exc:
            self.error = str(exc)
        else:
            self.error = ""
            self.deadline = time.time() + delay * 60
        self.refresh()

    def abort(self):
        if self.deadline is None:
            return
        try:
            execute(None, self.en)
        except OSError as exc:
            self.error = str(exc)
        else:
            self.error = ""
            self.deadline = None
        self.refresh()

    def refresh(self):
        pending = self.deadline is not None
        text = "--:--:--"
        status = self.tr("当前窗口尚未设置关机计划。", "No timer set in this window.")
        if pending:
            left = max(0, math.ceil(self.deadline - time.time()))
            text = f"{left // 3600:02}:{left // 60 % 60:02}:{left % 60:02}"
            status = self.tr("关闭窗口后，系统仍会执行关机计划。", "Closing this window keeps the shutdown scheduled.")
            if not left:
                self.deadline = None
                self.error = self.tr("倒计时已结束。", "Countdown finished.")
                pending = False
        self.start.configure(state="disabled" if pending else "normal")
        self.cancel.configure(state="normal" if pending else "disabled")
        self.clock.configure(text=text)
        self.status.configure(text=self.error or status)

    def tick(self):
        self.refresh()
        self.root.after(500, self.tick)


def main(argv=None):
    parser = argparse.ArgumentParser(allow_abbrev=False, description="定时关机 / Shutdown Timer")
    actions = parser.add_mutually_exclusive_group()
    actions.add_argument("delay", nargs="?", type=minutes, metavar="MINUTES")
    actions.add_argument("--cancel", action="store_true")
    parser.add_argument("--dry-run", action="store_true", help="仅预览 / print command only")
    parser.add_argument("--light", action="store_true")
    parser.add_argument("--en", action="store_true")
    args = parser.parse_args(argv)
    if args.delay is not None or args.cancel:
        try:
            print(execute(args.delay, args.en, args.dry_run))
            return 0
        except OSError as exc:
            print(exc, file=sys.stderr)
            return 1
    if args.dry_run:
        parser.error("--dry-run requires MINUTES or --cancel")
    try:
        import tkinter as tk
    except ImportError:
        print("GUI 需要 / GUI requires python3-tk", file=sys.stderr)
        return 1
    try:
        root = tk.Tk()
        window = Window(root, args.light, args.en)
        root.mainloop()
    except (tk.TclError, OSError) as exc:
        print(f"GUI: {exc}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
