// BotonMenu.cs
using System.ComponentModel;

namespace Pro_Gest.Presentacion;

// Botón del menú lateral: icono + texto, con estados normal, hover y activo.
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

        // Barra de acento a la izquierda en la sección activa.
        if (_activo)
        {
            using var barra = new SolidBrush(Tema.Acento);
            g.FillRectangle(barra, 0, 0, Escalar(4), Height);
        }

        var zonaIcono = new Rectangle(Escalar(14), 0, Escalar(36), Height);
        var zonaTexto = new Rectangle(Escalar(56), 0, Width - Escalar(56), Height);

        TextRenderer.DrawText(g, Glifo, Tema.FuenteIconos, zonaIcono,
            _activo ? Tema.Acento : Tema.TextoMenu,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        TextRenderer.DrawText(g, Text, Font, zonaTexto, Tema.TextoMenu,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }

    // Escala las medidas de pintado según el DPI de la pantalla (96 = 100 %).
    private int Escalar(int pixeles) => (int)Math.Round(pixeles * DeviceDpi / 96.0);
}