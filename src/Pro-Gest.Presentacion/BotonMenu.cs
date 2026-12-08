using System.ComponentModel;

namespace Pro_Gest.Presentacion;

// 
// Botón del menú lateral: texto (y, si se indica, un icono) con estados normal, hover y activo.
// La sección activa se pinta en negro, como en el menú de referencia.
// 
public class BotonMenu : Button
{
    private bool _pasaElMouse;
    private bool _activo;

    // Atributos para que el diseñador de VS no intente serializar estas propiedades.
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Glifo { get; set; } = string.Empty;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Activo
    {
        get => _activo;
        set { _activo = value; Invalidate(); }
    }

    public BotonMenu()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Tema.FuenteMenu;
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

        var colorFondo = _activo ? Tema.MenuActivo : _pasaElMouse ? Tema.MenuHover : Tema.Menu;
        using (var fondo = new SolidBrush(colorFondo))
            g.FillRectangle(fondo, ClientRectangle);

        var colorTexto = _activo ? Color.White : Tema.TextoMenu;
        int xTexto = Escalar(22);

        // El icono es opcional: sin él, el texto arranca más cerca del borde.
        if (!string.IsNullOrEmpty(Glifo))
        {
            var zonaIcono = new Rectangle(Escalar(14), 0, Escalar(36), Height);
            TextRenderer.DrawText(g, Glifo, Tema.FuenteIconos, zonaIcono, colorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            xTexto = Escalar(56);
        }

        var zonaTexto = new Rectangle(xTexto, 0, Math.Max(0, Width - xTexto), Height);
        TextRenderer.DrawText(g, Text, Font, zonaTexto, colorTexto,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }

    // Escala las medidas de pintado según el DPI de la pantalla (96 = 100 %).
    private int Escalar(int pixeles) => (int)Math.Round(pixeles * DeviceDpi / 96.0);
}
