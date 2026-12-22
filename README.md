# 定时关机 · Shutdown Timer

设定倒计时，Windows 会在时间到达时自动关机。你可以在窗口查看剩余时间，也可以从窗口或系统托盘取消计划。

Set a countdown and Windows will shut down your PC when it ends. Check the remaining time in the app. Cancel the shutdown from the app or the system tray.

**定时关机 · 自动关机 · 倒计时关机 · 定时关电脑 · Windows 关机定时器**

## 下载即用 · Downloads

Windows 10/11 自带所需的 .NET Framework 4.8。下载 EXE 后双击即可运行。要显示截图中的完整图标和徽标，请下载 ZIP 并解压，保留同目录下的 `assets` 文件夹。

On Windows 10 or 11, run the EXE directly. For the icons and logos shown below, extract the ZIP and keep the `assets` folder next to the EXE.

| 版本 · Edition | 设置方式 · Timer | 单文件 · EXE | 含素材 · ZIP |
| --- | --- | --- | --- |
| UI 版 · Standard | 小时和分钟，6 个快捷按钮<br>Hours and minutes, 6 presets | [ShutdownTimer.exe](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer.exe) | [UI 版 ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer_v1.0.1_UI.zip) |
| 纯净版 · Clean | 只输入分钟，4 个快捷按钮<br>Minutes only, 4 presets | [ShutdownTimer-Clean.exe](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer-Clean.exe) | [纯净版 ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.1/ShutdownTimer_v1.0.1_Clean.zip) |

## 界面预览 · Screenshots

两个版本都能即时切换语言。点击右上角的 **EN** 切换到英文，点击 **中文** 切回中文。左边的按钮用来切换深浅主题。

In either edition, click **EN** in the top right to switch to English or **中文** to switch back to Chinese. The button beside it switches between light and dark themes.

### UI 版 · Standard

| 中文 | English |
| --- | --- |
| ![UI 版中文深色界面](assets/screenshot_dark.png) | ![Standard edition in English, dark theme](assets/screenshot_dark_en.png) |
| ![UI 版中文浅色界面](assets/screenshot_light.png) | ![Standard edition in English, light theme](assets/screenshot_light_en.png) |

### 纯净版 · Clean

| 中文 | English |
| --- | --- |
| ![纯净版中文深色界面](assets/screenshot_clean_dark.png) | ![Clean edition in English, dark theme](assets/screenshot_clean_dark_en.png) |
| ![纯净版中文浅色界面](assets/screenshot_clean_light.png) | ![Clean edition in English, light theme](assets/screenshot_clean_light_en.png) |

## 功能

- **小时 + 分钟** 组合设置，也可以直接点快捷按钮（15 分 / 30 分 / 1 小时 / 2 小时 / 3 小时 / 6 小时）
- **深色 / 浅色** 两种主题，右上角按钮或托盘菜单随时切换
- **中文 / English** 两种语言，右上角按钮或托盘菜单即时切换，无需重启
- 纯净版同样支持 **深色 / 浅色** 与 **中文 / English**，右上角按钮切换
- 倒计时实时显示，关闭窗口可保留计划并最小化到托盘
- 取消定时：按钮或托盘右键菜单
- 支持命令行参数，方便做快捷方式或脚本调用

## 命令行用法（CLI）

在下载目录打开 PowerShell。以下示例使用单文件下载名。使用 ZIP 或仓库中的程序时，请将文件名换成 `定时关机.exe` 或 `定时关机纯净版.exe`。

```powershell
# 打开界面，不设置关机计划
.\ShutdownTimer.exe --light
.\ShutdownTimer-Clean.exe --en
.\ShutdownTimer.exe --clean --light
```

**下列命令会实际安排关机。** 运行前请保存工作，任选一条执行。可在窗口或托盘菜单中取消计划。

```powershell
# UI 版，30 分钟后关机
.\ShutdownTimer.exe 30

# 纯净版，60 分钟后关机
.\ShutdownTimer-Clean.exe 60
```

**参数一览**

| 参数 | 作用 |
| --- | --- |
| `--clean` | 使用纯净版界面 |
| `--light` | 以浅色主题启动 |
| `--en` | 以英文界面启动 |
| `分钟数` | 直接设定 N 分钟后关机并缩到托盘 |

`--clean` 仅适用于 UI 版。两个版本都支持 `--light`、`--en` 和分钟数，可组合使用。

## 实现说明

- 定时由 Windows 自带的 `shutdown.exe /s /t <秒>` 完成，**程序关闭后计划依然有效**。
- 取消用 `shutdown.exe /a`。
- 倒计时由系统持有，不是靠程序自己计时，所以不会因为程序被关掉而失效。
- 不联网、不收集任何数据。

## 从源码编译

用 Windows 自带的 C# 编译器即可，无需安装 Visual Studio：

```powershell
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

# UI 版（/win32icon 把图标嵌入 exe，资源管理器才会显示图标）
& $csc /nologo /target:winexe /optimize+ /utf8output `
  /out:"定时关机.exe" `
  /win32icon:"assets\app.ico" `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  "src\定时关机UI版.cs"

# 纯净版（指定独立入口 + 时钟图标）
& $csc /nologo /target:winexe /optimize+ /utf8output `
  /main:ShutdownTimerClean.CleanProgram `
  /out:"定时关机纯净版.exe" `
  /win32icon:"assets\clock.ico" `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  "src\定时关机UI版.cs" "src\纯净版入口.cs"
```

> 说明：`/win32icon` 缺了的话，窗口内仍会从 `assets` 加载图标，但 exe 文件本身在资源管理器里会显示成默认图标。

## 重新生成素材

`assets/` 里的圆形 logo 和多帧图标由 `tools/生成素材.cs` 生成（把方形底色源图裁成圆形透明背景）：

```powershell
& $csc /nologo /target:exe /out:"生成素材.exe" /r:System.dll /r:System.Drawing.dll "tools\生成素材.cs"
& ".\生成素材.exe" black.png white.jpg assets
```

## 目录结构

```
├── 定时关机.exe            UI 版成品
├── 定时关机纯净版.exe      纯净版成品
├── src/
│   ├── 定时关机UI版.cs     主程序（含 UI 版与纯净版两个窗体）
│   └── 纯净版入口.cs       纯净版独立入口
├── assets/                 logo、图标、截图
└── tools/生成素材.cs       素材生成器
```

## 注意事项

- **强制关闭未保存的程序**：勾选后到点直接关，不提示保存；不勾选时，未保存的程序会弹出保存提示，可能卡住关机。
- 取消**其它程序**设置的关机计划需要以管理员身份运行；自己设定的计划不需要。
