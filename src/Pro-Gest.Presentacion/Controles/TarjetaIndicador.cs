namespace Pro_Gest.Presentacion.Controles;

/// <summary>Tarjeta con un título, una cifra grande y una línea de detalle (por ejemplo "Clientes: 12").</summary>
internal sealed class TarjetaIndicador : PanelTarjeta
{
    private readonly Label _lblTitulo = new();
    private readonly Label _lblValor = new();
    private readonly Label _lblDetalle = new();

    public TarjetaIndicador(string titulo)
    {
        Dock = DockStyle.Fill;
        Margin = new Padding(0);

        _lblTitulo.Text = titulo;
        _lblTitulo.Dock = DockStyle.Top;
        _lblTitulo.Height = 24;
        _lblTitulo.ForeColor = Tema.TextoSecundario;
        _lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

        _lblValor.Text = "—";
        _lblValor.Dock = DockStyle.Top;
        _lblValor.Height = 44;
        _lblValor.Font = ControlesExtra.FuenteValor;
        _lblValor.ForeColor = Tema.TextoPrincipal;
        _lblValor.TextAlign = ContentAlignment.MiddleLeft;

        _lblDetalle.Dock = DockStyle.Fill;
        _lblDetalle.ForeColor = Tema.TextoSecundario;
        _lblDetalle.TextAlign = ContentAlignment.TopLeft;

        // Orden de acoplamiento: el control Fill primero y los Top después (el último queda arriba).
        Controls.Add(_lblDetalle);
        Controls.Add(_lblValor);
        Controls.Add(_lblTitulo);
    }

    public void Establecer(string valor, string detalle)
    {
        _lblValor.Text = valor;
        _lblDetalle.Text = detalle;
    }
}
