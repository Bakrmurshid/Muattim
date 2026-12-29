using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Web.Script.Serialization;

sealed class Preferences : IDisposable
{
#if PORTABLE
 public static readonly bool Portable=true;
#else
    public static readonly bool Portable = false;
#endif
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    readonly RegistryKey registry;
    readonly string path = Path.Combine(Application.StartupPath, "settings.json");
    readonly Timer delay = new Timer
    {
        Interval = 350
    };
    readonly Dictionary<string, int> values = new Dictionary<string, int>();
    readonly JavaScriptSerializer json = new JavaScriptSerializer();
    bool warned;
    public Preferences()
    {
        if (!Portable)
        {
            registry = Registry.CurrentUser.CreateSubKey(@"Software\Muattim");
            return;
        }

        if (File.Exists(path))
        {
            try
            {
                values = json.Deserialize<Dictionary<string, int>>(File.ReadAllText(path)) ?? values;
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot read settings.json. Using defaults.", "Muattim");
            }
        }

        delay.Tick += delegate
        {
            Flush();
        };
    }

    public int Get(string key, int fallback)
    {
        int n;
        if (Portable)
            return values.TryGetValue(key, out n) ? n : fallback;
        return Convert.ToInt32(registry.GetValue(key, fallback));
    }

    public void Set(string key, int n)
    {
        if (!Portable)
        {
            registry.SetValue(key, n);
            return;
        }

        values[key] = n;
        delay.Stop();
        delay.Start();
    }

    void Flush()
    {
        if (!delay.Enabled)
            return;
        delay.Stop();
        try
        {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temp, json.Serialize(values));
            if (File.Exists(path))
                File.Replace(temp, path, null);
            else
                File.Move(temp, path);
        }
        catch (Exception)
        {
            if (!warned)
            {
                warned = true;
                MessageBox.Show(Get("English", 1) == 1 ? "Cannot save settings. Extract the app to a writable folder." : "تعذّر حفظ الإعدادات. فك الضغط في مجلد يسمح بالكتابة.", "Muattim");
            }
        }
    }

    public bool Startup
    {
        get
        {
            if (Portable)
                return false;
            using (var r = Registry.CurrentUser.OpenSubKey(Run))
                return r != null && r.GetValue("Muattim") != null;
        }

        set
        {
            if (Portable)
                return;
            using (var r = Registry.CurrentUser.CreateSubKey(Run))
            {
                if (value)
                    r.SetValue("Muattim", "\"" + Application.ExecutablePath + "\" /login");
                else
                    r.DeleteValue("Muattim", false);
            }
        }
    }

    public void Dispose()
    {
        Flush();
        delay.Dispose();
        if (registry != null)
            registry.Dispose();
    }
}
