using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// Cuadrado verde redondeado con las iniciales del negocio, que hace de logo.
internal sealed class LogoMarca : Control
{
    private string _texto = "GP";

    public LogoMarca()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(40, 40);
    }

    public string Texto
    {
        get => _texto;
        set { _texto = value; Invalidate(); }
    }

    // Al asignar el nombre del negocio se calculan sus iniciales (máximo dos letras).
    public string Nombre
    {
        set => Texto = Iniciales(value);
    }

    private static string Iniciales(string nombre)
    {
        var palabras = (nombre ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (palabras.Length == 0)
            return "?";

        if (palabras.Length == 1)
            return palabras[0][..Math.Min(2, palabras[0].Length)].ToUpperInvariant();

        return (palabras[0][..1] + palabras[1][..1]).ToUpperInvariant();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rectangulo = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var ruta = Redondeo.Crear(rectangulo, 8))
        using (var relleno = new SolidBrush(Tema.Acento))
            g.FillPath(relleno, ruta);

        TextRenderer.DrawText(g, _texto, Tema.FuenteMarca, rectangulo, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
