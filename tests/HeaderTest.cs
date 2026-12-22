using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

class HeaderTest
{
    [STAThread]
    static int Main(string[] args)
    {
        int errors = 0;
        if (args.Length > 0)
        {
            // 从 UI 版入口打开纯净版，只验证启动选项，不传入关机时间。
            bool lightEnglish = false;
            EventHandler onIdle = delegate
            {
                var form = Application.OpenForms[0];
                foreach (Control control in form.Controls)
                    if (control is Button && control.Text == "Dark" && form.Text == "Shutdown Timer (Clean)")
                        lightEnglish = true;
                form.Close();
            };
            Application.Idle += onIdle;
            Assembly.LoadFrom("定时关机.exe").EntryPoint.Invoke(null,
                new object[] { new[] { "--clean", "--light", "--en" } });
            Application.Idle -= onIdle;
            if (!lightEnglish)
            {
                Console.WriteLine("--clean --light --en failed");
                ++errors;
            }
            return errors;
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        foreach (bool clean in new[] { false, true })
        {
            var app = Assembly.LoadFrom(clean ? "定时关机纯净版.exe" : "定时关机.exe");
            var type = app.GetType(clean ? "ShutdownTimerUi.CleanForm" : "ShutdownTimerUi.MainForm");
            app.GetType("ShutdownTimerUi.Strings").GetField("IsEnglish").SetValue(null, false);
            using (var form = (Form)Activator.CreateInstance(type))
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-3000, -3000);
                form.Show();
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var title = (Label)type.GetField("lblTitle", flags).GetValue(form);
                var theme = (Button)type.GetField("btnTheme", flags).GetValue(form);
                var lang = (Button)type.GetField("btnLang", flags).GetValue(form);
                var logo = (Control)type.GetField("logo", flags).GetValue(form);
                var tray = (NotifyIcon)type.GetField("tray", flags).GetValue(form);
                var start = (Button)type.GetField("btnStart", flags).GetValue(form);
                var nightIcon = form.Icon;
                for (int i = 0; i < 4; ++i)
                {
                    Application.DoEvents();
                    bool en = i == 1 || i == 2;
                    var items = tray.ContextMenuStrip.Items;
                    if (items[items.Count - 1].Text != (en ? "Exit" : "退出")) ++errors;
                    string target = i < 2 ? (en ? "Light" : "浅色") : (en ? "Dark" : "深色");
                    Console.WriteLine("{0} {1} {2} {3} title={4} theme={5} preferred={6}", type.Name, title.Text, theme.Text, lang.Text, title.Bounds, theme.Bounds, title.PreferredWidth);
                    if (title.Bounds.IntersectsWith(theme.Bounds) || theme.Bounds.IntersectsWith(lang.Bounds)
                        || title.PreferredWidth > title.Width || title.Text != (en ? "Shutdown Timer" : "定时关机")
                        || lang.Text != (en ? "中文" : "EN") || theme.Text != target) ++errors;
                    using (var bitmap = new Bitmap(logo.Width, logo.Height))
                    {
                        logo.DrawToBitmap(bitmap, logo.ClientRectangle);
                        int ink = 0;
                        for (int y = 0; y < bitmap.Height; ++y)
                            for (int x = 0; x < bitmap.Width; ++x)
                            {
                                Color pixel = bitmap.GetPixel(x, y);
                                if (pixel.B > pixel.R + 30) ++ink;
                            }
                        if (ink < bitmap.Width || tray.Icon != form.Icon || (i >= 2 && form.Icon == nightIcon)
                            || start.BackColor.B <= start.BackColor.R
                            || (i < 2) != (start.BackColor.GetBrightness() > 0.5f))
                            ++errors;
                    }
                    if (i % 2 == 0) lang.PerformClick();
                    else theme.PerformClick();
                }
            }
        }
        Console.WriteLine("Failures: " + errors);
        return errors;
    }
}
