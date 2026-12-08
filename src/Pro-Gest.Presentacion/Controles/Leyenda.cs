namespace Pro_Gest.Presentacion.Controles;

// Leyenda horizontal de un gráfico: un cuadrito de color y un texto por cada serie, centrada.
internal sealed class Leyenda : Control
{
    private (string Texto, Color Color)[] _items = Array.Empty<(string Texto, Color Color)>();

    public Leyenda()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Height = 24;
    }

    public void Establecer(params (string Texto, Color Color)[] items)
    {
        _items = items;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);

        const int cuadro = 9;
        const int separacion = 18;

        // Primero se mide todo para poder centrarlo.
        int anchoTotal = 0;
        foreach (var item in _items)
            anchoTotal += cuadro + 6 + TextRenderer.MeasureText(item.Texto, Tema.FuentePequena).Width + separacion;
        anchoTotal -= separacion;

        int x = Math.Max(0, (Width - anchoTotal) / 2);

        foreach (var item in _items)
        {
            using (var pincel = new SolidBrush(item.Color))
                g.FillRectangle(pincel, x, (Height - cuadro) / 2, cuadro, cuadro);

            x += cuadro + 6;
            int anchoTexto = TextRenderer.MeasureText(item.Texto, Tema.FuentePequena).Width;

            TextRenderer.DrawText(g, item.Texto, Tema.FuentePequena,
                new Rectangle(x, 0, anchoTexto + 2, Height), Tema.TextoSecundario,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            x += anchoTexto + separacion;
        }
    }
}
