using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// 
// Barra horizontal sobre una pista gris. Cada segmento tiene un peso y un color,
// y ocupa su parte proporcional del total (por ejemplo: 3 órdenes completadas de 4).
// 
internal sealed class BarraProgreso : Control
{
    private double _total;
    private (double Peso, Color Color)[] _segmentos = Array.Empty<(double Peso, Color Color)>();

    public BarraProgreso()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Height = 12;
    }

    public void Establecer(double total, params (double Peso, Color Color)[] segmentos)
    {
        _total = total;
        _segmentos = segmentos;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var pista = new Rectangle(0, 0, Width - 1, Height - 1);
        using var ruta = Redondeo.Crear(pista, pista.Height / 2);

        using (var gris = new SolidBrush(Tema.GrisBarra))
            g.FillPath(gris, ruta);

        if (_total <= 0)
            return;

        // Los segmentos se recortan a la forma redondeada de la pista.
        g.SetClip(ruta);

        float x = 0;
        foreach (var segmento in _segmentos)
        {
            float ancho = (float)(Width * Math.Min(1.0, segmento.Peso / _total));
            if (ancho <= 0)
                continue;

            using var pincel = new SolidBrush(segmento.Color);
            g.FillRectangle(pincel, x, 0, ancho, Height);
            x += ancho;
        }

        g.ResetClip();
    }
}
