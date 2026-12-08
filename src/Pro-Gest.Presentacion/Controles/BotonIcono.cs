using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// 
// Botón plano de la barra superior: un icono (de Segoe MDL2 Assets), un texto opcional
// y una insignia con número (por ejemplo, las solicitudes pendientes en la campana).
// 
internal sealed class BotonIcono : Control
{
    private bool _pasaElMouse;
    private string _glifo = string.Empty;
    private int _insignia;

    public BotonIcono()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        BackColor = Color.White;
        Size = new Size(40, 36);
    }

    public string Glifo
    {
        get => _glifo;
        set { _glifo = value; Invalidate(); }
    }

    // Número que se muestra en un círculo rojo sobre el icono. Con 0 no se muestra.
    public int Insignia
    {
        get => _insignia;
        set { _insignia = value; Invalidate(); }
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

        if (_pasaElMouse)
        {
            using var ruta = Redondeo.Crear(new Rectangle(0, 0, Width - 1, Height - 1), 6);
            using var relleno = new SolidBrush(Color.FromArgb(238, 239, 242));
            g.FillPath(relleno, ruta);
        }

        var color = Tema.TextoSecundario;

        if (string.IsNullOrEmpty(Text))
        {
            TextRenderer.DrawText(g, _glifo, Tema.FuenteIconos, ClientRectangle, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        else
        {
            var zonaIcono = new Rectangle(8, 0, 28, Height);
            TextRenderer.DrawText(g, _glifo, Tema.FuenteIconos, zonaIcono, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            var zonaTexto = new Rectangle(38, 0, Math.Max(0, Width - 42), Height);
            TextRenderer.DrawText(g, Text, Font, zonaTexto, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        if (_insignia > 0)
        {
            var circulo = new Rectangle(Width - 20, 1, 17, 17);
            using var rojo = new SolidBrush(Color.FromArgb(214, 57, 57));
            g.FillEllipse(rojo, circulo);

            string numero = _insignia > 9 ? "9+" : _insignia.ToString();
            TextRenderer.DrawText(g, numero, Tema.FuentePequena, circulo, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
