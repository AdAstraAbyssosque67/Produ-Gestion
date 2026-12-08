namespace Pro_Gest.Presentacion.Controles;

// Una fila de ListaResumen: título y detalle a la izquierda, valor y estado a la derecha.
internal sealed record FilaResumen(string Titulo, string Detalle, string Valor, string Estado, Color ColorEstado);

// Lista corta de filas separadas por líneas, como la de "Cuentas bancarias" del panel de referencia.
internal sealed class ListaResumen : Control
{
    private const int AltoFila = 52;

    private IReadOnlyList<FilaResumen> _filas = Array.Empty<FilaResumen>();
    private string _mensajeVacio = string.Empty;

    public ListaResumen()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    public void Establecer(IReadOnlyList<FilaResumen> filas, string mensajeVacio)
    {
        _filas = filas;
        _mensajeVacio = mensajeVacio;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);

        if (_filas.Count == 0)
        {
            TextRenderer.DrawText(g, _mensajeVacio, Font, ClientRectangle, Tema.TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        int filasQueCaben = Math.Max(1, Height / AltoFila);

        for (int i = 0; i < _filas.Count && i < filasQueCaben; i++)
        {
            var fila = _filas[i];
            int y = i * AltoFila;
            int anchoValor = 110;
            int anchoIzquierda = Math.Max(0, Width - anchoValor - 8);

            const TextFormatFlags izquierda =
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            const TextFormatFlags derecha =
                TextFormatFlags.Right | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

            TextRenderer.DrawText(g, fila.Titulo, Tema.FuenteNegrita,
                new Rectangle(0, y + 6, anchoIzquierda, 20), Tema.TextoPrincipal, izquierda);
            TextRenderer.DrawText(g, fila.Detalle, Tema.FuentePequena,
                new Rectangle(0, y + 27, anchoIzquierda, 18), Tema.TextoSecundario, izquierda);

            TextRenderer.DrawText(g, fila.Valor, Tema.FuenteNegrita,
                new Rectangle(Width - anchoValor, y + 6, anchoValor, 20), Tema.TextoPrincipal, derecha);
            TextRenderer.DrawText(g, fila.Estado, Tema.FuentePequena,
                new Rectangle(Width - anchoValor, y + 27, anchoValor, 18), fila.ColorEstado, derecha);

            using var lapiz = new Pen(Tema.Borde);
            g.DrawLine(lapiz, 0, y + AltoFila - 1, Width, y + AltoFila - 1);
        }
    }
}
