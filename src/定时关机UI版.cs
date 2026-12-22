using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace ShutdownTimerUi
{
    // 中英文文案表：所有界面文字集中在这里，切换语言时整体刷新
    internal static class Strings
    {
        public static bool IsEnglish;

        private static string T(string zh, string en)
        {
            return IsEnglish ? en : zh;
        }

        public static string AppTitle { get { return T("定时关机", "Shutdown Timer"); } }
        public static string CleanTitle { get { return T("定时关机（纯净版）", "Shutdown Timer (Clean)"); } }
        public static string Subtitle { get { return T("设定多久之后自动关机，到点由系统执行", "Set how long until auto shutdown"); } }
        public static string CleanTip { get { return T("设置多少分钟之后自动关机，到点由系统执行。", "Set how many minutes until auto shutdown."); } }

        public static string Hours { get { return T("小时", "Hours"); } }
        public static string Minutes { get { return T("分钟", "Minutes"); } }
        public static string Quick { get { return T("快捷", "Quick"); } }
        public static string CountdownLabel { get { return T("关机倒计时", "Countdown"); } }
        public static string MinutesLater { get { return T("分钟后关机", "min later"); } }

        public static string ForceClose { get { return T("强制关闭未保存的程序（勾选后到点不提示保存）", "Force close unsaved apps (no save prompt)"); } }

        public static string Start { get { return T("开始定时关机", "Start Timer"); } }
        public static string Cancel { get { return T("取消定时", "Cancel Timer"); } }

        public static string ThemeToLight { get { return T("浅色", "Light"); } }
        public static string ThemeToDark { get { return T("深色", "Dark"); } }
        public static string LangButton { get { return T("EN", "中文"); } }

        public static string MenuShow { get { return T("显示主窗口", "Show Window"); } }
        public static string MenuCancel { get { return T("取消定时关机", "Cancel Timer"); } }
        public static string MenuTheme { get { return T("切换深色/浅色", "Toggle Dark/Light"); } }
        public static string MenuLang { get { return T("切换中文/English", "Switch 中文/English"); } }
        public static string MenuExit { get { return T("退出", "Exit"); } }

        public static string StatusIdle { get { return T("当前没有定时关机计划。", "No shutdown timer is active."); } }
        public static string StatusRunningForce { get { return T("强制关闭程序", "force close apps"); } }
        public static string StatusRunningGraceful { get { return T("允许程序先保存", "apps may save first"); } }
        public static string StatusRunning { get { return T("定时进行中（{0}）", "Timer running ({0})"); } }
        public static string StatusExpired { get { return T("倒计时已结束。若电脑没有关机，说明计划被其它程序取消。", "Countdown ended. If the PC did not shut down, the plan was cancelled by another app."); } }

        public static string TargetAt { get { return T("预计 {0} 关机", "Shutdown at {0}"); } }
        public static string Remaining { get { return T("剩余 {0:00}:{1:00}:{2:00}", "Left {0:00}:{1:00}:{2:00}"); } }
        public static string SetSuccess { get { return T("已设置：{0} 自动关机（{1}）", "Set: shutdown at {0} ({1})"); } }
        public static string BalloonSet { get { return T("已设置 {0} 后自动关机（{1}）。", "Shutdown scheduled in {0} ({1})."); } }

        public static string DurationHourMinute { get { return T("{0} 小时 {1} 分钟", "{0} h {1} min"); } }
        public static string DurationHour { get { return T("{0} 小时", "{0} h"); } }
        public static string DurationMinute { get { return T("{0} 分钟", "{0} min"); } }

        public static string MsgMinMinutes { get { return T("请至少设置 1 分钟。", "Please set at least 1 minute."); } }
        public static string MsgTooLong { get { return T("时间过长，最多支持 {0} 分钟。", "Too long. Maximum is {0} minutes."); } }
        public static string MsgScheduleFailed { get { return T("设置定时关机失败。", "Failed to schedule shutdown."); } }
        public static string MsgScheduleFailedDetail { get { return T("shutdown.exe 调用失败", "shutdown.exe call failed"); } }
        public static string MsgCancelled { get { return T("已取消定时关机。", "Shutdown timer cancelled."); } }
        public static string MsgNothingToCancel { get { return T("没有可取消的定时关机计划。", "There is no shutdown timer to cancel."); } }

        public static string MsgCloseRunning { get { return T("定时关机计划仍在进行（{0} 关机）。\n\n是：取消计划并退出\n否：保留计划，最小化到托盘\n取消：返回", "The shutdown timer is still running (shutdown at {0}).\n\nYes: cancel and exit\nNo: keep it and minimize to tray\nCancel: go back"); } }

        public static string MsgUsage { get { return T(
            "用法：定时关机.exe [分钟数]\n      定时关机.exe --clean [分钟数]   （无 UI 纯净版）\n\n例如：定时关机.exe 30        30 分钟后关机（UI 版）\n      定时关机.exe --clean 30  30 分钟后关机（纯净版）",
            "Usage: ShutdownTimer.exe [minutes]\n       ShutdownTimer.exe --clean [minutes]   (clean UI)\n\ne.g. ShutdownTimer.exe 30        shut down in 30 min (UI)\n     ShutdownTimer.exe --clean 30  shut down in 30 min (clean)"); } }

        public static string MsgCleanUsage { get { return T(
            "用法：定时关机纯净版.exe [分钟数]\n\n例如：定时关机纯净版.exe 30",
            "Usage: ShutdownTimerClean.exe [minutes]\n\ne.g. ShutdownTimerClean.exe 30"); } }

        public static string[] PresetTexts
        {
            get
            {
                return IsEnglish
                    ? new string[] { "15m", "30m", "1h", "2h", "3h", "6h" }
                    : new string[] { "15分", "30分", "1小时", "2小时", "3小时", "6小时" };
            }
        }

        public static string[] CleanPresetTexts
        {
            get
            {
                return IsEnglish
                    ? new string[] { "15 min", "30 min", "60 min", "120 min" }
                    : new string[] { "15 分钟", "30 分钟", "60 分钟", "120 分钟" };
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            int quickMinutes = 0;
            bool startLight = false;
            bool startEnglish = false;
            bool cleanMode = false;

            // 先扫描全部参数：--clean / --light / --en 可任意顺序、可组合
            if (args != null)
            {
                bool badArgument = false;
                foreach (string raw in args)
                {
                    string token = raw == null ? "" : raw.Trim();
                    if (token.Length == 0) continue;

                    if (string.Equals(token, "--clean", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "/clean", StringComparison.OrdinalIgnoreCase))
                    {
                        cleanMode = true;
                    }
                    else if (string.Equals(token, "--light", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "/light", StringComparison.OrdinalIgnoreCase))
                    {
                        startLight = true;
                    }
                    else if (string.Equals(token, "--en", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "/en", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(token, "--english", StringComparison.OrdinalIgnoreCase))
                    {
                        startEnglish = true;
                    }
                    else
                    {
                        int m;
                        if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out m)
                            && m >= 1 && m <= MainForm.MaxMinutes)
                        {
                            quickMinutes = m;
                        }
                        else
                        {
                            badArgument = true;
                        }
                    }
                }
                if (badArgument) quickMinutes = -1;
            }

            Strings.IsEnglish = startEnglish;

            if (cleanMode)
            {
                CleanForm clean = new CleanForm();
                clean.StartLight = startLight;
                if (quickMinutes > 0) clean.QuickStartMinutes = quickMinutes;
                Application.Run(clean);
                return;
            }

            MainForm form = new MainForm();
            form.StartLight = startLight;

            if (quickMinutes == -1)
            {
                MessageBox.Show(
                    Strings.MsgUsage, Strings.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                form.QuickStartMinutes = quickMinutes;
            }

            Application.Run(form);
        }
    }

    internal sealed class Theme
    {
        public Color Back;
        public Color Panel;
        public Color Fore;
        public Color Sub;
        public Color Accent;
        public Color AccentFore;
        public Color InputBack;
        public Color InputFore;
        public Color Line;
        public Color ButtonBack;
        public Color ButtonFore;
        public Color Ok;
        public Color Warn;
        public string LogoName;
        public bool IsDark;

        public static Theme Dark()
        {
            Theme t = new Theme();
            t.IsDark = true;
            t.Back = Color.FromArgb(18, 19, 26);
            t.Panel = Color.FromArgb(28, 30, 41);
            t.Fore = Color.FromArgb(236, 238, 245);
            t.Sub = Color.FromArgb(146, 152, 172);
            t.Accent = Color.FromArgb(74, 128, 255);
            t.AccentFore = Color.White;
            t.InputBack = Color.FromArgb(38, 41, 56);
            t.InputFore = Color.FromArgb(236, 238, 245);
            t.Line = Color.FromArgb(48, 52, 70);
            t.ButtonBack = Color.FromArgb(38, 41, 56);
            t.ButtonFore = Color.FromArgb(214, 219, 235);
            t.Ok = Color.FromArgb(86, 204, 157);
            t.Warn = Color.FromArgb(240, 180, 70);
            t.LogoName = "logo_dark_";
            return t;
        }

        public static Theme Light()
        {
            Theme t = new Theme();
            t.IsDark = false;
            t.Back = Color.FromArgb(246, 247, 251);
            t.Panel = Color.White;
            t.Fore = Color.FromArgb(30, 33, 44);
            t.Sub = Color.FromArgb(110, 117, 135);
            t.Accent = Color.FromArgb(37, 99, 235);
            t.AccentFore = Color.White;
            t.InputBack = Color.White;
            t.InputFore = Color.FromArgb(30, 33, 44);
            t.Line = Color.FromArgb(222, 226, 236);
            t.ButtonBack = Color.White;
            t.ButtonFore = Color.FromArgb(55, 60, 75);
            t.Ok = Color.FromArgb(16, 150, 100);
            t.Warn = Color.FromArgb(200, 130, 20);
            t.LogoName = "logo_light_";
            return t;
        }
    }

    internal sealed class RoundedPanel : Panel
    {
        public Color BorderColor = Color.Transparent;
        public int Radius = 10;

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = BuildPath(ClientRectangle, Radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                g.FillPath(brush, path);
                if (BorderColor.A > 0)
                {
                    using (Pen pen = new Pen(BorderColor, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        private static GraphicsPath BuildPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            Rectangle arc = new Rectangle(bounds.X, bounds.Y, d, d);
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.X;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal sealed class LogoBox : Control
    {
        private Image image;

        public LogoBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public void SetImage(Image value)
        {
            if (image != null) image.Dispose();
            image = value;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (image == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            int side = Math.Min(Width, Height);
            int x = (Width - side) / 2;
            int y = (Height - side) / 2;
            g.DrawImage(image, new Rectangle(x, y, side, side));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && image != null)
            {
                image.Dispose();
                image = null;
            }
            base.Dispose(disposing);
        }
    }

    internal static class ShutdownRunner
    {
        public static string ResolveAssetDirectory()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new string[]
            {
                Path.Combine(baseDirectory, "assets"),
                Path.Combine(baseDirectory, "..", "assets"),
                Path.Combine(baseDirectory, "..", "..", "assets")
            };
            foreach (string candidate in candidates)
            {
                try
                {
                    if (File.Exists(Path.Combine(candidate, "logo_dark_128.png")))
                    {
                        return Path.GetFullPath(candidate);
                    }
                }
                catch { }
            }
            return Path.Combine(baseDirectory, "assets");
        }

        public static string Run(string arguments, out int exitCode)
        {
            exitCode = -1;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("shutdown.exe", arguments);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.Default;
                psi.StandardErrorEncoding = Encoding.Default;

                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
                    process.WaitForExit(5000);
                    exitCode = process.ExitCode;
                    return output.Trim();
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static bool Schedule(int totalSeconds, bool force, out string error)
        {
            int ignore;
            Run("/a", out ignore); // 清掉旧计划，避免两条计划互相干扰

            string arguments = "/s /t " + totalSeconds.ToString(CultureInfo.InvariantCulture);
            if (force) arguments += " /f";

            string output = Run(arguments, out exitCodeLocal);
            error = output;
            return exitCodeLocal == 0;
        }

        private static int exitCodeLocal;

        public static bool Cancel(out string message)
        {
            int exitCode;
            message = Run("/a", out exitCode);
            return exitCode == 0;
        }
    }

    internal sealed class MainForm : Form
    {
        public const int MaxMinutes = 5256000;

        private Theme theme;
        private readonly string assetDirectory;

        private RoundedPanel cardMain;
        private RoundedPanel cardStatus;
        private RoundedPanel cardCountdown;
        private LogoBox logo;
        private Label lblTitle;
        private Label lblSub;
        private Button btnTheme;
        private Button btnLang;
        private Label lblHour;
        private Label lblMinute;
        private NumericUpDown numHour;
        private NumericUpDown numMinute;
        private CheckBox chkForce;
        private Button[] presets;
        private Button btnStart;
        private Button btnCancel;
        private Label lblStatus;
        private Label lblCountdown;
        private Label lblTarget;
        private Timer timer;
        private NotifyIcon tray;
        private ToolStripMenuItem menuCancel;

        private DateTime targetTime;
        private bool scheduled;
        private bool expired;
        private bool forceApplied;

        public int QuickStartMinutes;
        public bool StartLight;

        public MainForm()
        {
            assetDirectory = ShutdownRunner.ResolveAssetDirectory();
            theme = Theme.Dark();

            Text = Strings.AppTitle;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 520);
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);
            DoubleBuffered = true;

            try
            {
                string iconPath = Path.Combine(assetDirectory, "app.ico");
                if (File.Exists(iconPath)) Icon = new Icon(iconPath);
            }
            catch { }

            BuildLayout();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += OnTick;

            BuildTray();

            ApplyTheme();
        }

        private void BuildLayout()
        {
            // 顶部：logo + 标题 + 主题按钮
            logo = new LogoBox();
            logo.Location = new Point(22, 18);
            logo.Size = new Size(44, 44);
            Controls.Add(logo);

            lblTitle = new Label();
            lblTitle.Text = Strings.AppTitle;
            lblTitle.Font = new Font("Microsoft YaHei", 17F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(76, 16);
            lblTitle.Size = new Size(218, 30);
            Controls.Add(lblTitle);

            lblSub = new Label();
            lblSub.Text = Strings.Subtitle;
            lblSub.Location = new Point(78, 45);
            lblSub.Size = new Size(216, 20);
            Controls.Add(lblSub);

            btnTheme = new Button();
            btnTheme.Text = Strings.ThemeToLight;
            btnTheme.Location = new Point(300, 22);
            btnTheme.Size = new Size(66, 32);
            btnTheme.FlatStyle = FlatStyle.Flat;
            btnTheme.Cursor = Cursors.Hand;
            btnTheme.Click += delegate
            {
                theme = theme.IsDark ? Theme.Light() : Theme.Dark();
                ApplyTheme();
            };
            Controls.Add(btnTheme);

            btnLang = new Button();
            btnLang.Text = Strings.LangButton;
            btnLang.Location = new Point(372, 22);
            btnLang.Size = new Size(66, 32);
            btnLang.FlatStyle = FlatStyle.Flat;
            btnLang.Cursor = Cursors.Hand;
            btnLang.Click += delegate
            {
                Strings.IsEnglish = !Strings.IsEnglish;
                ApplyLanguage();
            };
            Controls.Add(btnLang);

            // 主卡片：时间设置
            cardMain = new RoundedPanel();
            cardMain.Location = new Point(20, 76);
            cardMain.Size = new Size(420, 216);
            Controls.Add(cardMain);

            lblHour = new Label();
            lblHour.Text = Strings.Hours;
            lblHour.Location = new Point(20, 16);
            lblHour.Size = new Size(74, 20);
            cardMain.Controls.Add(lblHour);

            numHour = new NumericUpDown();
            numHour.Minimum = 0;
            numHour.Maximum = 87600;
            numHour.Value = 0;
            numHour.Location = new Point(20, 38);
            numHour.Size = new Size(74, 30);
            numHour.TextAlign = HorizontalAlignment.Center;
            numHour.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cardMain.Controls.Add(numHour);

            lblMinute = new Label();
            lblMinute.Text = Strings.Minutes;
            lblMinute.Location = new Point(112, 16);
            lblMinute.Size = new Size(74, 20);
            cardMain.Controls.Add(lblMinute);

            numMinute = new NumericUpDown();
            numMinute.Minimum = 0;
            numMinute.Maximum = 59;
            numMinute.Value = 30;
            numMinute.Location = new Point(112, 38);
            numMinute.Size = new Size(74, 30);
            numMinute.TextAlign = HorizontalAlignment.Center;
            numMinute.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cardMain.Controls.Add(numMinute);

            Label lblQuick = new Label();
            lblQuick.Text = Strings.Quick;
            lblQuick.Location = new Point(204, 16);
            lblQuick.Size = new Size(62, 20);
            cardMain.Controls.Add(lblQuick);

            presets = new Button[6];
            int[] presetMinutes = new int[] { 15, 30, 60, 120, 180, 360 };
            string[] presetTexts = Strings.PresetTexts;
            for (int i = 0; i < presets.Length; i++)
            {
                Button preset = new Button();
                preset.Text = presetTexts[i];
                preset.Location = new Point(204 + (i % 3) * 68, 34 + (i / 3) * 40);
                preset.Size = new Size(62, 32);
                preset.FlatStyle = FlatStyle.Flat;
                preset.Cursor = Cursors.Hand;
                int minutes = presetMinutes[i];
                preset.Click += delegate { StartSchedule(minutes, chkForce.Checked); };
                presets[i] = preset;
                cardMain.Controls.Add(preset);
            }

            chkForce = new CheckBox();
            chkForce.Text = Strings.ForceClose;
            chkForce.Location = new Point(20, 122);
            chkForce.Size = new Size(380, 24);
            chkForce.FlatStyle = FlatStyle.Flat;
            cardMain.Controls.Add(chkForce);

            btnStart = new Button();
            btnStart.Text = Strings.Start;
            btnStart.Location = new Point(20, 156);
            btnStart.Size = new Size(180, 44);
            btnStart.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += delegate
            {
                int total = (int)numHour.Value * 60 + (int)numMinute.Value;
                StartSchedule(total, chkForce.Checked);
            };
            cardMain.Controls.Add(btnStart);

            btnCancel = new Button();
            btnCancel.Text = Strings.Cancel;
            btnCancel.Location = new Point(216, 156);
            btnCancel.Size = new Size(180, 44);
            btnCancel.Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += delegate { CancelSchedule(false); };
            cardMain.Controls.Add(btnCancel);

            // 倒计时卡片
            cardCountdown = new RoundedPanel();
            cardCountdown.Location = new Point(20, 304);
            cardCountdown.Size = new Size(420, 92);
            Controls.Add(cardCountdown);

            lblCountdown = new Label();
            lblCountdown.Text = "--:--:--";
            lblCountdown.Font = new Font("Microsoft YaHei", 30F, FontStyle.Bold, GraphicsUnit.Point);
            lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
            lblCountdown.Location = new Point(10, 8);
            lblCountdown.Size = new Size(400, 52);
            cardCountdown.Controls.Add(lblCountdown);

            lblTarget = new Label();
            lblTarget.Text = "";
            lblTarget.TextAlign = ContentAlignment.MiddleCenter;
            lblTarget.Location = new Point(10, 60);
            lblTarget.Size = new Size(400, 22);
            cardCountdown.Controls.Add(lblTarget);

            // 状态卡片
            cardStatus = new RoundedPanel();
            cardStatus.Location = new Point(20, 408);
            cardStatus.Size = new Size(420, 44);
            Controls.Add(cardStatus);

            lblStatus = new Label();
            lblStatus.Location = new Point(14, 12);
            lblStatus.Size = new Size(392, 20);
            cardStatus.Controls.Add(lblStatus);

            AcceptButton = btnStart;
        }

        private void BuildTray()
        {
            tray = new NotifyIcon();
            tray.Icon = Icon ?? SystemIcons.Application;
            tray.Text = Strings.AppTitle;
            tray.Visible = true;
            tray.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) ShowWindow();
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem menuShow = new ToolStripMenuItem(Strings.MenuShow);
            menuShow.Click += delegate { ShowWindow(); };
            menuCancel = new ToolStripMenuItem(Strings.MenuCancel);
            menuCancel.Click += delegate { CancelSchedule(false); };
            ToolStripMenuItem menuTheme = new ToolStripMenuItem(Strings.MenuTheme);
            menuTheme.Click += delegate
            {
                theme = theme.IsDark ? Theme.Light() : Theme.Dark();
                ApplyTheme();
            };
            ToolStripMenuItem menuLang = new ToolStripMenuItem(Strings.MenuLang);
            menuLang.Click += delegate
            {
                Strings.IsEnglish = !Strings.IsEnglish;
                ApplyLanguage();
            };
            ToolStripMenuItem menuExit = new ToolStripMenuItem(Strings.MenuExit);
            menuExit.Click += delegate { Close(); };

            menu.Items.AddRange(new ToolStripItem[]
            {
                menuShow, menuCancel, menuTheme, menuLang, new ToolStripSeparator(), menuExit
            });
            tray.ContextMenuStrip = menu;
        }

        private void ApplyTheme()
        {
            BackColor = theme.Back;
            ForeColor = theme.Fore;

            lblTitle.ForeColor = theme.Fore;
            lblSub.ForeColor = theme.Sub;

            cardMain.BackColor = theme.Panel;
            cardMain.BorderColor = theme.Line;
            cardCountdown.BackColor = theme.Panel;
            cardCountdown.BorderColor = theme.Line;
            cardStatus.BackColor = theme.Panel;
            cardStatus.BorderColor = theme.Line;
            cardMain.Invalidate();
            cardCountdown.Invalidate();
            cardStatus.Invalidate();

            lblHour.ForeColor = theme.Sub;
            lblMinute.ForeColor = theme.Sub;
            foreach (Control c in cardMain.Controls)
            {
                if (c is Label && c != lblHour && c != lblMinute) c.ForeColor = theme.Sub;
            }

            numHour.BackColor = theme.InputBack;
            numHour.ForeColor = theme.InputFore;
            numMinute.BackColor = theme.InputBack;
            numMinute.ForeColor = theme.InputFore;

            chkForce.ForeColor = theme.Fore;

            foreach (Button preset in presets)
            {
                preset.BackColor = theme.ButtonBack;
                preset.ForeColor = theme.ButtonFore;
                preset.FlatAppearance.BorderColor = theme.Line;
                preset.FlatAppearance.BorderSize = 1;
                preset.FlatAppearance.MouseOverBackColor = theme.IsDark
                    ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);
            }

            btnStart.BackColor = theme.Accent;
            btnStart.ForeColor = theme.AccentFore;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(96, 146, 255) : Color.FromArgb(59, 120, 246);

            btnCancel.BackColor = theme.ButtonBack;
            btnCancel.ForeColor = theme.ButtonFore;
            btnCancel.FlatAppearance.BorderColor = theme.Line;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);

            btnTheme.BackColor = theme.ButtonBack;
            btnTheme.ForeColor = theme.ButtonFore;
            btnTheme.FlatAppearance.BorderColor = theme.Line;
            btnTheme.FlatAppearance.BorderSize = 1;
            btnTheme.Text = theme.IsDark ? Strings.ThemeToLight : Strings.ThemeToDark;

            btnLang.BackColor = theme.ButtonBack;
            btnLang.ForeColor = theme.ButtonFore;
            btnLang.FlatAppearance.BorderColor = theme.Line;
            btnLang.FlatAppearance.BorderSize = 1;
            btnLang.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);
            btnLang.Text = Strings.LangButton;

            lblCountdown.ForeColor = theme.Accent;
            lblTarget.ForeColor = theme.Sub;

            LoadLogo();
            UpdateUi();
        }

        // 切换语言后刷新全部文案（不重建控件，避免丢失输入与运行状态）
        private void ApplyLanguage()
        {
            Text = Strings.AppTitle;
            lblTitle.Text = Strings.AppTitle;
            lblSub.Text = Strings.Subtitle;
            lblHour.Text = Strings.Hours;
            lblMinute.Text = Strings.Minutes;
            chkForce.Text = Strings.ForceClose;
            btnStart.Text = Strings.Start;
            btnCancel.Text = Strings.Cancel;
            btnTheme.Text = theme.IsDark ? Strings.ThemeToLight : Strings.ThemeToDark;
            btnLang.Text = Strings.LangButton;

            foreach (Control c in cardMain.Controls)
            {
                if (c is Label && c != lblHour && c != lblMinute)
                {
                    c.Text = Strings.Quick;
                    c.Size = new Size(62, 20);
                }
            }

            string[] presetTexts = Strings.PresetTexts;
            for (int i = 0; i < presets.Length && i < presetTexts.Length; i++)
            {
                presets[i].Text = presetTexts[i];
            }

            if (tray != null)
            {
                tray.Text = Strings.AppTitle;
                if (tray.ContextMenuStrip != null)
                {
                    ToolStripItem[] items = new ToolStripItem[tray.ContextMenuStrip.Items.Count];
                    tray.ContextMenuStrip.Items.CopyTo(items, 0);
                    if (items.Length >= 5)
                    {
                        items[0].Text = Strings.MenuShow;
                        items[1].Text = Strings.MenuCancel;
                        items[2].Text = Strings.MenuTheme;
                        items[3].Text = Strings.MenuLang;
                        items[4].Text = Strings.MenuExit;
                    }
                }
            }

            UpdateUi();
        }

        private void LoadLogo()
        {
            // 1zzz logo 按显示高度取合适的资源，避免大图缩放糊
            string path = Path.Combine(assetDirectory, theme.LogoName + "128.png");
            if (!File.Exists(path)) path = Path.Combine(assetDirectory, theme.LogoName + "64.png");
            if (!File.Exists(path)) return;
            try
            {
                using (Image source = Image.FromFile(path))
                {
                    logo.SetImage(new Bitmap(source, new Size(logo.Width * 2, logo.Height * 2)));
                }
            }
            catch { }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ApplyLanguage();
            if (StartLight)
            {
                theme = Theme.Light();
                ApplyTheme();
            }
            UpdateUi();
            timer.Start();

            if (QuickStartMinutes > 0 && StartSchedule(QuickStartMinutes, chkForce.Checked))
            {
                WindowState = FormWindowState.Minimized;
                ShowInTaskbar = false;
            }
        }

        private bool StartSchedule(int minutes, bool force)
        {
            if (minutes < 1)
            {
                MessageBox.Show(this, Strings.MsgMinMinutes, Strings.AppTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (minutes > MaxMinutes)
            {
                MessageBox.Show(this, string.Format(Strings.MsgTooLong, MaxMinutes), Strings.AppTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            string error;
            int seconds = minutes * 60;
            if (!ShutdownRunner.Schedule(seconds, force, out error))
            {
                scheduled = false;
                UpdateUi();
                MessageBox.Show(this,
                    Strings.MsgScheduleFailed + "\n\n" + (error.Length > 0 ? error : Strings.MsgScheduleFailedDetail),
                    Strings.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            targetTime = DateTime.Now.AddSeconds(seconds);
            forceApplied = force;
            scheduled = true;
            expired = false;
            UpdateUi();

            tray.ShowBalloonTip(4000, Strings.AppTitle,
                string.Format(Strings.BalloonSet, FormatDuration(minutes), targetTime.ToString("HH:mm:ss")),
                ToolTipIcon.Info);
            return true;
        }

        private static string FormatDuration(int minutes)
        {
            int h = minutes / 60;
            int m = minutes % 60;
            if (h > 0 && m > 0) return string.Format(Strings.DurationHourMinute, h, m);
            if (h > 0) return string.Format(Strings.DurationHour, h);
            return string.Format(Strings.DurationMinute, m);
        }

        private bool CancelSchedule(bool silent)
        {
            string message;
            bool ok = ShutdownRunner.Cancel(out message);
            scheduled = false;
            expired = false;
            UpdateUi();

            if (!silent)
            {
                MessageBox.Show(this,
                    ok ? Strings.MsgCancelled : Strings.MsgNothingToCancel,
                    Strings.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return ok;
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (scheduled && DateTime.Now >= targetTime)
            {
                scheduled = false;
                expired = true;
            }
            UpdateUi();
        }

        private void UpdateUi()
        {
            if (scheduled)
            {
                TimeSpan left = targetTime - DateTime.Now;
                if (left < TimeSpan.Zero) left = TimeSpan.Zero;

                lblCountdown.Text = string.Format("{0:00}:{1:00}:{2:00}",
                    (int)left.TotalHours, left.Minutes, left.Seconds);
                lblTarget.Text = string.Format(Strings.TargetAt, targetTime.ToString("HH:mm:ss"));
                lblStatus.Text = string.Format(Strings.StatusRunning,
                    forceApplied ? Strings.StatusRunningForce : Strings.StatusRunningGraceful);
                lblStatus.ForeColor = theme.Ok;
                btnCancel.Enabled = true;
                menuCancel.Enabled = true;
                tray.Text = Strings.AppTitle + " - " + lblCountdown.Text;
            }
            else if (expired)
            {
                lblCountdown.Text = "00:00:00";
                lblTarget.Text = "";
                lblStatus.Text = Strings.StatusExpired;
                lblStatus.ForeColor = theme.Warn;
                btnCancel.Enabled = false;
                menuCancel.Enabled = false;
                tray.Text = Strings.AppTitle;
            }
            else
            {
                lblCountdown.Text = "--:--:--";
                lblTarget.Text = "";
                lblStatus.Text = Strings.StatusIdle;
                lblStatus.ForeColor = theme.Sub;
                btnCancel.Enabled = false;
                menuCancel.Enabled = false;
                tray.Text = Strings.AppTitle;
            }
        }

        private void ShowWindow()
        {
            ShowInTaskbar = true;
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && scheduled)
            {
                DialogResult result = MessageBox.Show(this,
                    string.Format(Strings.MsgCloseRunning, targetTime.ToString("HH:mm:ss")),
                    Strings.AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    CancelSchedule(true);
                }
                else if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    Hide();
                    ShowInTaskbar = false;
                    return;
                }
                else
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                timer.Stop();
                tray.Visible = false;
                tray.Dispose();
            }
        }
    }

    // 无 UI 纯净版：与旧版行为一致，供只需要"点一下"的用户使用
    internal sealed class CleanForm : Form
    {
        private readonly NumericUpDown numMinutes;
        private readonly CheckBox chkForce;
        private readonly Button btnStart;
        private readonly Button btnCancel;
        private readonly Label lblStatus;
        private readonly Label lblCountdown;
        private readonly Label lblTitle;
        private readonly Label lblTip;
        private readonly Label lblUnit;
        private readonly Label lblMinute;
        private readonly Button btnLang;
        private readonly Button btnTheme;
        private readonly LogoBox logo;
        private readonly Button[] presets;
        private readonly Timer timer;
        private readonly NotifyIcon tray;

        private DateTime targetTime;
        private bool scheduled;
        private bool expired;
        private bool forceApplied;
        private Theme theme;

        public int QuickStartMinutes;
        public bool StartLight;

        public CleanForm()
        {
            theme = Theme.Dark();
            Text = Strings.CleanTitle;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(410, 356);
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);

            try
            {
                string iconPath = Path.Combine(ShutdownRunner.ResolveAssetDirectory(), "clock.ico");
                if (File.Exists(iconPath)) Icon = new Icon(iconPath);
            }
            catch { }

            lblTitle = new Label();
            lblTitle.Text = Strings.AppTitle;
            lblTitle.Font = new Font("Microsoft YaHei", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(70, 14);
            lblTitle.Size = new Size(202, 30);
            Controls.Add(lblTitle);

            logo = new LogoBox();
            logo.Location = new Point(20, 14);
            logo.Size = new Size(40, 40);
            Controls.Add(logo);

            lblTip = new Label();
            lblTip.Text = Strings.CleanTip;
            lblTip.Location = new Point(22, 66);
            lblTip.Size = new Size(370, 20);
            Controls.Add(lblTip);

            lblUnit = new Label();
            lblUnit.Text = Strings.CountdownLabel;
            lblUnit.Location = new Point(22, 104);
            lblUnit.Size = new Size(76, 24);
            Controls.Add(lblUnit);

            numMinutes = new NumericUpDown();
            numMinutes.Minimum = 1;
            numMinutes.Maximum = MainForm.MaxMinutes;
            numMinutes.Value = 30;
            numMinutes.Location = new Point(104, 100);
            numMinutes.Size = new Size(90, 28);
            numMinutes.TextAlign = HorizontalAlignment.Center;
            Controls.Add(numMinutes);

            lblMinute = new Label();
            lblMinute.Text = Strings.MinutesLater;
            lblMinute.Location = new Point(202, 104);
            lblMinute.Size = new Size(90, 24);
            Controls.Add(lblMinute);

            int[] presets = new int[] { 15, 30, 60, 120 };
            string[] presetTexts = Strings.CleanPresetTexts;
            this.presets = new Button[presets.Length];
            for (int i = 0; i < presets.Length; i++)
            {
                Button preset = new Button();
                preset.Text = presetTexts[i];
                preset.Location = new Point(20 + i * 93, 140);
                preset.Size = new Size(85, 32);
                preset.FlatStyle = FlatStyle.Flat;
                preset.Cursor = Cursors.Hand;
                int minutes = presets[i];
                preset.Click += delegate { StartSchedule(minutes, chkForce.Checked); };
                this.presets[i] = preset;
                Controls.Add(preset);
            }

            btnTheme = new Button();
            btnTheme.Text = Strings.ThemeToLight;
            btnTheme.Location = new Point(278, 18);
            btnTheme.Size = new Size(53, 30);
            btnTheme.FlatStyle = FlatStyle.Flat;
            btnTheme.Cursor = Cursors.Hand;
            btnTheme.Click += delegate
            {
                theme = theme.IsDark ? Theme.Light() : Theme.Dark();
                ApplyTheme();
            };
            Controls.Add(btnTheme);

            btnLang = new Button();
            btnLang.Text = Strings.LangButton;
            btnLang.Location = new Point(337, 18);
            btnLang.Size = new Size(53, 30);
            btnLang.FlatStyle = FlatStyle.Flat;
            btnLang.FlatAppearance.BorderSize = 1;
            btnLang.Cursor = Cursors.Hand;
            btnLang.Click += delegate
            {
                Strings.IsEnglish = !Strings.IsEnglish;
                ApplyLanguage();
            };
            Controls.Add(btnLang);

            chkForce = new CheckBox();
            chkForce.Text = Strings.ForceClose;
            chkForce.Location = new Point(20, 186);
            chkForce.Size = new Size(370, 24);
            chkForce.FlatStyle = FlatStyle.Flat;
            Controls.Add(chkForce);

            btnStart = new Button();
            btnStart.Text = Strings.Start;
            btnStart.Location = new Point(20, 220);
            btnStart.Size = new Size(178, 44);
            btnStart.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += delegate { StartSchedule((int)numMinutes.Value, chkForce.Checked); };
            Controls.Add(btnStart);

            btnCancel = new Button();
            btnCancel.Text = Strings.Cancel;
            btnCancel.Location = new Point(212, 220);
            btnCancel.Size = new Size(178, 44);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += delegate { CancelSchedule(false); };
            Controls.Add(btnCancel);

            lblStatus = new Label();
            lblStatus.Location = new Point(22, 280);
            lblStatus.Size = new Size(370, 20);
            Controls.Add(lblStatus);

            lblCountdown = new Label();
            lblCountdown.Location = new Point(22, 304);
            lblCountdown.Size = new Size(370, 32);
            lblCountdown.Font = new Font("Microsoft YaHei", 15F, FontStyle.Bold, GraphicsUnit.Point);
            Controls.Add(lblCountdown);

            AcceptButton = btnStart;

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += delegate
            {
                if (scheduled && DateTime.Now >= targetTime)
                {
                    scheduled = false;
                    expired = true;
                }
                UpdateUi();
            };

            tray = new NotifyIcon();
            tray.Icon = Icon ?? SystemIcons.Application;
            tray.Text = Strings.CleanTitle;
            tray.Visible = true;
            tray.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ShowInTaskbar = true;
                    Show();
                    WindowState = FormWindowState.Normal;
                    Activate();
                }
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem menuShow = new ToolStripMenuItem(Strings.MenuShow);
            menuShow.Click += delegate
            {
                ShowInTaskbar = true;
                Show();
                WindowState = FormWindowState.Normal;
                Activate();
            };
            ToolStripMenuItem menuCancelItem = new ToolStripMenuItem(Strings.MenuCancel);
            menuCancelItem.Click += delegate { CancelSchedule(false); };
            ToolStripMenuItem menuLang = new ToolStripMenuItem(Strings.MenuLang);
            menuLang.Click += delegate
            {
                Strings.IsEnglish = !Strings.IsEnglish;
                ApplyLanguage();
            };
            ToolStripMenuItem menuExit = new ToolStripMenuItem(Strings.MenuExit);
            menuExit.Click += delegate { Close(); };
            menu.Items.AddRange(new ToolStripItem[]
            {
                menuShow, menuCancelItem, menuLang, new ToolStripSeparator(), menuExit
            });
            tray.ContextMenuStrip = menu;

            ApplyTheme();
            UpdateUi();
        }

        private void ApplyTheme()
        {
            BackColor = theme.Back;
            ForeColor = theme.Fore;

            lblTitle.ForeColor = theme.Fore;
            lblTip.ForeColor = theme.Sub;
            lblUnit.ForeColor = theme.Sub;
            lblMinute.ForeColor = theme.Sub;

            numMinutes.BackColor = theme.InputBack;
            numMinutes.ForeColor = theme.InputFore;

            chkForce.ForeColor = theme.Fore;

            foreach (Button preset in presets)
            {
                preset.BackColor = theme.ButtonBack;
                preset.ForeColor = theme.ButtonFore;
                preset.FlatAppearance.BorderColor = theme.Line;
                preset.FlatAppearance.BorderSize = 1;
                preset.FlatAppearance.MouseOverBackColor = theme.IsDark
                    ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);
            }

            btnStart.BackColor = theme.Accent;
            btnStart.ForeColor = theme.AccentFore;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(96, 146, 255) : Color.FromArgb(59, 120, 246);

            btnCancel.BackColor = theme.ButtonBack;
            btnCancel.ForeColor = theme.ButtonFore;
            btnCancel.FlatAppearance.BorderColor = theme.Line;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);

            btnTheme.BackColor = theme.ButtonBack;
            btnTheme.ForeColor = theme.ButtonFore;
            btnTheme.FlatAppearance.BorderColor = theme.Line;
            btnTheme.FlatAppearance.BorderSize = 1;
            btnTheme.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);
            btnTheme.Text = theme.IsDark ? Strings.ThemeToLight : Strings.ThemeToDark;

            btnLang.BackColor = theme.ButtonBack;
            btnLang.ForeColor = theme.ButtonFore;
            btnLang.FlatAppearance.BorderColor = theme.Line;
            btnLang.FlatAppearance.BorderSize = 1;
            btnLang.FlatAppearance.MouseOverBackColor = theme.IsDark
                ? Color.FromArgb(52, 57, 78) : Color.FromArgb(238, 241, 249);
            btnLang.Text = Strings.LangButton;

            lblCountdown.ForeColor = theme.Accent;

            LoadClockLogo();
            UpdateUi();
        }

        private void LoadClockLogo()
        {
            string directory = ShutdownRunner.ResolveAssetDirectory();
            string path = Path.Combine(directory, "clock_128.png");
            if (!File.Exists(path)) path = Path.Combine(directory, "clock_64.png");
            if (!File.Exists(path)) return;
            try
            {
                using (Image source = Image.FromFile(path))
                {
                    logo.SetImage(new Bitmap(source, new Size(logo.Width * 2, logo.Height * 2)));
                }
            }
            catch { }
        }

        private void ApplyLanguage()
        {
            Text = Strings.CleanTitle;
            lblTitle.Text = Strings.AppTitle;
            lblTip.Text = Strings.CleanTip;
            lblUnit.Text = Strings.CountdownLabel;
            lblMinute.Text = Strings.MinutesLater;
            chkForce.Text = Strings.ForceClose;
            btnStart.Text = Strings.Start;
            btnCancel.Text = Strings.Cancel;
            btnTheme.Text = theme.IsDark ? Strings.ThemeToLight : Strings.ThemeToDark;
            btnLang.Text = Strings.LangButton;

            string[] presetTexts = Strings.CleanPresetTexts;
            for (int i = 0; i < presets.Length && i < presetTexts.Length; i++)
            {
                presets[i].Text = presetTexts[i];
            }

            if (tray != null)
            {
                tray.Text = Strings.CleanTitle;
                if (tray.ContextMenuStrip != null)
                {
                    ToolStripItem[] items = new ToolStripItem[tray.ContextMenuStrip.Items.Count];
                    tray.ContextMenuStrip.Items.CopyTo(items, 0);
                    if (items.Length >= 4)
                    {
                        items[0].Text = Strings.MenuShow;
                        items[1].Text = Strings.MenuCancel;
                        items[2].Text = Strings.MenuLang;
                        items[3].Text = Strings.MenuExit;
                    }
                }
            }

            UpdateUi();
        }


        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (StartLight)
            {
                theme = Theme.Light();
                ApplyTheme();
            }
            ApplyLanguage();
            UpdateUi();
            timer.Start();

            if (QuickStartMinutes > 0 && StartSchedule(QuickStartMinutes, chkForce.Checked))
            {
                WindowState = FormWindowState.Minimized;
                ShowInTaskbar = false;
            }
        }

        private bool StartSchedule(int minutes, bool force)
        {
            string error;
            int seconds = minutes * 60;
            if (!ShutdownRunner.Schedule(seconds, force, out error))
            {
                scheduled = false;
                UpdateUi();
                MessageBox.Show(this,
                    Strings.MsgScheduleFailed + "\n\n" + (error.Length > 0 ? error : Strings.MsgScheduleFailedDetail),
                    Strings.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            targetTime = DateTime.Now.AddSeconds(seconds);
            forceApplied = force;
            scheduled = true;
            expired = false;
            UpdateUi();

            tray.ShowBalloonTip(4000, Strings.AppTitle,
                string.Format(Strings.BalloonSet, string.Format(Strings.DurationMinute, minutes), targetTime.ToString("HH:mm:ss")),
                ToolTipIcon.Info);
            return true;
        }

        private bool CancelSchedule(bool silent)
        {
            string message;
            bool ok = ShutdownRunner.Cancel(out message);
            scheduled = false;
            expired = false;
            UpdateUi();

            if (!silent)
            {
                MessageBox.Show(this,
                    ok ? Strings.MsgCancelled : Strings.MsgNothingToCancel,
                    Strings.AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return ok;
        }

        private void UpdateUi()
        {
            if (scheduled)
            {
                TimeSpan left = targetTime - DateTime.Now;
                if (left < TimeSpan.Zero) left = TimeSpan.Zero;

                lblCountdown.Text = string.Format(Strings.Remaining,
                    (int)left.TotalHours, left.Minutes, left.Seconds);
                lblStatus.Text = string.Format(Strings.SetSuccess,
                    targetTime.ToString("HH:mm:ss"),
                    forceApplied ? Strings.StatusRunningForce : Strings.StatusRunningGraceful);
                lblStatus.ForeColor = theme.Ok;
                tray.Text = Strings.AppTitle + " - " + lblCountdown.Text;
            }
            else if (expired)
            {
                lblCountdown.Text = string.Format(Strings.Remaining, 0, 0, 0);
                lblStatus.Text = Strings.StatusExpired;
                lblStatus.ForeColor = theme.Warn;
                tray.Text = Strings.AppTitle;
            }
            else
            {
                lblCountdown.Text = "";
                lblStatus.Text = Strings.StatusIdle;
                lblStatus.ForeColor = theme.Sub;
                tray.Text = Strings.AppTitle;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && scheduled)
            {
                DialogResult result = MessageBox.Show(this,
                    string.Format(Strings.MsgCloseRunning, targetTime.ToString("HH:mm:ss")),
                    Strings.AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    CancelSchedule(true);
                }
                else if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    Hide();
                    ShowInTaskbar = false;
                    return;
                }
                else
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                timer.Stop();
                tray.Visible = false;
                tray.Dispose();
            }
        }
    }
}
