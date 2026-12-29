using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

class FloatPanel : Form
{
    public FloatPanel()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Palette.Paper;
        ForeColor = Palette.Ink;
    }

    protected override bool ShowWithoutActivation
    {
        get
        {
            return true;
        }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x08000080;
            return p;
        }
    }
}

class Meter : FloatPanel
{
    bool en, light;
    string T(string ar, string english)
    {
        return en ? english : ar;
    }

    public void Language(bool english)
    {
        en = english;
        card.Padding = en ? new Padding(S(46), 0, 0, 0) : new Padding(0, 0, S(46), 0);
        Text = T("مُعتّم", "Muattim");
        card.Text = T("السطوع", "Brightness");
        card.Invalidate();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000;
            return p;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Blend
    {
        public byte op, flags, alpha, format;
    }

    [DllImport("user32.dll")]
    static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr dc, ref Point dest, ref Size size, IntPtr src, ref Point origin, int key, ref Blend blend, int flags);
    [DllImport("gdi32.dll")]
    static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")]
    static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")]
    static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")]
    static extern bool DeleteDC(IntPtr dc);
    void DrawMeter()
    {
        if (!Visible || Width <= 0 || Height <= 0)
            return;
        using (var bmp = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
        {
            using (var g = Graphics.FromImage(bmp))
            {
                // Alpha 1 keeps the gaps clickable without a visible background.
                g.Clear(Color.FromArgb(1, 0, 0, 0));
                g.ScaleTransform(scale, scale);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                float mid = Height / scale / 2;
                Symbol(g, 14, mid);
                LabelAt(g, Percent, 15, light ? Color.Black : Color.White, 24, mid - 14, 52, 28, true);
            }

            var dc = CreateCompatibleDC(IntPtr.Zero);
            var bitmap = bmp.GetHbitmap(Color.FromArgb(0));
            var old = SelectObject(dc, bitmap);
            try
            {
                Point pos = Location, zero = Point.Empty;
                Size size = Size;
                Blend mix = new Blend
                {
                    alpha = 255,
                    format = 1
                };
                UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref size, dc, ref zero, 0, ref mix, 2);
            }
            finally
            {
                SelectObject(dc, old);
                DeleteObject(bitmap);
                DeleteDC(dc);
            }
        }
    }

    void Raise()
    {
        if (!Visible)
            return;
        SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 19);
        if (card.Visible)
            SetWindowPos(card.Handle, new IntPtr(-1), 0, 0, 0, 0, 19);
    }

    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr w, out Rectangle edges);
    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    static extern uint GetDpiForWindow(IntPtr w);
    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int height, int flags);
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int v, int len);
    readonly FloatPanel card = new FloatPanel();
    readonly Timer tick = new Timer
    {
        Interval = 1100
    }, hover = new Timer
    {
        Interval = 260
    }, leave = new Timer
    {
        Interval = 250
    };
    readonly Action<int> change;
    readonly Action<string, int> save;
    Rectangle bar;
    float scale = 1;
    int offset, grab, value;
    bool dragging, locked, valid;
    Point origin;
    Color blue = Color.FromArgb(95, 209, 255), gold = Color.FromArgb(255, 180, 91);
    Color Accent
    {
        get
        {
            return value < 0 ? blue : gold;
        }
    }

    string Percent
    {
        get
        {
            return valid ? value + "%" : "—";
        }
    }

    int S(int n)
    {
        return (int)Math.Round(n * scale);
    }

    public Meter(int pos, bool pin, Action<string, int> store, Action<int> set, Action open, Action reset, ContextMenuStrip menu)
    {
        offset = pos;
        locked = pin;
        change = set;
        save = store;
        Text = "مُعتّم • المؤشر";
        card.Text = "مُعتّم • السطوع";
        light = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "SystemUsesLightTheme", 0)) == 1;
        Cursor = Cursors.Hand;
        card.Cursor = Cursors.Hand;
        var item = new ToolStripMenuItem("قفل مكان المؤشر")
        {
            Checked = locked,
            CheckOnClick = true
        };
        item.CheckedChanged += delegate
        {
            locked = item.Checked;
            save("Locked", locked ? 1 : 0);
        };
        menu.Items.Insert(1, item);
        menu.Items.Insert(2, new ToolStripMenuItem("إعادة المؤشر لمكانه الافتراضي", null, delegate
        {
            offset = 7770;
            save("Position", offset);
            LayoutBar();
        }));
        ContextMenuStrip = menu;
        menu.Opening += delegate
        {
            Dismiss();
        };
        MouseEnter += delegate
        {
            hover.Start();
            Invalidate();
        };
        MouseLeave += delegate
        {
            hover.Stop();
            Invalidate();
        };
        hover.Tick += delegate
        {
            hover.Stop();
            if (!editing && Bounds.Contains(Cursor.Position) && !Capture && !menu.Visible)
                Popup();
        };
        leave.Tick += delegate
        {
            if (card.Capture || editing && choices.DroppedDown)
                return;
            if (Rectangle.Union(card.Bounds, Bounds).Contains(Cursor.Position))
            {
                outside = 0;
                return;
            }

            if (!editing || ++outside >= 18 || MouseButtons != MouseButtons.None)
                Dismiss();
        };
        MouseDown += delegate (object s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            Dismiss();
            origin = Cursor.Position;
            grab = e.X;
            Capture = true;
        };
        MouseMove += delegate (object s, MouseEventArgs e)
        {
            if (locked || !Capture || e.Button != MouseButtons.Left)
                return;
            if (!dragging && Math.Abs(Cursor.Position.X - origin.X) < S(4))
                return;
            dragging = true;
            int span = Math.Max(1, bar.Width - Width);
            Left = Math.Max(bar.Left, Math.Min(bar.Left + span, Cursor.Position.X - grab));
            offset = (int)Math.Round((Left - bar.Left) * 10000.0 / span);
        };
        MouseUp += delegate (object s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            Capture = false;
            if (dragging)
            {
                dragging = false;
                save("Position", offset);
            }
            else
                Popup();
        };
        MouseDoubleClick += delegate (object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                reset();
        };
        MouseWheel += ScrollLevel;
        card.MouseWheel += ScrollLevel;
        card.Paint += PaintCard;
        card.MouseDown += delegate (object s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            if (en ? e.X < S(46) : e.X >= S(292))
            {
                if (e.Y < S(60)) Back();
                else if (e.Y < S(112)) open();
                return;
            }
            if (editing) return;
            if (e.Y >= S(173))
            {
                open();
            }
            else if (e.Y >= S(91) && e.Y < S(154))
            {
                sliding = true;
                SetLevel(e.X - (en ? S(46) : 0));
            }
            else if (e.Y < S(40) && (en ? e.X > S(290) : e.X < S(48)))
                Dismiss();
        };
        card.MouseMove += delegate (object s, MouseEventArgs e)
        {
            if (sliding && e.Button == MouseButtons.Left)
                SetLevel(e.X - (en ? S(46) : 0));
        };
        card.MouseUp += delegate
        {
            sliding = false;
        };
        tick.Tick += delegate
        {
            LayoutBar();
        };
        LayoutBar();
        tick.Start();
    }

    readonly ToolTip warning = new ToolTip
    {
        ShowAlways = true
    };
    public void Warn(string message)
    {
        if (Visible)
            warning.Show(message, this, 0, -S(50), 4000);
    }

    bool sliding;
    void SetLevel(int x)
    {
        change((int)Math.Round((x - S(22)) * 195.0 / S(248)) - 95);
    }

    void ScrollLevel(object sender, MouseEventArgs e)
    {
        if (!editing)
            change(value + Math.Sign(e.Delta) * 5);
    }

    public void UpdateValue(int n, bool ok)
    {
        value = n;
        valid = ok;
        AccessibleName = Text + " " + Percent;
        DrawMeter();
        card.Invalidate();
        if (n < 0)
            Raise();
    }

    Panel settings;
    ComboBox choices;
    bool editing;
    int outside;
    public void Attach(Panel panel, ComboBox combo)
    {
        settings = panel;
        choices = combo;
        settings.Visible = false;
        settings.Scale(new SizeF(scale, scale));
        settings.Dock = DockStyle.Fill;
        card.Controls.Add(settings);
    }

    public void Settings()
    {
        editing = true;
        outside = 0;
        sliding = false;
        hover.Stop();
        Popup();
        settings.Show();
        card.Invalidate();
    }

    public void Back()
    {
        editing = false;
        settings.Hide();
        Popup();
        card.Invalidate();
    }

    void Dismiss()
    {
        hover.Stop();
        leave.Stop();
        card.Hide();
        editing = false;
        if (settings != null)
            settings.Hide();
    }

    void Popup()
    {
        if (!Visible)
            return;
        card.Bounds = new Rectangle(Math.Max(bar.Left, Math.Min(bar.Right - S(338), Left + Width / 2 - S(169))), bar.Top - S(editing ? 328 : 229), S(338), S(editing ? 321 : 222));
        int round = 2;
        DwmSetWindowAttribute(card.Handle, 33, ref round, 4);
        card.Show();
        card.BringToFront();
        leave.Start();
    }

    static Rectangle Rect(IntPtr h)
    {
        Rectangle r;
        if (!GetWindowRect(h, out r))
            return Rectangle.Empty;
        return Rectangle.FromLTRB(r.X, r.Y, r.Width, r.Height);
    }

    void LayoutBar()
    {
        if (dragging)
            return;
        var h = FindWindow("Shell_TrayWnd", null);
        var r = Rect(h);
        var screen = Screen.FromHandle(h).Bounds;
        var foreground = GetForegroundWindow();
        var f = Rect(foreground);
        if (h == IntPtr.Zero || r.Width < r.Height || r.Top >= screen.Bottom - 3 || (foreground != h && f.Contains(screen) && foreground != FindWindow("Progman", null) && foreground != FindWindow("WorkerW", null)))
        {
            if (Visible)
            {
                Dismiss();
                Hide();
            }

            return;
        }

        bar = r;
        scale = Math.Max(1f, GetDpiForWindow(h) / 96f);
        int w = S(76), height = Math.Min(S(40), bar.Height);
        var target = new Rectangle(bar.Left + (int)Math.Round((bar.Width - w) * offset / 10000.0), bar.Top + (bar.Height - height) / 2, w, height);
        bool redraw = !Visible || Bounds != target;
        if (Bounds != target)
        {
            Dismiss();
            Bounds = target;
        }

        if (!Visible)
            Show();
        if (redraw)
            DrawMeter();
        if (!card.Visible && ContextMenuStrip != null && !ContextMenuStrip.Visible)
            SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 19);
    }

    void LabelAt(Graphics g, string t, float size, Color c, float x, float y, float w, float height, bool bold)
    {
        using (var font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel))
        using (var brush = new SolidBrush(c))
        using (var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        }

        )
            g.DrawString(t, font, brush, new RectangleF(x, y, w, height), format);
    }

    void Symbol(Graphics g, float x, float y)
    {
        using (var p = new Pen(x == 32 ? (value < 0 ? Palette.Teal : Palette.Coral) : Accent, 1.6f))
        {
            g.DrawEllipse(p, x - 4, y - 4, 8, 8);
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4;
                float dx = (float)Math.Cos(a), dy = (float)Math.Sin(a);
                g.DrawLine(p, x + 6 * dx, y + 6 * dy, x + 9 * dx, y + 9 * dy);
            }
        }
    }

    void PaintCard(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(scale, scale);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Palette.Ink);
        int rail = en ? 0 : 292;
        using (var path = Palette.Box(rail + 6, editing ? 62 : 14, 34, 34, 9))
        using (var brush = new SolidBrush(Palette.Teal))
            g.FillPath(brush, path);
        LabelAt(g, "☀", 21, Color.White, rail, 12, 46, 36, false);
        LabelAt(g, "⚙", 21, Color.White, rail, 60, 46, 36, false);
        if (editing) return;
        if (en) g.TranslateTransform(46, 0);
        Color grey = Palette.Muted;
        g.FillRectangle(Brushes.White, 0, 0, 292, 222);
        using (var dark = new SolidBrush(Palette.Ink))
            g.FillRectangle(dark, 0, 0, 292, 40);
        using (var paper = new SolidBrush(Palette.Paper))
            g.FillRectangle(paper, 0, 163, 292, 59);
        using (var path = Palette.Box(14, 173, 264, 37, 10))
        using (var fill = new SolidBrush(Palette.Teal))
            g.FillPath(fill, path);
        LabelAt(g, "×", 21, Color.White, en ? 248 : 8, 4, 36, 36, false);
        LabelAt(g, Text, 16, Color.White, en ? 17 : 165, 5, 110, 36, true);
        Symbol(g, 32, 74);
        LabelAt(g, Percent, 29, Palette.Ink, 46, 51, 94, 45, true);
        LabelAt(g, !valid ? T("غير متاح", "Unavailable") : value < 0 ? T("تعتيم إضافي", "Extra dimming") : T("سطوع ويندوز", "Windows brightness"), 14, value < 0 ? Palette.Teal : Palette.Coral, 137, 52, 149, 44, false);
        float x = 22 + 248 * (value + 95) / 195f;
        using (var p = new Pen(Color.FromArgb(223, 229, 228), 5))
        {
            p.StartCap = p.EndCap = LineCap.Round;
            g.DrawLine(p, 22, 114, 270, 114);
            p.Color = value < 0 ? Palette.Teal : Palette.Coral;
            g.DrawLine(p, 22, 114, x, 114);
        }

        using (var b = new SolidBrush(value < 0 ? Palette.Teal : Palette.Coral))
            g.FillEllipse(b, x - 8, 106, 16, 16);
        LabelAt(g, "-95%", 13, grey, 6, 127, 52, 24, false);
        LabelAt(g, "0%", 13, grey, 115, 127, 56, 24, false);
        LabelAt(g, "100%", 13, grey, 233, 127, 54, 24, false);
        LabelAt(g, T("الإعدادات", "Settings"), 15, Color.White, 0, 173, 292, 37, true);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            warning.Dispose();
            tick.Dispose();
            leave.Dispose();
            hover.Dispose();
            card.Dispose();
        }

        base.Dispose(disposing);
    }
}

