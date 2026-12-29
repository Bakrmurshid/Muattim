using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

static class Palette
{
    public static bool Dark = true;
    public static bool Transparent = true;
    public static Color Ink { get { return Dark ? Color.White : Color.FromArgb(14, 34, 50); } }
    public static Color Paper { get { return Dark ? Color.FromArgb(17, 35, 50) : Color.FromArgb(235, 245, 251); } }
    public static Color Tile { get { return Dark ? Color.FromArgb(43, 63, 78) : Color.White; } }
    public static Color Teal { get { return Dark ? Color.FromArgb(129, 218, 255) : Color.FromArgb(0, 93, 146); } }
    public static Color Coral { get { return Dark ? Color.FromArgb(255, 205, 98) : Color.FromArgb(147, 83, 0); } }
    public static Color Muted { get { return Dark ? Color.FromArgb(211, 229, 240) : Color.FromArgb(49, 75, 92); } }
    public static GraphicsPath Box(int x, int y, int w, int h, int r)
    {
        var p = new GraphicsPath();
        int d = r * 2;
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(x + w - d, y, d, d, 270, 90);
        p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        p.AddArc(x, y + h - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void Round(Control c)
    {
        using (var p = Box(0, 0, c.Width, c.Height, 8))
            c.Region = new Region(p);
    }
}
