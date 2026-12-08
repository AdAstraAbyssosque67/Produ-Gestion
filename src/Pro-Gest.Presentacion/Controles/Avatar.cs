using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// Círculo azul con la inicial del usuario, en la barra superior. Al pulsarlo se abre el menú de la cuenta.
internal sealed class Avatar : Control
{
    private bool _pasaElMouse;
    private string _letra = "?";

    public Avatar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        BackColor = Color.White;
        Size = new Size(38, 38);
    }

    public string Letra
    {
        get => _letra;
        set { _letra = string.IsNullOrWhiteSpace(value) ? "?" : value.Trim().ToUpperInvariant(); Invalidate(); }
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

        var circulo = new Rectangle(3, 3, Width - 7, Height - 7);
        using (var relleno = new SolidBrush(Tema.Azul))
            g.FillEllipse(relleno, circulo);

        if (_pasaElMouse)
        {
            using var anillo = new Pen(Color.FromArgb(120, Tema.Azul), 2f);
            g.DrawEllipse(anillo, 1, 1, Width - 3, Height - 3);
        }

        TextRenderer.DrawText(g, _letra, Tema.FuenteNegrita, circulo, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
