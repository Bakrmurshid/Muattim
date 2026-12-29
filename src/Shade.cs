using System;
using System.Drawing;
using System.Windows.Forms;
using System.Management;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Threading;

// A native tool window keeps the shell's application list stable across zero.
sealed class Shade : IDisposable
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr CreateWindowEx(int ex, string cls, string name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr data);
    [DllImport("user32.dll")]
    static extern bool SetLayeredWindowAttributes(IntPtr h, int key, byte alpha, int flags);
    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr h, IntPtr z, int x, int y, int w, int height, int flags);
    [DllImport("user32.dll")]
    static extern bool DestroyWindow(IntPtr h);
    IntPtr window;
    Rectangle area;
    public void Draw(int v)
    {
        if (window == IntPtr.Zero)
        {
            if (v >= 0)
                return;
            window = CreateWindowEx(0x080800A8, "STATIC", "", 0x80000004u, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        }

        SetLayeredWindowAttributes(window, 0, (byte)Math.Round(Math.Max(0, -v) * 2.55), 2);
        var bounds = SystemInformation.VirtualScreen;
        if (area != bounds)
        {
            area = bounds;
            SetWindowPos(window, new IntPtr(-1), area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2, 0x50);
        }
    }

    public void Dispose()
    {
        if (window != IntPtr.Zero)
            DestroyWindow(window);
    }
}
