# 定时关机

一个 Windows 小工具：设定多少分钟后自动关机，到点由系统自己执行。

**定时关机 · 自动关机 · 倒计时关机 · 定时关电脑 · Windows 关机定时器**

| 深色模式 | 浅色模式 |
| --- | --- |
| ![深色](assets/screenshot_dark.png) | ![浅色](assets/screenshot_light.png) |

## 下载即用

两个 exe 都在仓库根目录，**免安装、无依赖**，双击即可运行（Windows 10/11 自带 .NET Framework 4.8）。

| 文件 | 说明 |
| --- | --- |
| `定时关机.exe` | UI 版，深色/浅色双主题，带 logo、小时+分钟输入、6 个快捷按钮 |
| `定时关机纯净版.exe` | 纯净版，经典界面，分钟输入 + 4 个快捷按钮，同样支持深色/浅色与中英文 |

## 功能

- **小时 + 分钟** 组合设置，也可以直接点快捷按钮（15 分 / 30 分 / 1 小时 / 2 小时 / 3 小时 / 6 小时）
- **深色 / 浅色** 两种主题，右上角按钮或托盘菜单随时切换
- **中文 / English** 两种语言，右上角按钮或托盘菜单即时切换，无需重启
- 纯净版同样支持 **深色 / 浅色** 与 **中文 / English**，右上角按钮切换
- 倒计时实时显示，关闭窗口可保留计划并最小化到托盘
- 取消定时：按钮或托盘右键菜单
- 支持命令行参数，方便做快捷方式或脚本调用

## 命令行用法

```powershell
# UI 版：N 分钟后关机（窗口缩到托盘）
定时关机.exe 30

# UI 版以浅色模式启动
定时关机.exe --light

# UI 版以英文界面启动
定时关机.exe --en

# 纯净版：N 分钟后关机
定时关机纯净版.exe 30

# UI 版 exe 也能跑纯净版界面
定时关机.exe --clean 30

# 开关可任意组合、任意顺序
定时关机.exe --en --light 60
定时关机.exe --clean --en 30
```

**参数一览**

| 参数 | 作用 |
| --- | --- |
| `--clean` | 使用纯净版界面 |
| `--light` | 以浅色主题启动 |
| `--en` | 以英文界面启动 |
| `分钟数` | 直接设定 N 分钟后关机并缩到托盘 |

以上参数对 **两个 exe 都有效**，可任意组合、任意顺序。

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
