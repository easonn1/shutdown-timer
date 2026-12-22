Set-Location $PSScriptRoot
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$options=@('/nologo','/codepage:65001','/target:winexe','/optimize+','/win32icon:assets\app.ico','/resource:assets\app.ico,app.ico','/resource:assets\day.ico,day.ico','/resource:assets\logo_dark_128.png,logo_dark_128.png','/resource:assets\logo_light_128.png,logo_light_128.png')
& $csc @options /out:定时关机.exe src\定时关机UI版.cs
if($LASTEXITCODE){throw 'UI 版编译失败'}
& $csc @options /main:ShutdownTimerClean.CleanProgram /out:定时关机纯净版.exe src\定时关机UI版.cs src\纯净版入口.cs
if($LASTEXITCODE){throw '纯净版编译失败'}
& $csc /nologo /codepage:65001 /optimize+ /target:exe /win32icon:assets\app.ico /main:ShutdownTimerUi.CommandLine /out:ShutdownTimer-CLI.exe src\CommandLine.cs src\定时关机UI版.cs
if($LASTEXITCODE){throw 'CLI 编译失败'}
