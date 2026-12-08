using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// Botón con forma de píldora y borde blanco, para el "+ Nuevo" del menú lateral.
internal sealed class BotonPildora : Control
{
    private bool _pasaElMouse;

    public BotonPildora()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        BackColor = Tema.Menu;
        Font = Tema.FuenteNegrita;
        Size = new Size(190, 42);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _pasaElMouse = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _pasaElMouse = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var rectangulo = new Rectangle(1, 1, Width - 3, Height - 3);
        using var ruta = Redondeo.Crear(rectangulo, rectangulo.Height / 2);

        if (_pasaElMouse)
        {
            using var relleno = new SolidBrush(Color.FromArgb(60, 255, 255, 255));
            g.FillPath(relleno, ruta);
        }

        using (var borde = new Pen(Color.White, 2f))
            g.DrawPath(borde, ruta);

        TextRenderer.DrawText(g, Text, Font, rectangulo, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
