// FormPrincipal.cs  (sin diseñador: se construye por código)
using Pro_Gest.Negocio;

namespace Pro_Gest.Presentacion;

// 
// Ventana principal: menú lateral oscuro + encabezado + área de contenido con las vistas.
// No tiene lógica de negocio: solo navegación entre vistas.
// 
public class FormPrincipal : Form
{
    private readonly Panel _panelContenido = new();
    private readonly Label _lblTitulo = new();
    private readonly BotonMenu _btnDashboard = new();
    private readonly BotonMenu _btnProductos = new();
    private readonly VistaDashboard _vistaDashboard = new();
    private readonly VistaProductos _vistaProductos;

    public FormPrincipal(ServicioProductos servicio)
    {
        ArgumentNullException.ThrowIfNull(servicio);
        _vistaProductos = new VistaProductos(servicio);

        ConstruirInterfaz();
        MostrarVista(_vistaProductos, "Productos", _btnProductos);
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Tema.Fondo;
        ClientSize = new Size(1100, 680);
        MinimumSize = new Size(960, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestión de productos";

        // ----- Zona derecha: encabezado + contenido -----
        _vistaDashboard.Dock = DockStyle.Fill;
        _vistaProductos.Dock = DockStyle.Fill;

        _panelContenido.Dock = DockStyle.Fill;
        _panelContenido.BackColor = Tema.Fondo;
        _panelContenido.Padding = new Padding(24, 8, 24, 24);
        _panelContenido.Controls.Add(_vistaDashboard);
        _panelContenido.Controls.Add(_vistaProductos);

        _lblTitulo.Dock = DockStyle.Fill;
        _lblTitulo.Font = Tema.FuenteTitulo;
        _lblTitulo.ForeColor = Tema.TextoPrincipal;
        _lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

        var encabezado = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Tema.Fondo,
            Padding = new Padding(24, 0, 24, 0)
        };
        encabezado.Controls.Add(_lblTitulo);

        var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
        // Orden de acoplamiento: el control Fill se agrega PRIMERO y los Top/Left después.
        cuerpo.Controls.Add(_panelContenido);
        cuerpo.Controls.Add(encabezado);

        // ----- Menú lateral -----
        var marca = new Label
        {
            Dock = DockStyle.Top,
            Height = 72,
            Text = "Gestión de Productos",
            Font = Tema.FuenteMarca,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0)
        };

        var navegacion = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Tema.Menu,
            Padding = new Padding(0)
        };

        // Iconos de la fuente Segoe MDL2 Assets: E80F = casa, E719 = tienda.
        ConfigurarBotonMenu(_btnDashboard, "Dashboard", "\uE80F", navegacion);
        ConfigurarBotonMenu(_btnProductos, "Productos", "\uE719", navegacion);

        _btnDashboard.Click += (_, _) => MostrarVista(_vistaDashboard, "Dashboard", _btnDashboard);
        _btnProductos.Click += (_, _) => MostrarVista(_vistaProductos, "Productos", _btnProductos);

        var menu = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Tema.Menu };
        menu.Controls.Add(navegacion);   // Fill primero
        menu.Controls.Add(marca);        // Top después

        Controls.Add(cuerpo);            // Fill primero
        Controls.Add(menu);              // Left después

        ResumeLayout(false);
    }

    private static void ConfigurarBotonMenu(BotonMenu boton, string texto, string glifo, Control contenedor)
    {
        boton.Text = texto;
        boton.Glifo = glifo;
        boton.Size = new Size(230, 48);
        boton.Margin = new Padding(0);
        contenedor.Controls.Add(boton);
    }

    // Muestra una vista, oculta la otra y marca el botón activo del menú.
    private void MostrarVista(UserControl vista, string titulo, BotonMenu botonActivo)
    {
        _lblTitulo.Text = titulo;
        _btnDashboard.Activo = ReferenceEquals(botonActivo, _btnDashboard);
        _btnProductos.Activo = ReferenceEquals(botonActivo, _btnProductos);
        _vistaDashboard.Visible = ReferenceEquals(vista, _vistaDashboard);
        _vistaProductos.Visible = ReferenceEquals(vista, _vistaProductos);
    }
}