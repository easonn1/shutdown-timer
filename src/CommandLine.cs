using System;
using System.Globalization;

namespace ShutdownTimerUi
{
    internal static class CommandLine
    {
        static int Main(string[] args)
        {
            bool en = Array.IndexOf(args, "--en") >= 0;
            bool dry = false;
            string action = null;
            string usage = en
                ? "Usage: ShutdownTimer-CLI.exe MINUTES | --cancel [--dry-run] [--en] (1-5256000 minutes)"
                : "用法：ShutdownTimer-CLI.exe 分钟数 | --cancel [--dry-run] [--en]（1 到 5256000 分钟）";
            foreach (string arg in args)
            {
                if (arg == "--en") continue;
                if (arg == "--dry-run") { dry = true; continue; }
                if (action != null) { Console.Error.WriteLine(usage); return 2; }
                action = arg;
            }
            if (action == "--help" || action == "-h" || action == null)
            {
                Console.WriteLine(usage);
                return action == null ? 2 : 0;
            }
            int minutes = 0;
            bool cancel = action == "--cancel";
            if (!cancel && (!int.TryParse(action, NumberStyles.None, CultureInfo.InvariantCulture, out minutes)
                || minutes < 1 || minutes > MainForm.MaxMinutes))
            {
                Console.Error.WriteLine(usage);
                return 2;
            }
            string command = cancel ? "/a" : ShutdownRunner.ScheduleArgs(minutes * 60);
            if (dry) { Console.WriteLine("shutdown.exe " + command); return 0; }
            int code;
            string output = ShutdownRunner.Run(command, out code);
            if (code != 0)
            {
                Console.Error.WriteLine("shutdown.exe ({0}) {1}", code, output);
                return 1;
            }
            Console.WriteLine(cancel ? (en ? "Shutdown cancelled." : "已取消关机。")
                : string.Format(en ? "Shutdown in {0} min. Save your work." : "{0} 分钟后关机，请保存工作。", minutes));
            return 0;
        }
    }
}
