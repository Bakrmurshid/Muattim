using System;
using System.Drawing;
using System.Windows.Forms;
using System.Management;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Threading;

[assembly: System.Reflection.AssemblyVersion("1.2.0.0")]
class Muattim : Form
{
    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr h, int id, int mod, int key);
    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll")]
    static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll")]
    static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    [DllImport("user32.dll")]
    static extern int RegisterWindowMessage(string name);
    static int reopen = RegisterWindowMessage("Muattim.Open.16c47");
    readonly Preferences cfg = new Preferences();
    Meter meter;
    Shade shade = new Shade();
    CheckBox remember, mini, auto;
    ComboBox keys;
    int current, last = 50;
    bool ready, quit;
    ManagementEventWatcher watcher;
    ManagementObject writer;
    System.Windows.Forms.Timer settle = new System.Windows.Forms.Timer
    {
        Interval = 160
    }, retry = new System.Windows.Forms.Timer
    {
        Interval = 3000
    };

    int Read(string k, int d)
    {
        return cfg.Get(k, d);
    }

    void Save(string k, int n)
    {
        cfg.Set(k, n);
    }

    T Add<T>(T c, string s, int x, int y, int w, int h)
        where T : Control
    {
        c.Text = s;
        c.SetBounds(x, y, w, h);
        settings.Controls.Add(c);
        return c;
    }

    Label Caption(string s, int x, int y, int w, int h, float size, Color color, ContentAlignment align = ContentAlignment.MiddleCenter)
    {
        return Add(new Label { Font = new Font("Segoe UI", size, FontStyle.Bold), ForeColor = color, TextAlign = align }, s, x, y, w, h);
    }

    CheckBox Check(string s, int y, bool b)
    {
        return Add(new CheckBox { RightToLeft = RightToLeft.Yes, Checked = b, FlatStyle = FlatStyle.Flat }, s, 16, y, 260, 27);
    }

    Button ActionButton(string s, int x, int y, int width, Action a)
    {
        var b = Add(new Button { FlatStyle = FlatStyle.Flat, BackColor = Color.White, Cursor = Cursors.Hand }, s, x, y, width, 36);
        b.FlatAppearance.BorderSize = 0;
        b.Resize += delegate
        {
            Palette.Round(b);
        };
        Palette.Round(b);
        b.Click += delegate
        {
            a();
        };
        return b;
    }

    readonly Panel settings = new Panel
    {
        BackColor = Palette.Paper,
        ForeColor = Palette.Ink,
        Cursor = Cursors.Default
    };
    bool en;
    string T(string ar, string english)
    {
        return en ? english : ar;
    }

    Muattim(bool login)
    {
        Palette.Dark = Read("Dark", 1) != 0;
        Palette.Transparent = Read("Transparent", 1) != 0;
        en = Read("English", Read("First", 1)) != 0;
        Save("English", en ? 1 : 0);
        Text = "مُعتّم";
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(21, 30, 44);
        ForeColor = Color.White;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.None;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(380, 510);
        settings.Font = new Font("Segoe UI", 9);
        var title = Caption("", 0, 0, 292, 35, 10, Color.White);
        int i = 0;
        foreach (int p in new[]
        {
            -75,
            -50,
            -25,
            0,
            50
        }

        )
        {
            int v = p;
            ActionButton(v + "%", 14 + i++ * 54, 41, 48, delegate
            {
                Change(v);
            });
        }

        if (Read("First", 1) == 1 && !cfg.Startup)
            cfg.Startup = true;
        Save("First", 0);
        auto = Check("", 81, cfg.Startup);
        auto.CheckedChanged += delegate
        {
            cfg.Startup = auto.Checked;
        };
        remember = Check("تذكّر التعتيم عند بدء التشغيل", 108, Read("Remember", 1) != 0);
        mini = Check("البدء مصغّراً بجوار الساعة", 135, Read("Mini", 1) != 0);
        Label edition = null, location = null;
        if (Preferences.Portable)
        {
            auto.Visible = mini.Visible = false;
            edition = Caption("", 14, 80, 264, 27, 9, Palette.Muted);
            location = Caption("", 14, 135, 264, 27, 9, Palette.Muted);
        }

        remember.CheckedChanged += delegate
        {
            Save("Remember", remember.Checked ? 1 : 0);
            Save("Dim", remember.Checked ? Math.Min(current, 0) : 0);
        };
        mini.CheckedChanged += delegate
        {
            Save("Mini", mini.Checked ? 1 : 0);
        };
        var shortcut = Caption("رفع وخفض السطوع", 159, 169, 116, 30, 9, Palette.Muted, ContentAlignment.MiddleRight);
        keys = Add(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, "", 16, 170, 140, 30);
        keys.FlatStyle = FlatStyle.Flat;
        keys.DrawMode = DrawMode.OwnerDrawFixed;
        keys.DrawItem += delegate(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();
            TextRenderer.DrawText(e.Graphics, keys.Items[e.Index].ToString(), keys.Font, e.Bounds, e.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        };
        keys.Items.AddRange(new object[] { "Ctrl + Alt + ↑ / ↓", "Alt + Shift + ↑ / ↓", "Ctrl + Shift + ↑ / ↓", "بدون اختصار" });
        keys.SelectedIndex = Math.Min(3, Math.Max(0, Read("Keys", 0)));
        keys.SelectedIndexChanged += delegate
        {
            Bind();
        };
        var hint = Caption("Ctrl + Alt + End   ·   إلغاء التعتيم", 5, 235, 282, 30, 9, Palette.Muted);
        var hide = ActionButton("إخفاء", 16, 270, 102, delegate
        {
            meter.Back();
        });
        var reset = ActionButton("إلغاء التعتيم", 126, 270, 150, ResetDim);
        var menu = new ContextMenuStrip
        {
            RightToLeft = RightToLeft.Yes
        };
        menu.Items.Add("فتح مُعتّم", null, delegate
        {
            Open();
        });
        menu.Items.Add("إلغاء التعتيم", null, delegate
        {
            ResetDim();
        });
        menu.Items.Add("خروج", null, delegate
        {
            quit = true;
            Close();
            Application.ExitThread();
        });
        meter = new Meter(Math.Max(0, Math.Min(10000, Read("Position", 7770))), Read("Locked", 0) != 0, Save, Change, Open, ResetDim, menu);
        var lang = ActionButton("English", 16, 201, 140, delegate
        {
        });
        var language = Caption("اللغة", 159, 201, 116, 34, 9, Palette.Muted, ContentAlignment.MiddleRight);
        var dark = Check("", 239, Palette.Dark);
        var glass = Check("", 239, Palette.Transparent);
        dark.Width = glass.Width = 127;
        hint.Top = 270;
        hide.Top = reset.Top = 311;
        Action applyTheme = delegate
        {
            settings.BackColor = Palette.Paper;
            settings.ForeColor = Palette.Ink;
            foreach (Control c in settings.Controls)
            {
                c.BackColor = c is Button || c is ComboBox ? Palette.Tile : Palette.Paper;
                c.ForeColor = c is Label ? Palette.Muted : Palette.Ink;
                if (c is Button && c.Text.EndsWith("%"))
                    c.ForeColor = c.Text.StartsWith("-") ? Palette.Teal : Palette.Coral;
            }
            title.ForeColor = Palette.Ink;
            reset.BackColor = Palette.Teal;
            reset.ForeColor = Palette.Paper;
            meter.RefreshTheme();
        };
        dark.CheckedChanged += delegate
        {
            Palette.Dark = dark.Checked;
            Save("Dark", Palette.Dark ? 1 : 0);
            applyTheme();
        };
        glass.CheckedChanged += delegate
        {
            Palette.Transparent = glass.Checked;
            Save("Transparent", Palette.Transparent ? 1 : 0);
            applyTheme();
        };
        Action localize = delegate
        {
            Text = T("مُعتّم", "Muattim");
            if (Preferences.Portable)
            {
                edition.Text = T("النسخة المحمولة", "Portable edition");
                location.Text = T("تُحفظ الإعدادات بجوار التطبيق", "Settings are saved next to the app");
            }
            lang.Text = T("English", "العربية");
            language.Text = T("اللغة", "Language");
            auto.Text = T("تشغيل مُعتّم عند تسجيل الدخول", "Start Muattim when I sign in");
            remember.Text = T("استعادة آخر مستوى للتعتيم", "Remember dimming level");
            mini.Text = T("إخفاء الإعدادات عند تسجيل الدخول", "Hide settings at sign-in");
            title.Text = T("الإعدادات", "Settings");
            shortcut.Text = T("اختصار السطوع", "Brightness keys");
            hint.Text = T("إلغاء التعتيم   ·   Ctrl + Alt + End", "Restore brightness   ·   Ctrl + Alt + End");
            keys.Items[3] = T("بلا اختصار", "None");
            hide.Text = T("رجوع", "Back");
            reset.Text = T("إلغاء التعتيم", "Restore brightness");
            menu.RightToLeft = auto.RightToLeft = remember.RightToLeft = mini.RightToLeft = en ? RightToLeft.No : RightToLeft.Yes;
            menu.Items[0].Text = T("الإعدادات", "Settings");
            menu.Items[1].Text = T("تثبيت موضع المؤشر", "Lock position");
            menu.Items[2].Text = T("استعادة الموضع الافتراضي", "Reset position");
            menu.Items[3].Text = reset.Text;
            menu.Items[4].Text = T("خروج", "Exit");
            shortcut.TextAlign = language.TextAlign = en ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight;
            language.Left = shortcut.Left = en ? auto.Left : auto.Right - language.Width;
            hide.Left = en ? auto.Right - hide.Width : auto.Left;
            reset.Left = en ? auto.Left : auto.Right - reset.Width;
            keys.Left = lang.Left = en ? auto.Right - keys.Width : auto.Left;
            dark.Text = T("الوضع الداكن", "Dark mode");
            glass.Text = T("الشفافية", "Transparency");
            glass.RightToLeft = dark.RightToLeft = auto.RightToLeft;
            dark.Left = en ? auto.Left : auto.Right - dark.Width;
            glass.Left = en ? auto.Right - glass.Width : auto.Left;
            meter.Language(en);
            if (ready)
                Render(current);
        };
        lang.Click += delegate
        {
            en = !en;
            Save("English", en ? 1 : 0);
            localize();
        };
        localize();
        meter.Attach(settings, keys);
        applyTheme();
        var handle = Handle;
        Bind();
        if (!RegisterHotKey(handle, 3, 3, 35))
            Warn(T("الاختصار مستخدم. انقر مرتين على مؤشر السطوع.", "Shortcut in use. Double-click the brightness indicator."));
        settle.Tick += delegate
        {
            settle.Stop();
            Sync();
        };
        retry.Tick += delegate
        {
            Connect();
        };
        SystemEvents.PowerModeChanged += Power;
        SystemEvents.SessionSwitch += Session;
        SystemEvents.DisplaySettingsChanged += Display;
        current = remember.Checked ? Math.Max(-95, Math.Min(0, Read("Dim", 0))) : 0;
        Connect();
        if (!login || !mini.Checked)
            Open();
    }

    void Warn(string s)
    {
        meter.Warn(s);
    }

    void Open()
    {
        meter.Settings();
        Sync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!quit && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        SystemEvents.PowerModeChanged -= Power;
        SystemEvents.SessionSwitch -= Session;
        SystemEvents.DisplaySettingsChanged -= Display;
        meter.Dispose();
        Disconnect();
        shade.Dispose();
        cfg.Dispose();
        base.OnFormClosing(e);
    }

    void Bind()
    {
        UnregisterHotKey(Handle, 1);
        UnregisterHotKey(Handle, 2);
        int i = keys.SelectedIndex;
        if (i < 3)
        {
            int m = new[]
            {
                3,
                5,
                6
            }[i];
            if (!RegisterHotKey(Handle, 1, m, 38) || !RegisterHotKey(Handle, 2, m, 40))
            {
                keys.SelectedIndex = 3;
                Warn(T("الاختصار مستخدم. اختر اختصارًا آخر.", "Shortcut in use. Choose another."));
                return;
            }
        }

        Save("Keys", i);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == reopen && meter != null)
            Open();
        if (m.Msg == 786)
        {
            int id = m.WParam.ToInt32();
            if (id == 3)
                ResetDim();
            else
                Change(current + (id == 1 ? 5 : -5));
        }

        base.WndProc(ref m);
    }

    void Later(Action a)
    {
        if (IsHandleCreated && !IsDisposed)
            try
            {
                BeginInvoke(a);
            }
            catch (InvalidOperationException)
            {
            }
    }

    void Power(object s, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume)
            Later(Connect);
    }

    void Session(object s, SessionSwitchEventArgs e)
    {
        if (e.Reason == SessionSwitchReason.SessionUnlock)
            Later(Connect);
    }

    void Display(object s, EventArgs e)
    {
        Later(Connect);
    }

    void Disconnect()
    {
        if (watcher != null)
        {
            try
            {
                watcher.Dispose();
            }
            catch (ManagementException)
            {
            }

            watcher = null;
        }

        if (writer != null)
        {
            writer.Dispose();
            writer = null;
        }
    }

    void Connect()
    {
        if (writing)
        {
            retry.Start();
            return;
        }

        revision++;
        retry.Stop();
        Disconnect();
        ready = false;
        try
        {
            using (var q = new ManagementObjectSearcher(@"root\wmi", "SELECT * FROM WmiMonitorBrightnessMethods WHERE Active=TRUE"))
            using (var results = q.Get())
            {
                foreach (ManagementObject o in results)
                {
                    writer = o;
                    break;
                }
            }

            if (writer == null)
                throw new InvalidOperationException();
            watcher = new ManagementEventWatcher(@"root\wmi", "SELECT * FROM WmiMonitorBrightnessEvent");
            watcher.EventArrived += delegate
            {
                Later(delegate
                {
                    if (!settle.Enabled && !writing && !pending)
                        Sync();
                });
            };
            watcher.Start();
            ready = true;
            Sync();
        }
        catch (Exception)
        {
            Offline();
        }
    }

    void Offline()
    {
        meter.UpdateValue(current, false);
        ready = false;
        retry.Start();
    }

    int Hardware()
    {
        using (var q = new ManagementObjectSearcher(@"root\wmi", "SELECT CurrentBrightness FROM WmiMonitorBrightness WHERE Active=TRUE"))
        using (var list = q.Get())
            foreach (ManagementObject o in list)
                using (o)
                    return Convert.ToInt32(o["CurrentBrightness"]);
        throw new InvalidOperationException();
    }

    public static int Resolve(int value, int hardware)
    {
        return hardware > 0 ? hardware : Math.Min(0, value);
    }

    void Sync()
    {
        if (!ready || writing || pending)
            return;
        if (reading)
        {
            settle.Stop();
            settle.Start();
            return;
        }

        reading = true;
        int version = revision;
        ThreadPool.QueueUserWorkItem(delegate
        {
            int actual = -1;
            try
            {
                actual = Hardware();
            }
            catch (Exception)
            {
            }

            Later(delegate
            {
                reading = false;
                if (version != revision || !ready)
                    return;
                if (actual < 0)
                    Offline();
                else
                    Render(Resolve(current, actual));
            });
        });
    }

    void Render(int v)
    {
        current = v;
        if (v > 0)
            last = v;
        shade.Draw(v);
        meter.UpdateValue(v, true);
        int dim = remember.Checked ? Math.Min(0, v) : 0;
        if (Read("Dim", 0) != dim)
            Save("Dim", dim);
    }

    bool writing, pending, reading;
    int revision;
    void Flush()
    {
        if (writing || !pending || !ready)
            return;
        pending = false;
        writing = true;
        int target = Math.Max(current, 0);
        var device = writer;
        ThreadPool.QueueUserWorkItem(delegate
        {
            bool ok = false;
            try
            {
                ok = Convert.ToUInt32(device.InvokeMethod("WmiSetBrightness", new object[] { (uint)0, (byte)target })) == 0;
            }
            catch (Exception)
            {
            }

            Later(delegate
            {
                writing = false;
                if (!ok && !pending)
                    Warn(T("تعذّر تغيير السطوع. حاول مجددًا.", "Could not change brightness. Try again."));
                if (pending)
                    Flush();
                else
                {
                    settle.Stop();
                    settle.Start();
                }
            });
        });
    }

    void Change(int v)
    {
        v = Math.Min(100, Math.Max(-95, v));
        if (!ready)
            Connect();
        if (!ready)
        {
            return;
        }

        revision++;
        if (Math.Max(0, current) != Math.Max(0, v))
            pending = true;
        Render(v);
        Flush();
        settle.Stop();
        settle.Start();
    }

    void ResetDim()
    {
        if (current >= 0)
            return;
        if (ready)
            Change(last);
        else
            Render(0);
    }

    [STAThread]
    static void Main(string[] args)
    {
        bool fresh;
        using (var mutex = new Mutex(true, "Local\\Muattim.16c47", out fresh))
        {
            if (!fresh)
            {
                PostMessage(new IntPtr(65535), reopen, IntPtr.Zero, IntPtr.Zero);
                return;
            }

            SetProcessDpiAwarenessContext(new IntPtr(-4));
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var app = new Muattim(Array.IndexOf(args, "/login") >= 0))
                Application.Run();
        }
    }
}
