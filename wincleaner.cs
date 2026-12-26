using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinCleaner
{
    static class Native
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        [DllImport("shell32.dll")]
        public static extern void SHChangeNotify(int eventId, uint flags, IntPtr item1, IntPtr item2);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
    }

    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(16, 15, 17);
        public static readonly Color Card = Color.FromArgb(26, 24, 27);
        public static readonly Color Border = Color.FromArgb(51, 46, 51);
        public static readonly Color Accent = Color.FromArgb(229, 57, 53);
        public static readonly Color AccentDark = Color.FromArgb(198, 40, 40);
        public static readonly Color AccentLight = Color.FromArgb(255, 82, 82);
        public static readonly Color BtnHover = Color.FromArgb(42, 37, 42);
        public static readonly Color TextPrimary = Color.White;
        public static readonly Color TextSecond = Color.FromArgb(176, 168, 173);
        public static readonly Color Success = Color.FromArgb(76, 175, 80);
        public static readonly Color LogBg = Color.FromArgb(13, 12, 14);
        public static readonly Color TrackBg = Color.FromArgb(30, 28, 32);
    }

    static class RoundedRect
    {
        public static GraphicsPath Path(Rectangle r, int radius)
        {
            var p = new GraphicsPath();
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    class RoundedButton : Control
    {
        private bool _hover;
        private bool _primary;
        private bool _enabled = true;

        public bool Primary { get { return _primary; } set { _primary = value; Invalidate(); } }
        public new bool Enabled { get { return _enabled; } set { _enabled = value; Invalidate(); } }

        public RoundedButton()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Height = 36;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9.5F);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundedRect.Path(r, 8))
            {
                Color bg, fg, bd;
                if (!_enabled) { bg = Color.FromArgb(22, 20, 23); fg = Color.FromArgb(85, 80, 84); bd = Color.FromArgb(32, 29, 33); }
                else if (_primary)
                {
                    bg = _hover ? Theme.AccentLight : Theme.Accent;
                    fg = Color.White;
                    bd = Theme.AccentDark;
                }
                else
                {
                    bg = _hover ? Theme.BtnHover : Theme.Card;
                    fg = Theme.TextPrimary;
                    bd = _hover ? Theme.Accent : Theme.Border;
                }

                if (_primary && _enabled)
                {
                    using (var br = new LinearGradientBrush(r, Theme.AccentDark, Theme.AccentLight, LinearGradientMode.Horizontal))
                        g.FillPath(br, path);
                    if (_hover)
                        using (var ov = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
                            g.FillPath(ov, path);
                }
                else using (var br = new SolidBrush(bg)) g.FillPath(br, path);

                using (var pen = new Pen(bd, 1.3f)) g.DrawPath(pen, path);

                var sz = g.MeasureString(Text, Font);
                using (var br = new SolidBrush(fg))
                    g.DrawString(Text, Font, br, (Width - sz.Width) / 2f, (Height - sz.Height) / 2f);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (_enabled && e.Button == MouseButtons.Left) base.OnClick(e);
            base.OnMouseDown(e);
        }
    }

    class CardPanel : Panel
    {
        public CardPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Card;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var p = RoundedRect.Path(r, 10))
            using (var br = new SolidBrush(Theme.Card)) g.FillPath(br, p);
            using (var p = RoundedRect.Path(r, 10))
            using (var pen = new Pen(Theme.Border, 1.2f)) g.DrawPath(pen, p);
        }
    }

    class ProgressBar2 : Control
    {
        private int _value, _max = 100;
        public int Value { get { return _value; } set { _value = Math.Max(0, Math.Min(value, _max)); Invalidate(); } }
        public int Maximum { get { return _max; } set { _max = Math.Max(1, value); Invalidate(); } }
        public ProgressBar2()
        {
            DoubleBuffered = true;
            Height = 8;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var p = RoundedRect.Path(r, 5))
            using (var br = new SolidBrush(Theme.TrackBg)) g.FillPath(br, p);

            if (_value > 0)
            {
                int w = Math.Max(1, (int)(Width * ((float)_value / _max)));
                var fr = new Rectangle(0, 0, Math.Min(w, Width - 1), Height - 1);
                using (var p = RoundedRect.Path(fr, 5))
                using (var br = new LinearGradientBrush(fr, Theme.AccentDark, Theme.AccentLight, LinearGradientMode.Horizontal))
                    g.FillPath(br, p);
            }
        }
    }

    class StatusPanel : Control
    {
        private string _text = "Готов к работе";
        private bool _success;
        public new string Text { get { return _text; } set { _text = value; Invalidate(); } }
        public bool Success { get { return _success; } set { _success = value; Invalidate(); } }

        public StatusPanel()
        {
            DoubleBuffered = true;
            Height = 34;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Font = new Font("Segoe UI", 9.5F);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var p = RoundedRect.Path(r, 8))
            using (var br = new SolidBrush(Theme.Card)) g.FillPath(br, p);
            using (var p = RoundedRect.Path(r, 8))
            using (var pen = new Pen(_success ? Theme.Success : Theme.Border, 1.2f)) g.DrawPath(pen, p);

            float x = 14;
            float cy = Height / 2f;
            if (_success)
            {
                using (var pen = new Pen(Theme.Success, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(pen, x + 4, cy, x + 7, cy + 3);
                    g.DrawLine(pen, x + 7, cy + 3, x + 13, cy - 4);
                }
            }
            else
            {
                using (var pen = new Pen(Theme.TextSecond, 1.5f))
                    g.DrawEllipse(pen, x + 3, cy - 5, 10, 10);
            }
            x += 24;
            using (var br = new SolidBrush(_success ? Theme.Success : Theme.TextSecond))
                g.DrawString(_text, Font, br, x, (Height - Font.Height) / 2f);
        }
    }

    class DarkLogBox : TextBox
    {
        public DarkLogBox()
        {
            Multiline = true;
            ReadOnly = true;
            ScrollBars = ScrollBars.Vertical;
            BorderStyle = BorderStyle.None;
            BackColor = Theme.LogBg;
            ForeColor = Theme.TextSecond;
            Font = new Font("Consolas", 9.5F);
        }
        public void AppendLog(string msg)
        {
            if (InvokeRequired) { BeginInvoke(new Action<string>(AppendLog), msg); return; }
            string p = msg.StartsWith("ОШИБКА") ? "✗ " : (msg.Contains("Готово") ? "✓ " : "  ");
            AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + p + msg + Environment.NewLine);
            SelectionStart = TextLength;
            SelectionLength = 0;
            ScrollToCaret();
        }
        public void ClearLog()
        {
            if (InvokeRequired) { BeginInvoke(new Action(ClearLog)); return; }
            Clear();
        }
    }

    public class MainForm : Form
    {
        private RoundedButton btnTemp, btnDx, btnBin, btnOld, btnAll;
        private ProgressBar2 progress;
        private StatusPanel status;
        private DarkLogBox log;
        private CardPanel buttonsCard;

        public MainForm()
        {
            InitForm();
            InitControls();
        }

        private void InitForm()
        {
            Text = "WinCleaner";
            Size = new Size(620, 540);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Theme.Bg;
            DoubleBuffered = true;

            try { int v = 1; Native.DwmSetWindowAttribute(Handle, 20, ref v, sizeof(int)); } catch { }
        }

        private void InitControls()
        {
            int pad = 20;
            int w = ClientSize.Width - pad * 2;

            Controls.Add(new Label
            {
                Text = "WinCleaner",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                BackColor = Color.Transparent,
                Location = new Point(pad, 18),
                Size = new Size(w, 32)
            });
            Controls.Add(new Label
            {
                Text = "Очистка Temp, DXCache, корзины и старых файлов",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Theme.TextSecond,
                BackColor = Color.Transparent,
                Location = new Point(pad, 52),
                Size = new Size(w, 20)
            });

            buttonsCard = new CardPanel { Location = new Point(pad, 82), Size = new Size(w, 110) };
            int bw = (w - 20 - 16) / 3;
            int bh = 36;
            int y1 = 12, y2 = 56;

            btnTemp = new RoundedButton { Text = "Temp", Size = new Size(bw, bh), Location = new Point(10, y1) };
            btnDx = new RoundedButton { Text = "DXCache", Size = new Size(bw, bh), Location = new Point(10 + bw + 8, y1) };
            btnBin = new RoundedButton { Text = "Корзина", Size = new Size(bw, bh), Location = new Point(10 + (bw + 8) * 2, y1) };
            btnOld = new RoundedButton { Text = "Старые файлы 30+ дней", Size = new Size(bw * 2 + 8, bh), Location = new Point(10, y2) };
            btnAll = new RoundedButton { Text = "Очистить всё", Size = new Size(bw, bh), Location = new Point(10 + (bw + 8) * 2, y2), Primary = true };

            btnTemp.Click += (s, e) => RunTask(() => CleanTemp());
            btnDx.Click += (s, e) => RunTask(() => CleanDxCache());
            btnBin.Click += (s, e) => RunTask(() => CleanRecycle());
            btnOld.Click += (s, e) => RunTask(() => CleanOldFiles());
            btnAll.Click += (s, e) => RunTask(() => CleanAll());

            buttonsCard.Controls.AddRange(new Control[] { btnTemp, btnDx, btnBin, btnOld, btnAll });
            Controls.Add(buttonsCard);

            int py = 206;
            Controls.Add(new Label
            {
                Text = "Прогресс",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Theme.TextSecond,
                BackColor = Color.Transparent,
                Location = new Point(pad, py),
                AutoSize = true
            });
            progress = new ProgressBar2 { Location = new Point(pad, py + 20), Size = new Size(w, 8) };
            Controls.Add(progress);

            status = new StatusPanel { Location = new Point(pad, py + 38), Size = new Size(w, 34), Text = "Готов к работе" };
            Controls.Add(status);

            int ly = py + 84;
            int lh = ClientSize.Height - ly - pad;
            var logCard = new CardPanel { Location = new Point(pad, ly), Size = new Size(w, lh) };
            logCard.Controls.Add(new Label
            {
                Text = "Лог операций",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Theme.TextSecond,
                BackColor = Color.Transparent,
                Location = new Point(14, 10),
                AutoSize = true
            });
            log = new DarkLogBox { Location = new Point(8, 32), Size = new Size(w - 16, lh - 40) };
            logCard.Controls.Add(log);
            Controls.Add(logCard);
        }

        private void SetStatus(string text, bool ok)
        {
            Action a = () => { status.Text = text; status.Success = ok; };
            if (InvokeRequired) BeginInvoke(a); else a();
        }

        private void SetProgress(int v, int max)
        {
            Action a = () => { progress.Maximum = max; progress.Value = Math.Min(v, max); };
            if (InvokeRequired) BeginInvoke(a); else a();
        }

        private void SetButtons(bool on)
        {
            Action a = () =>
            {
                btnTemp.Enabled = on;
                btnDx.Enabled = on;
                btnBin.Enabled = on;
                btnOld.Enabled = on;
                btnAll.Enabled = on;
            };
            if (InvokeRequired) BeginInvoke(a); else a();
        }

        private void RunTask(Func<Task> action)
        {
            SetButtons(false);
            log.ClearLog();
            progress.Value = 0;
            status.Success = false;
            status.Text = "Выполняется...";

            Task.Run(async () =>
            {
                try
                {
                    await action();
                    SetStatus("Операция выполнена", true);
                    log.AppendLog("Готово");
                }
                catch (Exception ex)
                {
                    log.AppendLog("ОШИБКА: " + ex.Message);
                    SetStatus("Ошибка: " + ex.Message, false);
                }
                finally { SetButtons(true); }
            });
        }

        // ===== Helpers =====
        private string UserProfile { get { return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile); } }

        private long GetDirSizeSafe(string path, bool recursive, DateTime? olderThan)
        {
            if (!Directory.Exists(path)) return 0;
            long sum = 0;
            try
            {
                foreach (var f in Directory.EnumerateFiles(path, "*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        var fi = new FileInfo(f);
                        if (olderThan.HasValue && fi.LastWriteTime >= olderThan.Value) continue;
                        sum += fi.Length;
                    }
                    catch { }
                }
            }
            catch { }
            return sum;
        }

        private long DeleteDirContentsSafe(string path, bool recursive, DateTime? olderThan)
        {
            long freed = 0;
            if (!Directory.Exists(path)) return 0;
            try
            {
                foreach (var f in Directory.EnumerateFiles(path, "*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly).ToArray())
                {
                    try
                    {
                        var fi = new FileInfo(f);
                        if (olderThan.HasValue && fi.LastWriteTime >= olderThan.Value) continue;
                        long len = fi.Length;
                        fi.Attributes = FileAttributes.Normal;
                        fi.Delete();
                        freed += len;
                    }
                    catch (Exception ex) { log.AppendLog("Пропуск: " + Path.GetFileName(f) + " (" + ex.Message + ")"); }
                }
                if (recursive)
                {
                    foreach (var d in Directory.EnumerateDirectories(path, "*", SearchOption.AllDirectories).OrderByDescending(x => x.Length).ToArray())
                    {
                        try { if (!Directory.EnumerateFileSystemEntries(d).Any()) Directory.Delete(d); } catch { }
                    }
                }
            }
            catch { }
            return freed;
        }

        private string FormatMB(long bytes)
        {
            return (bytes / 1024.0 / 1024.0).ToString("0.0") + " МБ";
        }

        private bool Confirm(string title, string text)
        {
            bool ok = false;
            Action a = () => { ok = MessageBox.Show(this, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes; };
            if (InvokeRequired) Invoke(a); else a();
            return ok;
        }

        // ===== Operations =====
        private async Task CleanTemp()
        {
            await Task.Run(() =>
            {
                var dirs = new List<string>
                {
                    Path.GetTempPath(),
                    Path.Combine(UserProfile, "AppData", "Local", "Temp"),
                    @"C:\Windows\Temp"
                }.Distinct().ToList();

                long total = 0;
                foreach (var d in dirs) total += GetDirSizeSafe(d, false, null);
                if (!Confirm("Temp", "Очистить Temp?\nОсвободится примерно " + FormatMB(total)))
                {
                    log.AppendLog("Отменено");
                    return;
                }

                long freed = 0;
                int idx = 0;
                SetProgress(0, dirs.Count);
                foreach (var d in dirs)
                {
                    log.AppendLog("Чистка: " + d);
                    freed += DeleteDirContentsSafe(d, false, null);
                    idx++;
                    SetProgress(idx, dirs.Count);
                }
                log.AppendLog("Освобождено: " + FormatMB(freed));
                Native.SHChangeNotify(0x8000000, 0, IntPtr.Zero, IntPtr.Zero);
            });
        }

        private async Task CleanDxCache()
        {
            await Task.Run(() =>
            {
                string dx = Path.Combine(UserProfile, "AppData", "Local", "NVIDIA", "DXCache");
                if (!Directory.Exists(dx))
                {
                    log.AppendLog("DXCache не найден");
                    return;
                }
                long total = GetDirSizeSafe(dx, false, null);
                if (!Confirm("DXCache", "Очистить кэш NVIDIA DXCache?\nОсвободится примерно " + FormatMB(total)))
                {
                    log.AppendLog("Отменено");
                    return;
                }
                log.AppendLog("Чистка: " + dx);
                long freed = DeleteDirContentsSafe(dx, false, null);
                log.AppendLog("Освобождено: " + FormatMB(freed));
                Native.SHChangeNotify(0x8000000, 0, IntPtr.Zero, IntPtr.Zero);
            });
        }

        private async Task CleanRecycle()
        {
            await Task.Run(() =>
            {
                if (!Confirm("Корзина", "Очистить корзину?")) { log.AppendLog("Отменено"); return; }
                uint res = Native.SHEmptyRecycleBin(IntPtr.Zero, null, 0);
                if (res == 0 || res == 0x8000FFFF) log.AppendLog("Корзина очищена");
                else log.AppendLog("ОШИБКА: SHEmptyRecycleBin = 0x" + res.ToString("X"));
                Native.SHChangeNotify(0x8000000, 0, IntPtr.Zero, IntPtr.Zero);
            });
        }

        private async Task CleanOldFiles()
        {
            await Task.Run(() =>
            {
                DateTime cutoff = DateTime.Now.AddDays(-30);
                var dirs = new List<string>
                {
                    Path.Combine(UserProfile, "Downloads"),
                    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                }.Distinct().ToList();

                long total = 0;
                foreach (var d in dirs) total += GetDirSizeSafe(d, true, cutoff);

                if (!Confirm("Старые файлы", "Удалить файлы старше 30 дней в Downloads и на Рабочем столе?\nОсвободится примерно " + FormatMB(total)))
                {
                    log.AppendLog("Отменено");
                    return;
                }

                long freed = 0;
                int idx = 0;
                SetProgress(0, dirs.Count);
                foreach (var d in dirs)
                {
                    if (!Directory.Exists(d)) { idx++; SetProgress(idx, dirs.Count); continue; }
                    log.AppendLog("Поиск старых в: " + d);
                    long f = DeleteDirContentsSafe(d, true, cutoff);
                    freed += f;
                    log.AppendLog("Удалено: " + FormatMB(f));
                    idx++;
                    SetProgress(idx, dirs.Count);
                }
                log.AppendLog("Всего освобождено: " + FormatMB(freed));
                Native.SHChangeNotify(0x8000000, 0, IntPtr.Zero, IntPtr.Zero);
            });
        }

        private async Task CleanAll()
        {
            await CleanTemp();
            await CleanDxCache();
            await CleanRecycle();
            await CleanOldFiles();
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}