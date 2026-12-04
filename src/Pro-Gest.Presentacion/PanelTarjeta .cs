// PanelTarjeta.cs
using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion;

// Panel blanco con esquinas redondeadas y borde sutil. Siempre se coloca sobre Tema.Fondo.
public class PanelTarjeta : Panel
{
    private const int Radio = 10;

    public PanelTarjeta()
    {
        // Pintado propio con doble búfer: evita parpadeo al redimensionar.
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Padding = new Padding(14);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Primero el fondo de la página, para que las esquinas redondeadas no queden oscuras.
        e.Graphics.Clear(Tema.Fondo);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rectangulo = new Rectangle(0, 0, Width - 1, Height - 1);
        using var ruta = CrearRutaRedondeada(rectangulo, Radio);
        using var relleno = new SolidBrush(Tema.Tarjeta);
        using var borde = new Pen(Tema.Borde);
        e.Graphics.FillPath(relleno, ruta);
        e.Graphics.DrawPath(borde, ruta);

        base.OnPaint(e);
    }

    private static GraphicsPath CrearRutaRedondeada(Rectangle r, int radio)
    {
        int d = radio * 2;
        var ruta = new GraphicsPath();
        ruta.AddArc(r.X, r.Y, d, d, 180, 90);
        ruta.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        ruta.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        ruta.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        ruta.CloseFigure();
        return ruta;
    }
}