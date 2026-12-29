using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

static class Palette
{
    public static readonly Color Ink = Color.FromArgb(38, 40, 42), Paper = Color.FromArgb(244, 246, 246), Teal = Color.FromArgb(19, 125, 109), Coral = Color.FromArgb(201, 70, 62), Muted = Color.FromArgb(84, 96, 101);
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
