namespace Pro_Gest.Presentacion.Controles;

// 
// Tarjeta del panel: título en mayúsculas, una cifra grande, una línea de detalle y un espacio
// (Cuerpo) para un gráfico, una lista o lo que haga falta. Opcionalmente lleva un enlace arriba a la derecha.
// 
internal sealed class TarjetaDash : PanelTarjeta
{
    private readonly Label _lblValor = new();
    private readonly Label _lblSubtitulo = new();
    private readonly LinkLabel? _enlace;

    public TarjetaDash(string titulo, bool conValor = true, string? textoEnlace = null)
    {
        Dock = DockStyle.Fill;
        Margin = new Padding(0);
        Padding = new Padding(18, 14, 18, 14);

        var lblTitulo = new Label
        {
            Text = titulo.ToUpperInvariant(),
            Font = Tema.FuenteTituloTarjeta,
            ForeColor = Tema.TextoPrincipal,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var cabecera = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.Transparent };
        cabecera.Controls.Add(lblTitulo);   // Fill primero

        if (textoEnlace is not null)
        {
            _enlace = new LinkLabel
            {
                Text = textoEnlace,
                AutoSize = true,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight,
                LinkColor = Tema.Azul,
                ActiveLinkColor = Tema.Azul,
                VisitedLinkColor = Tema.Azul,
                LinkBehavior = LinkBehavior.HoverUnderline,
                BackColor = Color.White
            };
            _enlace.LinkClicked += (_, _) => EnlaceClick?.Invoke(this, EventArgs.Empty);
            cabecera.Controls.Add(_enlace);
        }

        Cuerpo.Dock = DockStyle.Fill;
        Cuerpo.BackColor = Color.White;

        _lblValor.Dock = DockStyle.Top;
        _lblValor.Height = 42;
        _lblValor.Font = Tema.FuenteValorGrande;
        _lblValor.ForeColor = Tema.TextoPrincipal;
        _lblValor.TextAlign = ContentAlignment.MiddleLeft;
        _lblValor.BackColor = Color.White;
        _lblValor.Text = "—";

        _lblSubtitulo.Dock = DockStyle.Top;
        _lblSubtitulo.Height = 22;
        _lblSubtitulo.ForeColor = Tema.TextoSecundario;
        _lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
        _lblSubtitulo.BackColor = Color.White;

        // Orden de acoplamiento: el Fill primero y los Top después (el último queda arriba).
        Controls.Add(Cuerpo);
        if (conValor)
        {
            Controls.Add(_lblSubtitulo);
            Controls.Add(_lblValor);
        }
        Controls.Add(cabecera);
    }

    // Contenido de la tarjeta bajo la cifra: un gráfico, una lista...
    public Panel Cuerpo { get; } = new();

    // Se dispara al pulsar el enlace de arriba a la derecha (si la tarjeta lo tiene).
    public event EventHandler? EnlaceClick;

    public bool EnlaceVisible
    {
        get => _enlace?.Visible ?? false;
        set
        {
            if (_enlace is not null)
                _enlace.Visible = value;
        }
    }

    public void Establecer(string valor, string subtitulo)
    {
        _lblValor.Text = valor;
        _lblSubtitulo.Text = subtitulo;
    }
}
