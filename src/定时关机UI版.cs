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
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string[] cleanArgs = null;
            int quickMinutes = 0;
            bool startLight = false;

            if (args != null && args.Length > 0)
            {
                string first = args[0].Trim();
                if (string.Equals(first, "--clean", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(first, "/clean", StringComparison.OrdinalIgnoreCase))
                {
                    cleanArgs = new string[args.Length - 1];
                    Array.Copy(args, 1, cleanArgs, 0, args.Length - 1);
                }
                else if (string.Equals(first, "--light", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(first, "/light", StringComparison.OrdinalIgnoreCase))
                {
                    startLight = true;
                    if (args.Length > 1)
                    {
                        int m;
                        if (int.TryParse(args[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out m)
                            && m >= 1 && m <= MainForm.MaxMinutes)
                        {
                            quickMinutes = m;
                        }
                    }
                }
                else if (int.TryParse(first, NumberStyles.Integer, CultureInfo.InvariantCulture, out quickMinutes)
                    && quickMinutes >= 1 && quickMinutes <= MainForm.MaxMinutes)
                {
                    // 正常带分钟数启动
                }
                else
                {
                    quickMinutes = -1;
                }
            }

            if (cleanArgs != null)
            {
                CleanForm clean = new CleanForm();
                if (cleanArgs.Length > 0)
                {
                    int minutes;
                    if (int.TryParse(cleanArgs[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out minutes)
                        && minutes >= 1 && minutes <= MainForm.MaxMinutes)
                    {
                        clean.QuickStartMinutes = minutes;
                    }
                }
                Application.Run(clean);
                return;
            }

            MainForm form = new MainForm();
            form.StartLight = startLight;

            if (quickMinutes == -1)
            {
                MessageBox.Show(
                    "用法：定时关机.exe [分钟数]\n"
                    + "      定时关机.exe --clean [分钟数]   （无 UI 纯净版）\n\n"
                    + "例如：定时关机.exe 30        30 分钟后关机（UI 版）\n"
                    + "      定时关机.exe --clean 30  30 分钟后关机（纯净版）",
                    "定时关机", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            assetDirectory = ResolveAssetDirectory();
            theme = Theme.Dark();

            Text = "定时关机";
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

        private static string ResolveAssetDirectory()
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

        private void BuildLayout()
        {
            // 顶部：logo + 标题 + 主题按钮
            logo = new LogoBox();
            logo.Location = new Point(22, 18);
            logo.Size = new Size(44, 44);
            Controls.Add(logo);

            lblTitle = new Label();
            lblTitle.Text = "定时关机";
            lblTitle.Font = new Font("Microsoft YaHei", 17F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(76, 16);
            lblTitle.Size = new Size(200, 30);
            Controls.Add(lblTitle);

            lblSub = new Label();
            lblSub.Text = "设定多久之后自动关机，到点由系统执行";
            lblSub.Location = new Point(78, 45);
            lblSub.Size = new Size(280, 20);
            Controls.Add(lblSub);

            btnTheme = new Button();
            btnTheme.Text = "浅色";
            btnTheme.Location = new Point(372, 22);
            btnTheme.Size = new Size(66, 32);
            btnTheme.FlatStyle = FlatStyle.Flat;
            btnTheme.Cursor = Cursors.Hand;
            btnTheme.Click += delegate
            {
                theme = theme.IsDark ? Theme.Light() : Theme.Dark();
                ApplyTheme();
            };
            Controls.Add(btnTheme);

            // 主卡片：时间设置
            cardMain = new RoundedPanel();
            cardMain.Location = new Point(20, 76);
            cardMain.Size = new Size(420, 216);
            Controls.Add(cardMain);

            lblHour = new Label();
            lblHour.Text = "小时";
            lblHour.Location = new Point(20, 16);
            lblHour.Size = new Size(40, 20);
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
            lblMinute.Text = "分钟";
            lblMinute.Location = new Point(112, 16);
            lblMinute.Size = new Size(40, 20);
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
            lblQuick.Text = "快捷";
            lblQuick.Location = new Point(204, 16);
            lblQuick.Size = new Size(40, 20);
            cardMain.Controls.Add(lblQuick);

            presets = new Button[6];
            int[] presetMinutes = new int[] { 15, 30, 60, 120, 180, 360 };
            string[] presetTexts = new string[] { "15分", "30分", "1小时", "2小时", "3小时", "6小时" };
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
            chkForce.Text = "强制关闭未保存的程序（勾选后到点不提示保存）";
            chkForce.Location = new Point(20, 122);
            chkForce.Size = new Size(380, 24);
            chkForce.FlatStyle = FlatStyle.Flat;
            cardMain.Controls.Add(chkForce);

            btnStart = new Button();
            btnStart.Text = "开始定时关机";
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
            btnCancel.Text = "取消定时";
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
            tray.Text = "定时关机";
            tray.Visible = true;
            tray.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) ShowWindow();
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem menuShow = new ToolStripMenuItem("显示主窗口");
            menuShow.Click += delegate { ShowWindow(); };
            menuCancel = new ToolStripMenuItem("取消定时关机");
            menuCancel.Click += delegate { CancelSchedule(false); };
            ToolStripMenuItem menuTheme = new ToolStripMenuItem("切换深色/浅色");
            menuTheme.Click += delegate
            {
                theme = theme.IsDark ? Theme.Light() : Theme.Dark();
                ApplyTheme();
            };
            ToolStripMenuItem menuExit = new ToolStripMenuItem("退出");
            menuExit.Click += delegate { Close(); };

            menu.Items.AddRange(new ToolStripItem[]
            {
                menuShow, menuCancel, menuTheme, new ToolStripSeparator(), menuExit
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
            btnTheme.Text = theme.IsDark ? "浅色" : "深色";

            lblCountdown.ForeColor = theme.Accent;
            lblTarget.ForeColor = theme.Sub;

            LoadLogo();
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
                MessageBox.Show(this, "请至少设置 1 分钟。", "定时关机",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (minutes > MaxMinutes)
            {
                MessageBox.Show(this, "时间过长，最多支持 " + MaxMinutes + " 分钟。", "定时关机",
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
                    "设置定时关机失败。\n\n" + (error.Length > 0 ? error : "shutdown.exe 调用失败"),
                    "定时关机", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            targetTime = DateTime.Now.AddSeconds(seconds);
            forceApplied = force;
            scheduled = true;
            expired = false;
            UpdateUi();

            tray.ShowBalloonTip(4000, "定时关机",
                string.Format("已设置 {0} 后自动关机（{1}）。", FormatDuration(minutes), targetTime.ToString("HH:mm:ss")),
                ToolTipIcon.Info);
            return true;
        }

        private static string FormatDuration(int minutes)
        {
            int h = minutes / 60;
            int m = minutes % 60;
            if (h > 0 && m > 0) return h + " 小时 " + m + " 分钟";
            if (h > 0) return h + " 小时";
            return m + " 分钟";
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
                    ok ? "已取消定时关机。" : "没有可取消的定时关机计划。",
                    "定时关机", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                lblTarget.Text = string.Format("预计 {0} 关机", targetTime.ToString("HH:mm:ss"));
                lblStatus.Text = string.Format("定时进行中（{0}）", forceApplied ? "强制关闭程序" : "允许程序先保存");
                lblStatus.ForeColor = theme.Ok;
                btnCancel.Enabled = true;
                menuCancel.Enabled = true;
                tray.Text = "定时关机 - " + lblCountdown.Text;
            }
            else if (expired)
            {
                lblCountdown.Text = "00:00:00";
                lblTarget.Text = "";
                lblStatus.Text = "倒计时已结束。若电脑没有关机，说明计划被其它程序取消。";
                lblStatus.ForeColor = theme.Warn;
                btnCancel.Enabled = false;
                menuCancel.Enabled = false;
                tray.Text = "定时关机";
            }
            else
            {
                lblCountdown.Text = "--:--:--";
                lblTarget.Text = "";
                lblStatus.Text = "当前没有定时关机计划。";
                lblStatus.ForeColor = theme.Sub;
                btnCancel.Enabled = false;
                menuCancel.Enabled = false;
                tray.Text = "定时关机";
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
                    string.Format("定时关机计划仍在进行（{0} 关机）。\n\n"
                        + "是：取消计划并退出\n否：保留计划，最小化到托盘\n取消：返回",
                        targetTime.ToString("HH:mm:ss")),
                    "定时关机", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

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
        private readonly Timer timer;
        private readonly NotifyIcon tray;

        private DateTime targetTime;
        private bool scheduled;
        private bool expired;
        private bool forceApplied;

        public int QuickStartMinutes;

        public CleanForm()
        {
            Text = "定时关机（纯净版）";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(410, 330);
            BackColor = Color.White;
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);

            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "app.ico");
                if (File.Exists(iconPath)) Icon = new Icon(iconPath);
            }
            catch { }

            Label lblTitle = new Label();
            lblTitle.Text = "定时关机";
            lblTitle.Font = new Font("Microsoft YaHei", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Size = new Size(370, 34);
            Controls.Add(lblTitle);

            Label lblTip = new Label();
            lblTip.Text = "设置多少分钟之后自动关机，到点由系统执行。";
            lblTip.ForeColor = Color.FromArgb(110, 110, 110);
            lblTip.Location = new Point(22, 54);
            lblTip.Size = new Size(370, 20);
            Controls.Add(lblTip);

            Label lblUnit = new Label();
            lblUnit.Text = "关机倒计时";
            lblUnit.Location = new Point(22, 92);
            lblUnit.Size = new Size(76, 24);
            Controls.Add(lblUnit);

            numMinutes = new NumericUpDown();
            numMinutes.Minimum = 1;
            numMinutes.Maximum = MainForm.MaxMinutes;
            numMinutes.Value = 30;
            numMinutes.Location = new Point(104, 88);
            numMinutes.Size = new Size(90, 28);
            numMinutes.TextAlign = HorizontalAlignment.Center;
            Controls.Add(numMinutes);

            Label lblMinute = new Label();
            lblMinute.Text = "分钟后关机";
            lblMinute.Location = new Point(202, 92);
            lblMinute.Size = new Size(90, 24);
            Controls.Add(lblMinute);

            int[] presets = new int[] { 15, 30, 60, 120 };
            for (int i = 0; i < presets.Length; i++)
            {
                Button preset = new Button();
                preset.Text = presets[i] + " 分钟";
                preset.Location = new Point(20 + i * 93, 128);
                preset.Size = new Size(85, 32);
                preset.FlatStyle = FlatStyle.System;
                int minutes = presets[i];
                preset.Click += delegate { StartSchedule(minutes, chkForce.Checked); };
                Controls.Add(preset);
            }

            chkForce = new CheckBox();
            chkForce.Text = "强制关闭未保存的程序（勾选后不会提示保存）";
            chkForce.Location = new Point(20, 172);
            chkForce.Size = new Size(370, 24);
            Controls.Add(chkForce);

            btnStart = new Button();
            btnStart.Text = "开始定时关机";
            btnStart.Location = new Point(20, 206);
            btnStart.Size = new Size(178, 44);
            btnStart.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.BackColor = Color.FromArgb(0, 122, 204);
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += delegate { StartSchedule((int)numMinutes.Value, chkForce.Checked); };
            Controls.Add(btnStart);

            btnCancel = new Button();
            btnCancel.Text = "取消定时";
            btnCancel.Location = new Point(212, 206);
            btnCancel.Size = new Size(178, 44);
            btnCancel.FlatStyle = FlatStyle.System;
            btnCancel.Click += delegate { CancelSchedule(false); };
            Controls.Add(btnCancel);

            lblStatus = new Label();
            lblStatus.Location = new Point(22, 262);
            lblStatus.Size = new Size(370, 20);
            Controls.Add(lblStatus);

            lblCountdown = new Label();
            lblCountdown.Location = new Point(22, 284);
            lblCountdown.Size = new Size(370, 32);
            lblCountdown.Font = new Font("Microsoft YaHei", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblCountdown.ForeColor = Color.FromArgb(0, 122, 204);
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
            tray.Text = "定时关机（纯净版）";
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
            ToolStripMenuItem menuShow = new ToolStripMenuItem("显示主窗口");
            menuShow.Click += delegate
            {
                ShowInTaskbar = true;
                Show();
                WindowState = FormWindowState.Normal;
                Activate();
            };
            ToolStripMenuItem menuCancelItem = new ToolStripMenuItem("取消定时关机");
            menuCancelItem.Click += delegate { CancelSchedule(false); };
            ToolStripMenuItem menuExit = new ToolStripMenuItem("退出");
            menuExit.Click += delegate { Close(); };
            menu.Items.AddRange(new ToolStripItem[]
            {
                menuShow, menuCancelItem, new ToolStripSeparator(), menuExit
            });
            tray.ContextMenuStrip = menu;

            UpdateUi();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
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
                    "设置定时关机失败。\n\n" + (error.Length > 0 ? error : "shutdown.exe 调用失败"),
                    "定时关机", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            targetTime = DateTime.Now.AddSeconds(seconds);
            forceApplied = force;
            scheduled = true;
            expired = false;
            UpdateUi();

            tray.ShowBalloonTip(4000, "定时关机",
                string.Format("已设置 {0} 分钟后自动关机（{1}）。", minutes, targetTime.ToString("HH:mm:ss")),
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
                    ok ? "已取消定时关机。" : "没有可取消的定时关机计划。",
                    "定时关机", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return ok;
        }

        private void UpdateUi()
        {
            if (scheduled)
            {
                TimeSpan left = targetTime - DateTime.Now;
                if (left < TimeSpan.Zero) left = TimeSpan.Zero;

                lblCountdown.Text = string.Format("剩余 {0:00}:{1:00}:{2:00}",
                    (int)left.TotalHours, left.Minutes, left.Seconds);
                lblStatus.Text = string.Format("已设置：{0} 自动关机（{1}）",
                    targetTime.ToString("HH:mm:ss"),
                    forceApplied ? "强制关闭程序" : "允许程序先保存");
                lblStatus.ForeColor = Color.FromArgb(0, 120, 60);
                tray.Text = "定时关机 - " + lblCountdown.Text;
            }
            else if (expired)
            {
                lblCountdown.Text = "剩余 00:00:00";
                lblStatus.Text = "倒计时已结束。若电脑没有关机，说明计划被其它程序取消。";
                lblStatus.ForeColor = Color.FromArgb(200, 120, 0);
                tray.Text = "定时关机";
            }
            else
            {
                lblCountdown.Text = "";
                lblStatus.Text = "当前没有定时关机计划。";
                lblStatus.ForeColor = Color.FromArgb(110, 110, 110);
                tray.Text = "定时关机";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && scheduled)
            {
                DialogResult result = MessageBox.Show(this,
                    string.Format("定时关机计划仍在进行（{0} 关机）。\n\n"
                        + "是：取消计划并退出\n否：保留计划，最小化到托盘\n取消：返回",
                        targetTime.ToString("HH:mm:ss")),
                    "定时关机", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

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
