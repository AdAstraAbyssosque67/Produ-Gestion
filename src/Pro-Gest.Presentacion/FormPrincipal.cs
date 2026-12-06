using System.ComponentModel;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Presentacion.Controles;
using Pro_Gest.Presentacion.Dialogos;
using Pro_Gest.Presentacion.Vistas;

namespace Pro_Gest.Presentacion;

/// <summary>
/// Ventana principal: menú lateral oscuro agrupado en Operaciones, Administración y Cuenta,
/// encabezado con ruta y usuario, y área de contenido con las vistas.
/// El menú solo muestra las secciones para las que el rol de la cuenta tiene permiso.
/// No tiene lógica de negocio: solo navegación, cierre de sesión y cambio de contraseña.
/// </summary>
[DesignerCategory("Code")]
public class FormPrincipal : Form
{
    private readonly ContenedorServicios _servicios;
    private readonly Panel _panelContenido = new();
    private readonly Label _lblMarca = new();
    private readonly Label _lblRuta = new();
    private readonly Label _lblTitulo = new();
    private readonly Label _lblUsuario = new();
    private readonly List<(BotonMenu Boton, UserControl Vista, string Titulo)> _secciones = new();

    public FormPrincipal(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);
        _servicios = servicios;

        ConstruirInterfaz();

        _servicios.Configuracion.Cambio += AlCambiarConfiguracion;
    }

    /// <summary>True si el usuario eligió "Cerrar sesión" (y no solo cerró la ventana).</summary>
    public bool SeCerroSesion { get; private set; }

    private void ConstruirInterfaz()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Tema.Fondo;
        ClientSize = new Size(1240, 740);
        MinimumSize = new Size(1040, 700);
        StartPosition = FormStartPosition.CenterScreen;

        // ----- Encabezado: ruta y usuario arriba, título debajo -----
        _lblRuta.Dock = DockStyle.Fill;
        _lblRuta.ForeColor = Tema.TextoSecundario;
        _lblRuta.TextAlign = ContentAlignment.MiddleLeft;

        _lblUsuario.Dock = DockStyle.Fill;
        _lblUsuario.ForeColor = Tema.TextoSecundario;
        _lblUsuario.TextAlign = ContentAlignment.MiddleRight;
        _lblUsuario.Text = $"{_servicios.Sesion.NombreUsuarioActual}  |  {_servicios.Sesion.UsuarioActual?.Role}";

        _lblTitulo.Dock = DockStyle.Fill;
        _lblTitulo.Font = Tema.FuenteTitulo;
        _lblTitulo.ForeColor = Tema.TextoPrincipal;
        _lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

        var encabezado = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Tema.Fondo,
            Padding = new Padding(24, 8, 24, 0),
            ColumnCount = 2,
            RowCount = 2
        };
        encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        encabezado.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        encabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        encabezado.Controls.Add(_lblRuta, 0, 0);
        encabezado.Controls.Add(_lblUsuario, 1, 0);
        encabezado.Controls.Add(_lblTitulo, 0, 1);
        encabezado.SetColumnSpan(_lblTitulo, 2);

        _panelContenido.Dock = DockStyle.Fill;
        _panelContenido.BackColor = Tema.Fondo;
        _panelContenido.Padding = new Padding(24, 8, 24, 24);

        var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
        // Orden de acoplamiento: el control Fill se agrega PRIMERO y los Top/Left después.
        cuerpo.Controls.Add(_panelContenido);
        cuerpo.Controls.Add(encabezado);

        // ----- Menú lateral -----
        _lblMarca.Dock = DockStyle.Top;
        _lblMarca.Height = 72;
        _lblMarca.Font = Tema.FuenteMarca;
        _lblMarca.ForeColor = Color.White;
        _lblMarca.TextAlign = ContentAlignment.MiddleLeft;
        _lblMarca.Padding = new Padding(20, 0, 0, 0);
        _lblMarca.AutoEllipsis = true;

        var navegacion = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Tema.Menu,
            Padding = new Padding(0)
        };

        var primeraSeccion = ConstruirMenu(navegacion);

        var menu = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Tema.Menu };
        menu.Controls.Add(navegacion);   // Fill primero
        menu.Controls.Add(_lblMarca);    // Top después

        Controls.Add(cuerpo);            // Fill primero
        Controls.Add(menu);              // Left después

        ResumeLayout(false);

        AplicarNombreNegocio();

        // La aplicación abre en la primera sección a la que la cuenta tiene acceso.
        if (primeraSeccion is not null)
            MostrarSeccion(primeraSeccion);
    }

    /// <summary>
    /// Arma el menú según los permisos del rol. Una sección sin permiso ni siquiera se crea,
    /// y un grupo sin ninguna sección visible no muestra su título.
    /// </summary>
    private BotonMenu? ConstruirMenu(FlowLayoutPanel navegacion)
    {
        var sesion = _servicios.Sesion;
        BotonMenu? primera = null;

        void Agregar(Permiso permiso, string texto, string glifo, Func<UserControl> crearVista)
        {
            if (!sesion.TienePermiso(permiso))
                return;

            var boton = AgregarSeccion(navegacion, texto, glifo, crearVista());
            primera ??= boton;
        }

        // Iconos de la fuente Segoe MDL2 Assets (incluida en Windows).
        var permisosOperaciones = new[]
        {
            Permiso.VerPanel, Permiso.GestionarOrdenes, Permiso.GestionarClientes, Permiso.GestionarProductos,
            Permiso.GestionarCategorias, Permiso.VerAutorizaciones, Permiso.VerReportes, Permiso.VerAuditoria
        };

        if (permisosOperaciones.Any(sesion.TienePermiso))
            AgregarGrupo(navegacion, "OPERACIONES");

        Agregar(Permiso.VerPanel, "Panel de ventas", "\uE80F", () => new VistaDashboard(_servicios));
        Agregar(Permiso.GestionarOrdenes, "Órdenes de venta", "\uE7BF", () => new VistaOrdenes(_servicios));
        Agregar(Permiso.GestionarClientes, "Clientes", "\uE716", () => new VistaClientes(_servicios.Clientes));
        Agregar(Permiso.GestionarProductos, "Productos", "\uE719",
            () => new VistaProductos(_servicios.Productos, _servicios.Categorias));
        Agregar(Permiso.GestionarCategorias, "Categorías", "\uE8FD", () => new VistaCategorias(_servicios.Categorias));
        Agregar(Permiso.VerAutorizaciones, "Autorizaciones", "\uE73E", () => new VistaAutorizaciones(_servicios));
        Agregar(Permiso.VerReportes, "Reportes", "\uE9D9", () => new VistaReportes(_servicios.Reportes));
        Agregar(Permiso.VerAuditoria, "Auditoría", "\uE81C", () => new VistaAuditoria(_servicios.Auditoria));

        if (sesion.TienePermiso(Permiso.GestionarUsuarios) || sesion.TienePermiso(Permiso.GestionarConfiguracion))
            AgregarGrupo(navegacion, "ADMINISTRACIÓN");

        Agregar(Permiso.GestionarUsuarios, "Usuarios y roles", "\uE77B", () => new VistaUsuarios(_servicios.Usuarios));
        Agregar(Permiso.GestionarConfiguracion, "Configuración", "\uE713",
            () => new VistaConfiguracion(_servicios.Configuracion));

        // Estas dos acciones las tiene cualquier cuenta.
        AgregarGrupo(navegacion, "CUENTA");
        AgregarAccion(navegacion, "Cambiar contraseña", "\uE72E", AlCambiarContrasena);
        AgregarAccion(navegacion, "Cerrar sesión", "\uE7E8", AlCerrarSesion);

        return primera;
    }

    private static void AgregarGrupo(FlowLayoutPanel navegacion, string texto)
    {
        navegacion.Controls.Add(new Label
        {
            Text = texto,
            Size = new Size(230, 34),
            Font = ControlesExtra.FuenteSeccion,
            ForeColor = Color.FromArgb(138, 145, 155),
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(20, 0, 0, 4),
            Margin = new Padding(0)
        });
    }

    private BotonMenu AgregarSeccion(FlowLayoutPanel navegacion, string texto, string glifo, UserControl vista)
    {
        var boton = new BotonMenu
        {
            Text = texto,
            Glifo = glifo,
            Size = new Size(230, 44),
            Margin = new Padding(0)
        };

        vista.Dock = DockStyle.Fill;
        _panelContenido.Controls.Add(vista);
        _secciones.Add((boton, vista, texto));

        boton.Click += (_, _) => MostrarSeccion(boton);
        navegacion.Controls.Add(boton);

        return boton;
    }

    /// <summary>Botón del menú que ejecuta una acción (abre un cuadro, cierra sesión) en vez de cambiar de vista.</summary>
    private static void AgregarAccion(FlowLayoutPanel navegacion, string texto, string glifo, Action accion)
    {
        var boton = new BotonMenu
        {
            Text = texto,
            Glifo = glifo,
            Size = new Size(230, 44),
            Margin = new Padding(0)
        };

        boton.Click += (_, _) => accion();
        navegacion.Controls.Add(boton);
    }

    /// <summary>Muestra la vista del botón elegido, oculta las demás y marca el botón activo.</summary>
    private void MostrarSeccion(BotonMenu botonActivo)
    {
        foreach (var seccion in _secciones)
        {
            bool esLaActiva = ReferenceEquals(seccion.Boton, botonActivo);

            seccion.Boton.Activo = esLaActiva;
            seccion.Vista.Visible = esLaActiva;

            if (esLaActiva)
                _lblTitulo.Text = seccion.Titulo;
        }

        ActualizarRuta();
    }

    private void ActualizarRuta()
    {
        _lblRuta.Text = $"{_servicios.Configuracion.NombreNegocio}  /  {_lblTitulo.Text}";
    }

    private void AplicarNombreNegocio()
    {
        string nombre = _servicios.Configuracion.NombreNegocio;
        _lblMarca.Text = nombre;
        Text = nombre;
        ActualizarRuta();
    }

    private void AlCambiarConfiguracion(object? sender, EventArgs e) => AplicarNombreNegocio();

    private void AlCambiarContrasena()
    {
        using var dialogo = new FormCambiarContrasena(_servicios.Autenticacion);
        dialogo.ShowDialog(this);
    }

    private void AlCerrarSesion()
    {
        _servicios.Autenticacion.CerrarSesion();
        SeCerroSesion = true;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _servicios.Configuracion.Cambio -= AlCambiarConfiguracion;

        // Si la ventana se cierra con la X, la sesión también se cierra y queda en la auditoría.
        // CerrarSesion no hace nada si la sesión ya estaba cerrada.
        _servicios.Autenticacion.CerrarSesion();
        base.OnFormClosed(e);
    }
}
