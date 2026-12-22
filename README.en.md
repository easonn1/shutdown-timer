# Shutdown Timer

[简体中文](https://github.com/easonn1/shutdown-timer#readme) · **English**

Set a countdown and Windows will shut down your PC when it ends. Check the remaining time in the app. Cancel the shutdown from the app or the system tray.

## Downloads

On Windows 10 or 11, run the EXE directly. For the icons and logos shown below, extract the ZIP and keep the `assets` folder next to the EXE. The app requires .NET Framework 4.8.

| Edition | Timer | Standalone EXE | With icons and logos |
| --- | --- | --- | --- |
| Standard | Hours and minutes, 6 presets | [ShutdownTimer.exe](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer.exe) | [Standard ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer_v1.0.1_UI.zip) |
| Clean | Minutes only, 4 presets | [ShutdownTimer-Clean.exe](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer-Clean.exe) | [Clean ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer_v1.0.1_Clean.zip) |

## Screenshots

In either edition, click **EN** in the top right of the app to switch to English or **中文** to switch back to Chinese. The adjacent button switches between light and dark themes.

| Edition | Dark | Light |
| --- | --- | --- |
| Standard | ![Standard in dark mode](assets/screenshot_dark_en.png) | ![Standard in light mode](assets/screenshot_light_en.png) |
| Clean | ![Clean in dark mode](assets/screenshot_clean_dark_en.png) | ![Clean in light mode](assets/screenshot_clean_light_en.png) |

## Using the timer

1. Enter a delay or choose a preset. The Standard edition offers 15 minutes, 30 minutes, 1 hour, 2 hours, 3 hours and 6 hours.
2. Click **Start Timer**. You can keep the schedule active while the window is minimized to the system tray.
3. To stop the countdown, click **Cancel Timer** or use the tray menu.

Windows manages the schedule, so exiting the app does not cancel it. Save your work before scheduling a shutdown. The **Force close unsaved apps** option closes apps without prompting you to save.

## Command line

Open PowerShell in the download folder. For the ZIP packages or repository builds, replace `ShutdownTimer.exe` with `定时关机.exe` and `ShutdownTimer-Clean.exe` with `定时关机纯净版.exe`.

These examples open the app without scheduling a shutdown.

```powershell
.\ShutdownTimer.exe --en --light
.\ShutdownTimer-Clean.exe --en
.\ShutdownTimer.exe --clean --en --light
```

**The following commands schedule a shutdown.** Save your work and run only one of them.

```powershell
# Standard edition, 30 minutes
.\ShutdownTimer.exe --en 30

# Clean edition, 60 minutes
.\ShutdownTimer-Clean.exe --en 60
```

| Argument | Effect |
| --- | --- |
| `--clean` | Open the Clean interface from the Standard executable |
| `--light` | Start in light mode |
| `--en` | Start in English |
| `minutes` | Schedule shutdown after the specified delay and minimize to the tray |

Both editions accept `--light`, `--en` and a delay in minutes in any order.

## How it works

The app calls the Windows command `shutdown.exe /s /t <seconds>` to schedule a shutdown and `shutdown.exe /a` to cancel it. Canceling a shutdown scheduled by another program may require administrator privileges. The app does not connect to the internet or collect user data.

## Build from source

Run the following commands in PowerShell from the repository root using the .NET Framework C# compiler included with Windows.

```powershell
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

# Standard edition
& $csc /nologo /target:winexe /optimize+ /utf8output `
  /out:"定时关机.exe" `
  /win32icon:"assets\app.ico" `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  "src\定时关机UI版.cs"

# Clean edition
& $csc /nologo /target:winexe /optimize+ /utf8output `
  /main:ShutdownTimerClean.CleanProgram `
  /out:"定时关机纯净版.exe" `
  /win32icon:"assets\clock.ico" `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  "src\定时关机UI版.cs" "src\纯净版入口.cs"
```

The `/win32icon` option embeds the icon shown in File Explorer. Keep the `assets` directory next to the executable for the in-app graphics.

## Regenerate the logos

Use `tools/生成素材.cs` to create circular logos with transparent backgrounds and multi-size icons from square source images. Run these commands in the same PowerShell session.

```powershell
& $csc /nologo /target:exe /out:"生成素材.exe" /r:System.dll /r:System.Drawing.dll "tools\生成素材.cs"
& ".\生成素材.exe" black.png white.jpg assets
```

## Project files

- `定时关机.exe` and `定时关机纯净版.exe` are the Standard and Clean builds.
- `src/定时关机UI版.cs` contains both forms.
- `src/纯净版入口.cs` provides the separate Clean entry point.
- `assets/` contains the icons, logos and screenshots.
- `tools/生成素材.cs` generates the logo assets.
