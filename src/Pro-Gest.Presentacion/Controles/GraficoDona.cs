using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// 
// Gráfico de dona con su leyenda a la derecha (valor y nombre de cada parte).
// Se dibuja con GDI+: no depende de ninguna librería.
// 
internal sealed class GraficoDona : Control
{
    private static readonly Color[] Paleta =
    {
        Tema.Turquesa,
        Color.FromArgb(0, 168, 176),
        Tema.TurquesaOscuro,
        Color.FromArgb(0, 94, 104),
        Tema.VerdeClaro,
        Tema.Naranja
    };

    private IReadOnlyList<(string Etiqueta, string Valor, decimal Peso)> _datos =
        Array.Empty<(string Etiqueta, string Valor, decimal Peso)>();

    private string _mensajeVacio = string.Empty;

    public GraficoDona()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    // Peso es lo que decide el tamaño de cada parte; Valor es el texto que se muestra en la leyenda.
    public void Mostrar(IReadOnlyList<(string Etiqueta, string Valor, decimal Peso)> datos, string? mensajeVacio)
    {
        _datos = datos;
        _mensajeVacio = mensajeVacio ?? string.Empty;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        decimal total = _datos.Sum(d => d.Peso);

        if (_datos.Count == 0 || total <= 0)
        {
            TextRenderer.DrawText(g, _mensajeVacio, Font, ClientRectangle, Tema.TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        // ----- La dona -----
        int lado = Math.Max(60, Math.Min(Height - 8, (int)(Width * 0.46)));
        int grosor = Math.Max(12, lado / 4);
        var arco = new Rectangle(4 + (grosor / 2), ((Height - lado) / 2) + (grosor / 2), lado - grosor, lado - grosor);

        float inicio = -90f;
        for (int i = 0; i < _datos.Count; i++)
        {
            float barrido = (float)(360.0 * (double)(_datos[i].Peso / total));
            using var lapiz = new Pen(Paleta[i % Paleta.Length], grosor);
            g.DrawArc(lapiz, arco, inicio, barrido);
            inicio += barrido;
        }

        // ----- La leyenda: valor en negrita y, debajo, el nombre -----
        int x = lado + 22;
        int altoFila = 38;
        int filasQueCaben = Math.Max(1, Height / altoFila);
        int ancho = Math.Max(0, Width - x - 6);

        for (int i = 0; i < _datos.Count && i < filasQueCaben; i++)
        {
            int y = (Height - (Math.Min(_datos.Count, filasQueCaben) * altoFila)) / 2 + (i * altoFila);

            using (var punto = new SolidBrush(Paleta[i % Paleta.Length]))
                g.FillEllipse(punto, x, y + 6, 9, 9);

            const TextFormatFlags formato =
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

            TextRenderer.DrawText(g, _datos[i].Valor, Tema.FuenteNegrita,
                new Rectangle(x + 16, y, ancho, 18), Tema.TextoPrincipal, formato);
            TextRenderer.DrawText(g, _datos[i].Etiqueta, Tema.FuentePequena,
                new Rectangle(x + 16, y + 17, ancho, 16), Tema.TextoSecundario, formato);
        }
    }
}
