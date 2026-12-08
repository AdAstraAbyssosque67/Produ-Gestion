namespace Pro_Gest.Presentacion.Controles;

// Pestañas de texto con una línea verde bajo la activa, como "Resumen del negocio" en el panel.
internal sealed class BarraPestanas : Control
{
    private const int RellenoHorizontal = 18;

    private readonly List<string> _titulos = new();
    private int _indice;

    public BarraPestanas()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        BackColor = Tema.Fondo;
        Height = 44;
    }

    public event EventHandler? IndiceCambiado;

    public int Indice
    {
        get => _indice;
        set
        {
            if (value == _indice)
                return;

            _indice = value;
            Invalidate();
            IndiceCambiado?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Agregar(string titulo)
    {
        _titulos.Add(titulo);
        Invalidate();
    }

    // Zona que ocupa cada pestaña: el ancho de su texto más un relleno a cada lado.
    private List<Rectangle> CalcularZonas()
    {
        var zonas = new List<Rectangle>();
        int x = 0;

        foreach (var titulo in _titulos)
        {
            int ancho = TextRenderer.MeasureText(titulo, Tema.FuenteTarjetaTitulo).Width + (RellenoHorizontal * 2);
            zonas.Add(new Rectangle(x, 0, ancho, Height));
            x += ancho;
        }

        return zonas;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        var zonas = CalcularZonas();

        for (int i = 0; i < zonas.Count; i++)
        {
            if (zonas[i].Contains(e.Location))
            {
                Indice = i;
                break;
            }
        }

        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);

        using (var lapiz = new Pen(Tema.Borde))
            g.DrawLine(lapiz, 0, Height - 1, Width, Height - 1);

        var zonas = CalcularZonas();

        for (int i = 0; i < zonas.Count; i++)
        {
            bool activa = i == _indice;

            TextRenderer.DrawText(g, _titulos[i], Tema.FuenteTarjetaTitulo, zonas[i],
                activa ? Tema.TextoPrincipal : Tema.TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            if (activa)
            {
                using var verde = new SolidBrush(Tema.Acento);
                g.FillRectangle(verde, zonas[i].X, Height - 3, zonas[i].Width, 3);
            }
        }
    }
}
