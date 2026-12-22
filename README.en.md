# Shutdown Timer

[简体中文](https://github.com/easonn1/shutdown-timer#readme) · **English**

Schedule a shutdown on Windows or Linux. Track time in the app or set and cancel a timer from the terminal.

## Download v1.0.2

| Platform | Edition | Download |
| --- | --- | --- |
| Windows | Standard · hours and minutes, 6 presets | [Standalone EXE](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer.exe) · [ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer_v1.0.2_UI.zip) |
| Windows | Clean · minutes only, 4 presets | [Standalone EXE](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer-Clean.exe) · [ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer_v1.0.2_Clean.zip) |
| Windows | Console CLI · no window | [ShutdownTimer-CLI.exe](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer-CLI.exe) |
| Linux | GUI and CLI in one Python script | [Download tar.gz](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer-v1.0.2-linux.tar.gz) |

Windows 10/11 requires .NET Framework 4.8. Both desktop builds include the light and dark 1zzz snow icons. Click **EN** or **中文** in the top right to switch languages. The adjacent button changes the theme.

**Save your work first.** [Windows forces apps to close for timed shutdowns](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/shutdown). Closing a window does not automatically cancel a system schedule. Cancellation affects the current system shutdown, including schedules created by other tools.

## Screenshots

| Edition | Dark | Light |
| --- | --- | --- |
| Windows Standard | ![Windows Standard dark](assets/screenshot_dark_en.png) | ![Windows Standard light](assets/screenshot_light_en.png) |
| Windows Clean | ![Windows Clean dark](assets/screenshot_clean_dark_en.png) | ![Windows Clean light](assets/screenshot_clean_light_en.png) |
| Linux | ![Linux dark](assets/screenshot_linux_dark_en.png) | ![Linux light](assets/screenshot_linux_light_en.png) |

## Windows

Presets schedule shutdown immediately. Cancel from the window or the tray. Both GUI programs still accept minutes as a startup argument and minimize to the tray after scheduling. Use `--clean` only with the Standard executable.

Open PowerShell in the download folder. These commands only open the GUI or preview a command. ZIP and repository builds use the filenames `定时关机.exe` and `定时关机纯净版.exe`.

```powershell
.\ShutdownTimer.exe --clean --light --en
.\ShutdownTimer-Clean.exe --en
.\ShutdownTimer-CLI.exe --en --dry-run 30
.\ShutdownTimer-CLI.exe --en --dry-run --cancel
```

## Linux

Use Python 3.9+ on a systemd distribution with `shutdown`. The GUI also needs a graphical session and Tk. On Ubuntu, install Tk with `sudo apt install python3-tk`. The CLI runs without a desktop. The system controls shutdown permissions. The app does not elevate itself.

```bash
tar -xzf ShutdownTimer-v1.0.2-linux.tar.gz
cd ShutdownTimer
python3 linux/timer.py --en
python3 linux/timer.py --light --en
python3 linux/timer.py --dry-run 30
```

Linux presets fill in the delay. Click **Start Timer** to schedule. The window only tracks timers it started. Linux commands inside WSL do not shut down the Windows host. Use the Windows build for that.

## Schedule or cancel

**These commands change the system shutdown schedule.** Run one at a time. Use a whole number from 1 to 5256000 minutes. Use `--en` for English. Only the console CLI and the Linux command line accept `--dry-run`.

| Action | Windows PowerShell | Linux |
| --- | --- | --- |
| Shut down in 30 minutes | `.\ShutdownTimer-CLI.exe --en 30` | `python3 linux/timer.py --en 30` |
| Cancel shutdown | `.\ShutdownTimer-CLI.exe --en --cancel` | `python3 linux/timer.py --en --cancel` |

CLI exit codes are 0 for success, 1 for system errors and 2 for invalid arguments. Windows uses the system copy of `shutdown.exe`. Linux runs `shutdown -P +minutes` or `shutdown -c`.

## Build and test

Run `.\build.ps1` in the repository root on Windows to build all three executables, then run `.\tests\cli.ps1`. Linux needs no build step. Run `python3 -B tests/test_linux.py` in a desktop session. The tests use simulated calls or dry runs.

## Regenerate the logos

Use `tools/生成素材.cs` to create circular logos with transparent backgrounds and multi-size icons from square source images. Run these commands in the same PowerShell session.

```powershell
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /codepage:65001 /target:exe /out:"生成素材.exe" /r:System.dll /r:System.Drawing.dll "tools\生成素材.cs"
& ".\生成素材.exe" assets/brand-dark.png assets/brand-light.png assets
```
