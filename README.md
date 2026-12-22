# 定时关机

**简体中文** · [English](./README.en.md#shutdown-timer)

在 Windows 或 Linux 上安排倒计时关机。可在窗口中查看剩余时间，也可以直接从终端设置或取消计划。

## 下载 v1.0.2

| 平台 | 版本 | 下载 |
| --- | --- | --- |
| Windows | UI 版 · 小时和分钟，6 个快捷按钮 | [单文件 EXE](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer.exe) · [ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer_v1.0.2_UI.zip) |
| Windows | 纯净版 · 分钟输入，4 个快捷按钮 | [单文件 EXE](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer-Clean.exe) · [ZIP](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer_v1.0.2_Clean.zip) |
| Windows | 独立 CLI · 不打开窗口 | [ShutdownTimer-CLI.exe](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer-CLI.exe) |
| Linux | 图形界面和 CLI 共用一个 Python 入口 | [下载 tar.gz](https://github.com/easonn1/shutdown-timer/releases/download/v1.0.2/ShutdownTimer-v1.0.2-linux.tar.gz) |

Windows 10/11 需要 .NET Framework 4.8。两个图形版都内置了大雪 1zzz 深浅两套图标，不需要额外素材。右上角 **EN** 和 **中文** 可切换语言，旁边的按钮切换主题。

**先保存工作。** [Windows 延时关机会强制关闭应用](https://learn.microsoft.com/zh-cn/windows-server/administration/windows-commands/shutdown)。计划由系统执行，关闭窗口不会自动取消。取消命令作用于系统当前的关机计划，可能影响其他程序设置的计划。

## 界面预览

| 版本 | 深色 | 浅色 |
| --- | --- | --- |
| Windows UI 版 | ![Windows UI 版 dark](assets/screenshot_dark.png) | ![Windows UI 版 light](assets/screenshot_light.png) |
| Windows 纯净版 | ![Windows 纯净版 dark](assets/screenshot_clean_dark.png) | ![Windows 纯净版 light](assets/screenshot_clean_light.png) |
| Linux | ![Linux dark](assets/screenshot_linux_dark.png) | ![Linux light](assets/screenshot_linux_light.png) |

## Windows 用法

UI 版和纯净版点击快捷按钮会立即安排关机。运行中可在窗口或托盘取消。图形版兼容原来的分钟数参数，传入分钟数后会设置计划并缩到托盘。`--clean` 仅用于从 UI 版打开纯净界面。

在下载目录打开 PowerShell。以下命令只打开界面或预览命令，不设置计划。ZIP 和仓库中的程序名分别是 `定时关机.exe`、`定时关机纯净版.exe`。

```powershell
.\ShutdownTimer.exe --clean --light
.\ShutdownTimer-Clean.exe --en
.\ShutdownTimer-CLI.exe --dry-run 30
.\ShutdownTimer-CLI.exe --dry-run --cancel
```

## Linux 用法

需要 Python 3.9+ 和提供 `shutdown` 的 systemd 系统。桌面版还需要图形会话和 Tk，Ubuntu 可用 `sudo apt install python3-tk` 安装。CLI 无需桌面。关机权限由系统控制，程序不会自行提权。

```bash
tar -xzf ShutdownTimer-v1.0.2-linux.tar.gz
cd ShutdownTimer
python3 linux/timer.py
python3 linux/timer.py --light --en
python3 linux/timer.py --dry-run 30
```

Linux 快捷按钮只填入分钟数，点击“开始定时关机”才会提交。窗口只追踪本次设置的计划。WSL 里的 Linux 命令不控制 Windows 主机。要关闭 Windows，请使用 Windows 版。

## 实际设置与取消

**下面的命令会更改系统关机计划。** 根据需要单独执行一条。分钟数为 1 至 5256000 的整数。`--en` 切换英文，`--dry-run` 仅适用于独立 CLI 和 Linux 命令行。

| 操作 | Windows PowerShell | Linux |
| --- | --- | --- |
| 30 分钟后关机 | `.\ShutdownTimer-CLI.exe 30` | `python3 linux/timer.py 30` |
| 取消关机 | `.\ShutdownTimer-CLI.exe --cancel` | `python3 linux/timer.py --cancel` |

CLI 退出码为 0 表示命令成功，1 表示系统执行失败，2 表示参数错误。Windows 调用系统目录中的 `shutdown.exe`，Linux 调用 `shutdown -P +分钟数` 或 `shutdown -c`。

## 构建和测试

在 Windows 仓库根目录运行 `.\build.ps1` 编译三个 EXE，再运行 `.\tests\cli.ps1` 测试命令行。Linux 无需编译，在桌面环境中运行 `python3 -B tests/test_linux.py`。测试使用模拟调用或预览模式。

## 重新生成素材

`assets/` 里的圆形 logo 和多帧图标由 `tools/生成素材.cs` 生成（把方形底色源图裁成圆形透明背景）：

```powershell
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /codepage:65001 /target:exe /out:"生成素材.exe" /r:System.dll /r:System.Drawing.dll "tools\生成素材.cs"
& ".\生成素材.exe" assets/brand-dark.png assets/brand-light.png assets
```
