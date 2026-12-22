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

            int quickMinutes = 0;
            bool startEnglish = false;
            bool startLight = false;
            bool badArgument = false;

            if (args != null)
            {
                foreach (string raw in args)
                {
                    string token = raw == null ? "" : raw.Trim();
                    if (token.Length == 0) continue;

                    if (string.Equals(token, "--en", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "/en", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "--english", StringComparison.OrdinalIgnoreCase))
                    {
                        startEnglish = true;
                    }
                    else if (string.Equals(token, "--light", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "/light", StringComparison.OrdinalIgnoreCase))
                    {
                        startLight = true;
                    }
                    else
                    {
                        int m;
                        if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out m)
                            && quickMinutes == 0 && m >= 1 && m <= MainForm.MaxMinutes)
                        {
                            quickMinutes = m;
                        }
                        else
                        {
                            badArgument = true;
                        }
                    }
                }
            }
            if (badArgument) quickMinutes = -1;

            Strings.IsEnglish = startEnglish;

            CleanForm form = new CleanForm();
            form.StartLight = startLight;
            if (quickMinutes > 0)
            {
                form.QuickStartMinutes = quickMinutes;
            }
            else if (quickMinutes == -1)
            {
                MessageBox.Show(Strings.MsgCleanUsage, Strings.CleanTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Application.Run(form);
        }
    }
}
