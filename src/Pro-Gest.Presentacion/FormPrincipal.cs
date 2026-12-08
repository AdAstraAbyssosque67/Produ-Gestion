using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Presentacion.Controles;
using Pro_Gest.Presentacion.Dialogos;
using Pro_Gest.Presentacion.Vistas;

namespace Pro_Gest.Presentacion;

// 
// Ventana principal con la estructura de la aplicación de referencia: menú lateral oscuro con la sección activa en negro
// y el botón "+ Nuevo"; barra superior con el nombre del negocio, ayuda, campana de avisos, ajustes y el avatar de la cuenta;
// y el área de contenido. El menú solo muestra las secciones para las que el rol de la cuenta tiene permiso.
// No tiene lógica de negocio: solo navegación, cierre de sesión y cambios en la propia cuenta.
// 
[DesignerCategory("Code")]
public class FormPrincipal : Form
{
    private readonly ContenedorServicios _servicios;

    private readonly Panel _menu = new();
    private readonly LogoMarca _logo = new();
    private readonly Label _lblMarca = new();
    private readonly Label _lblNegocio = new();
    private readonly Label _lblTitulo = new();
    private readonly Panel _panelTitulo = new();
    private readonly Panel _panelContenido = new();
    private readonly BotonIcono _btnCampana = new();
    private readonly Avatar _avatar = new();
    private readonly ContextMenuStrip _menuNuevo = new();
    private readonly ContextMenuStrip _menuCuenta = new();
    private readonly List<(Permiso Permiso, BotonMenu Boton, UserControl Vista, string Titulo)> _secciones = new();

    public FormPrincipal(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);
        _servicios = servicios;

        ConstruirInterfaz();

        _servicios.Configuracion.Cambio += AlCambiarConfiguracion;
        _servicios.Autorizaciones.Solicitudes.ListChanged += AlCambiarSolicitudes;
    }

    // True si el usuario eligió "Cerrar sesión" (y no solo cerró la ventana).
    public bool SeCerroSesion { get; private set; }

    // =========================================================================================
    //  Construcción de la interfaz
    // =========================================================================================

    private void ConstruirInterfaz()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Tema.Fondo;
        ClientSize = new Size(1280, 760);
        MinimumSize = new Size(1080, 700);
        StartPosition = FormStartPosition.CenterScreen;

        var barraSuperior = ConstruirBarraSuperior();

        // Título de la sección (el panel de ventas trae su propio encabezado y lo oculta).
        _lblTitulo.Dock = DockStyle.Fill;
        _lblTitulo.Font = Tema.FuenteTitulo;
        _lblTitulo.ForeColor = Tema.TextoPrincipal;
        _lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

        _panelTitulo.Dock = DockStyle.Top;
        _panelTitulo.Height = 64;
        _panelTitulo.BackColor = Tema.Fondo;
        _panelTitulo.Padding = new Padding(24, 8, 24, 0);
        _panelTitulo.Controls.Add(_lblTitulo);

        _panelContenido.Dock = DockStyle.Fill;
        _panelContenido.BackColor = Tema.Fondo;
        _panelContenido.Padding = new Padding(24, 0, 24, 24);

        var cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
        // Orden de acoplamiento: el control Fill se agrega PRIMERO y los Top después (el último queda arriba).
        cuerpo.Controls.Add(_panelContenido);
        cuerpo.Controls.Add(_panelTitulo);
        cuerpo.Controls.Add(barraSuperior);

        ConstruirMenuNuevo();
        var primeraSeccion = ConstruirMenuLateral();

        Controls.Add(cuerpo);   // Fill primero
        Controls.Add(_menu);    // Left después

        ResumeLayout(false);

        AplicarNombreNegocio();
        ActualizarUsuario();
        ActualizarCampana();

        // La aplicación abre en la primera sección a la que la cuenta tiene acceso.
        if (primeraSeccion is not null)
            MostrarSeccion(primeraSeccion);
    }

    private Panel ConstruirBarraSuperior()
    {
        var barra = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
        barra.Paint += (_, e) =>
        {
            using var lapiz = new Pen(Tema.Borde);
            e.Graphics.DrawLine(lapiz, 0, barra.Height - 1, barra.Width, barra.Height - 1);
        };

        // Botón de las tres rayas: muestra u oculta el menú lateral.
        var hamburguesa = new BotonIcono { Glifo = "\uE700", Location = new Point(12, 10) };
        hamburguesa.Click += (_, _) => _menu.Visible = !_menu.Visible;

        _lblNegocio.AutoSize = false;
        _lblNegocio.Font = Tema.FuenteTituloTarjeta;
        _lblNegocio.ForeColor = Tema.TextoPrincipal;
        _lblNegocio.BackColor = Color.White;
        _lblNegocio.TextAlign = ContentAlignment.MiddleLeft;
        _lblNegocio.SetBounds(62, 0, 420, 56);

        // Iconos de la derecha: el primero que se agrega queda en el extremo derecho.
        var derecha = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 340,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.White,
            Padding = new Padding(0, 9, 12, 0)
        };

        _avatar.Margin = new Padding(8, 0, 0, 0);
        _avatar.Click += AlPulsarAvatar;
        derecha.Controls.Add(_avatar);

        if (_servicios.Sesion.TienePermiso(Permiso.GestionarConfiguracion))
        {
            var engranaje = new BotonIcono { Glifo = "\uE713" };
            engranaje.Click += (_, _) => NavegarA(Permiso.GestionarConfiguracion);
            derecha.Controls.Add(engranaje);
        }

        _btnCampana.Glifo = "\uE7E7";
        _btnCampana.Click += (_, _) => NavegarA(Permiso.VerAutorizaciones);
        derecha.Controls.Add(_btnCampana);

        var ayuda = new BotonIcono { Glifo = "\uE897", Text = "Ayuda", Size = new Size(90, 36) };
        ayuda.Click += (_, _) => MostrarAyuda();
        derecha.Controls.Add(ayuda);

        barra.Controls.Add(derecha);
        barra.Controls.Add(_lblNegocio);
        barra.Controls.Add(hamburguesa);

        return barra;
    }

    // Opciones del botón "+ Nuevo": solo las que la cuenta puede hacer.
    private void ConstruirMenuNuevo()
    {
        var sesion = _servicios.Sesion;

        if (sesion.TienePermiso(Permiso.GestionarOrdenes))
            _menuNuevo.Items.Add("Nueva orden de venta", null, (_, _) => AbrirNuevaOrden());

        if (sesion.TienePermiso(Permiso.GestionarClientes))
            _menuNuevo.Items.Add("Nuevo cliente", null, (_, _) => NavegarA(Permiso.GestionarClientes));

        if (sesion.TienePermiso(Permiso.GestionarProductos))
            _menuNuevo.Items.Add("Nuevo producto", null, (_, _) => NavegarA(Permiso.GestionarProductos));

        if (sesion.TienePermiso(Permiso.GestionarCategorias))
            _menuNuevo.Items.Add("Nueva categoría", null, (_, _) => NavegarA(Permiso.GestionarCategorias));

        if (sesion.TienePermiso(Permiso.GestionarUsuarios))
            _menuNuevo.Items.Add("Nuevo usuario", null, (_, _) => NavegarA(Permiso.GestionarUsuarios));
    }

    // 
    // Arma el menú lateral según los permisos del rol. Una sección sin permiso ni siquiera se crea.
    // Devuelve el botón de la primera sección disponible.
    // 
    private BotonMenu? ConstruirMenuLateral()
    {
        _menu.Dock = DockStyle.Left;
        _menu.Width = 230;
        _menu.BackColor = Tema.Menu;

        // ----- Marca y botón "+ Nuevo" -----
        var superior = new Panel { Dock = DockStyle.Top, Height = 136, BackColor = Tema.Menu };

        _logo.Location = new Point(20, 18);
        superior.Controls.Add(_logo);

        _lblMarca.SetBounds(70, 18, 146, 40);
        _lblMarca.Font = Tema.FuenteTarjetaTitulo;
        _lblMarca.ForeColor = Color.White;
        _lblMarca.BackColor = Tema.Menu;
        _lblMarca.TextAlign = ContentAlignment.MiddleLeft;
        _lblMarca.AutoEllipsis = true;
        superior.Controls.Add(_lblMarca);

        if (_menuNuevo.Items.Count > 0)
        {
            var pildora = new BotonPildora { Text = "+ Nuevo", Location = new Point(20, 76), Size = new Size(190, 42) };
            pildora.Click += (_, _) => _menuNuevo.Show(pildora, new Point(0, pildora.Height));
            superior.Controls.Add(pildora);
        }

        // ----- Secciones -----
        var navegacion = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Tema.Menu,
            Padding = new Padding(0)
        };

        var sesion = _servicios.Sesion;
        BotonMenu? primera = null;

        void Agregar(Permiso permiso, string texto, Func<UserControl> crearVista)
        {
            if (!sesion.TienePermiso(permiso))
                return;

            var boton = AgregarSeccion(navegacion, permiso, texto, crearVista());
            primera ??= boton;
        }

        Agregar(Permiso.VerPanel, "Panel de ventas", () =>
        {
            var panel = new VistaDashboard(_servicios);
            panel.NavegacionSolicitada += (_, permiso) => NavegarA(permiso);
            return panel;
        });
        Agregar(Permiso.GestionarOrdenes, "Órdenes de venta", () => new VistaOrdenes(_servicios));
        Agregar(Permiso.GestionarClientes, "Clientes", () => new VistaClientes(_servicios.Clientes));
        Agregar(Permiso.GestionarProductos, "Productos",
            () => new VistaProductos(_servicios.Productos, _servicios.Categorias));
        Agregar(Permiso.GestionarCategorias, "Categorías", () => new VistaCategorias(_servicios.Categorias));
        Agregar(Permiso.VerAutorizaciones, "Autorizaciones", () => new VistaAutorizaciones(_servicios));
        Agregar(Permiso.VerReportes, "Reportes", () => new VistaReportes(_servicios.Reportes));
        Agregar(Permiso.VerAuditoria, "Auditoría", () => new VistaAuditoria(_servicios.Auditoria));
        Agregar(Permiso.GestionarUsuarios, "Usuarios y roles", () => new VistaUsuarios(_servicios.Usuarios));
        Agregar(Permiso.GestionarConfiguracion, "Configuración",
            () => new VistaConfiguracion(_servicios.Configuracion));

        _menu.Controls.Add(navegacion);   // Fill primero
        _menu.Controls.Add(superior);     // Top después

        return primera;
    }

    private BotonMenu AgregarSeccion(FlowLayoutPanel navegacion, Permiso permiso, string texto, UserControl vista)
    {
        var boton = new BotonMenu
        {
            Text = texto,
            Size = new Size(230, 42),
            Margin = new Padding(0)
        };

        vista.Dock = DockStyle.Fill;
        _panelContenido.Controls.Add(vista);
        _secciones.Add((permiso, boton, vista, texto));

        boton.Click += (_, _) => MostrarSeccion(boton);
        navegacion.Controls.Add(boton);

        return boton;
    }

    // =========================================================================================
    //  Navegación
    // =========================================================================================

    // Muestra la vista del botón elegido, oculta las demás y marca el botón activo.
    private void MostrarSeccion(BotonMenu botonActivo)
    {
        foreach (var seccion in _secciones)
        {
            bool esLaActiva = ReferenceEquals(seccion.Boton, botonActivo);

            seccion.Boton.Activo = esLaActiva;
            seccion.Vista.Visible = esLaActiva;

            if (esLaActiva)
            {
                _lblTitulo.Text = seccion.Titulo;

                // El panel de ventas tiene su propio encabezado (logo y nombre del negocio).
                _panelTitulo.Visible = seccion.Permiso != Permiso.VerPanel;
            }
        }
    }

    // Va a la sección que exige ese permiso. Si la cuenta no la tiene, no hace nada.
    private void NavegarA(Permiso permiso)
    {
        foreach (var seccion in _secciones)
        {
            if (seccion.Permiso == permiso)
            {
                MostrarSeccion(seccion.Boton);
                return;
            }
        }
    }

    private void AbrirNuevaOrden()
    {
        using var dialogo = new FormNuevaOrden(_servicios.Ordenes, _servicios.Clientes, _servicios.Productos);
        dialogo.ShowDialog(this);
    }

    private void MostrarAyuda()
    {
        ControlesExtra.Informar(this, "Ayuda",
            "• Use el botón «+ Nuevo» para registrar algo rápidamente.\n" +
            "• El menú de la izquierda solo muestra lo que su cuenta puede usar.\n" +
            "• En el panel de ventas, «Privacidad» oculta los importes.\n" +
            "• Su avatar (arriba a la derecha) permite cambiar su nombre de usuario y su contraseña, o cerrar sesión.\n" +
            "• Las cuentas las crea un administrador desde «Usuarios y roles».");
    }

    // =========================================================================================
    //  Datos de la cuenta, avisos y nombre del negocio
    // =========================================================================================

    private void AplicarNombreNegocio()
    {
        string nombre = _servicios.Configuracion.NombreNegocio;

        _lblMarca.Text = nombre;
        _lblNegocio.Text = nombre.ToUpperInvariant();
        _logo.Nombre = nombre;
        Text = nombre;
    }

    private void ActualizarUsuario()
    {
        string nombre = _servicios.Sesion.NombreUsuarioActual;
        _avatar.Letra = nombre.Length > 0 ? nombre[..1] : "?";
    }

    // La campana muestra cuántas solicitudes de anulación esperan a un administrador.
    private void ActualizarCampana()
    {
        int pendientes = _servicios.Sesion.EsAdministrador
            ? _servicios.Autorizaciones.Solicitudes.Count(s => s.Status == EstadoSolicitud.Pendiente)
            : 0;

        _btnCampana.Insignia = pendientes;
    }

    private void AlCambiarConfiguracion(object? sender, EventArgs e) => AplicarNombreNegocio();

    private void AlCambiarSolicitudes(object? sender, ListChangedEventArgs e) => ActualizarCampana();

    // =========================================================================================
    //  Menú de la cuenta (avatar)
    // =========================================================================================

    private void AlPulsarAvatar(object? sender, EventArgs e)
    {
        // Se arma cada vez, porque el nombre de usuario puede haber cambiado.
        _menuCuenta.Items.Clear();

        var usuario = _servicios.Sesion.UsuarioActual;
        _menuCuenta.Items.Add(new ToolStripMenuItem($"{usuario?.UserName}   ({usuario?.Role})") { Enabled = false });
        _menuCuenta.Items.Add(new ToolStripSeparator());
        _menuCuenta.Items.Add("Cambiar nombre de usuario", null, (_, _) => AlCambiarNombre());
        _menuCuenta.Items.Add("Cambiar contraseña", null, (_, _) => AlCambiarContrasena());
        _menuCuenta.Items.Add(new ToolStripSeparator());
        _menuCuenta.Items.Add("Cerrar sesión", null, (_, _) => AlCerrarSesion());

        var debajoDelAvatar = _avatar.PointToScreen(new Point(_avatar.Width, _avatar.Height));
        _menuCuenta.Show(debajoDelAvatar, ToolStripDropDownDirection.BelowLeft);
    }

    private void AlCambiarNombre()
    {
        using var dialogo = new FormCambiarNombreUsuario(_servicios.Autenticacion, _servicios.Sesion.NombreUsuarioActual);

        if (dialogo.ShowDialog(this) == DialogResult.OK)
            ActualizarUsuario();
    }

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
        _servicios.Autorizaciones.Solicitudes.ListChanged -= AlCambiarSolicitudes;

        // Si la ventana se cierra con la X, la sesión también se cierra y queda en la auditoría.
        // CerrarSesion no hace nada si la sesión ya estaba cerrada.
        _servicios.Autenticacion.CerrarSesion();
        base.OnFormClosed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _menuNuevo.Dispose();
            _menuCuenta.Dispose();
        }

        base.Dispose(disposing);
    }
}
