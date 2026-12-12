using System;
using System.Globalization;
using System.Windows.Forms;
using ShutdownTimerUi;

namespace ShutdownTimerClean
{
    internal static class CleanProgram
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            CleanForm form = new CleanForm();
            if (args != null && args.Length > 0)
            {
                int minutes;
                if (int.TryParse(args[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out minutes)
                    && minutes >= 1 && minutes <= MainForm.MaxMinutes)
                {
                    form.QuickStartMinutes = minutes;
                }
                else
                {
                    MessageBox.Show(
                        "用法：定时关机纯净版.exe [分钟数]\n\n例如：定时关机纯净版.exe 30",
                        "定时关机（纯净版）", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            Application.Run(form);
        }
    }
}
