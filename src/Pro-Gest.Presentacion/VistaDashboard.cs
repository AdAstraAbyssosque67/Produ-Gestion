using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Presentacion.Controles;
using Pro_Gest.Presentacion.Dialogos;

namespace Pro_Gest.Presentacion;

// 
// Panel de ventas, con la estructura del panel de referencia: encabezado con logo y nombre del negocio,
// interruptor de privacidad, dos pestañas (resumen y acciones rápidas) y seis tarjetas.
// Se actualiza solo cuando cambian las órdenes, los clientes, los productos, las solicitudes o la configuración.
// 
[DesignerCategory("Code")]
internal sealed class VistaDashboard : UserControl
{
    private const string Oculto = "••••";
    private const string MensajePrivado = "Oculto por privacidad";

    private readonly ContenedorServicios _servicios;
    private bool _privado;

    // ----- Encabezado y pestañas -----
    private readonly LogoMarca _logo = new();
    private readonly Label _lblNegocio = new();
    private readonly Interruptor _interruptorPrivacidad = new();
    private readonly BarraPestanas _pestanas = new();
    private readonly Panel _panelResumen = new();
    private readonly Panel _panelAcciones = new();

    // ----- Tarjetas del resumen -----
    private readonly TarjetaDash _tarjetaVentas = new("Ventas");
    private readonly GraficoBarrasVentas _graficoVentas = new();

    private readonly TarjetaDash _tarjetaInventario = new("Inventario");
    private readonly GraficoDona _graficoInventario = new();

    private readonly TarjetaDash _tarjetaOrdenes = new("Estado de órdenes");
    private readonly Label _lblCompletadas = new();
    private readonly BarraProgreso _barraCompletadas = new();
    private readonly Label _lblAnuladas = new();
    private readonly BarraProgreso _barraAnuladas = new();

    private readonly TarjetaDash _tarjetaExistencias = new("Existencias");
    private readonly Label _lblPocoStock = new();
    private readonly Label _lblStockSuficiente = new();
    private readonly BarraProgreso _barraExistencias = new();
    private readonly Label _lblUmbral = new();

    private readonly TarjetaDash _tarjetaTendencia = new("Tendencia de ventas");
    private readonly GraficoLineaVentas _graficoTendencia = new();

    private readonly TarjetaDash _tarjetaRecientes = new("Órdenes recientes", conValor: false, textoEnlace: "Ver todas");
    private readonly ListaResumen _listaRecientes = new();

    private Label? _lblPendientes;

    public VistaDashboard(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);
        _servicios = servicios;

        ConstruirInterfaz();
        Refrescar();

        _servicios.Ordenes.Ordenes.ListChanged += AlCambiarLista;
        _servicios.Clientes.Clientes.ListChanged += AlCambiarLista;
        _servicios.Productos.Productos.ListChanged += AlCambiarLista;
        _servicios.Autorizaciones.Solicitudes.ListChanged += AlCambiarLista;
        _servicios.Configuracion.Cambio += AlCambiarConfiguracion;
    }

    // Se dispara cuando una acción rápida o un enlace pide ir a otra sección del menú.
    public event EventHandler<Permiso>? NavegacionSolicitada;

    // =========================================================================================
    //  Construcción de la interfaz
    // =========================================================================================

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        // ----- Encabezado: logo, nombre del negocio y privacidad -----
        var tarjetaLogo = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0, 6, 14, 6), Padding = new Padding(8) };
        _logo.Dock = DockStyle.Fill;
        tarjetaLogo.Controls.Add(_logo);

        _lblNegocio.Dock = DockStyle.Fill;
        _lblNegocio.Font = Tema.FuenteTitulo;
        _lblNegocio.ForeColor = Tema.TextoPrincipal;
        _lblNegocio.TextAlign = ContentAlignment.MiddleLeft;

        _interruptorPrivacidad.Margin = new Padding(10, 0, 0, 0);
        _interruptorPrivacidad.ActivoCambiado += (_, _) =>
        {
            _privado = _interruptorPrivacidad.Activo;
            Refrescar();
        };

        var etiquetaPrivacidad = new Label
        {
            Text = "Privacidad",
            AutoSize = true,
            ForeColor = Tema.TextoSecundario,
            Margin = new Padding(0, 4, 0, 0)
        };

        var privacidad = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 24, 0, 0),
            Margin = new Padding(0)
        };
        privacidad.Controls.Add(_interruptorPrivacidad);   // El primero queda en el extremo derecho.
        privacidad.Controls.Add(etiquetaPrivacidad);

        var encabezado = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0)
        };
        encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
        encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        encabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        encabezado.Controls.Add(tarjetaLogo, 0, 0);
        encabezado.Controls.Add(_lblNegocio, 1, 0);
        encabezado.Controls.Add(privacidad, 2, 0);

        // ----- Pestañas -----
        _pestanas.Dock = DockStyle.Fill;
        _pestanas.Agregar("Resumen del negocio");
        _pestanas.Agregar("Acciones rápidas");
        _pestanas.IndiceCambiado += (_, _) =>
        {
            _panelResumen.Visible = _pestanas.Indice == 0;
            _panelAcciones.Visible = _pestanas.Indice == 1;
        };

        // ----- Contenido de las dos pestañas -----
        _panelResumen.Dock = DockStyle.Fill;
        _panelResumen.BackColor = Tema.Fondo;
        _panelResumen.Padding = new Padding(0, 16, 0, 0);
        _panelResumen.Controls.Add(ConstruirResumen());

        _panelAcciones.Dock = DockStyle.Fill;
        _panelAcciones.BackColor = Tema.Fondo;
        _panelAcciones.Visible = false;
        _panelAcciones.Controls.Add(ConstruirAcciones());

        var contenido = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
        contenido.Controls.Add(_panelResumen);
        contenido.Controls.Add(_panelAcciones);

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Tema.Fondo,
            Margin = new Padding(0)
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        raiz.Controls.Add(encabezado, 0, 0);
        raiz.Controls.Add(_pestanas, 0, 1);
        raiz.Controls.Add(contenido, 0, 2);

        Controls.Add(raiz);
        ResumeLayout(true);
    }

    // Rejilla de seis tarjetas: tres columnas por dos filas.
    private Control ConstruirResumen()
    {
        var rejilla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            BackColor = Tema.Fondo,
            Margin = new Padding(0)
        };
        for (int i = 0; i < 3; i++)
            rejilla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3F));
        rejilla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        rejilla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        _graficoVentas.Dock = DockStyle.Fill;
        _tarjetaVentas.Cuerpo.Controls.Add(_graficoVentas);

        _graficoInventario.Dock = DockStyle.Fill;
        _tarjetaInventario.Cuerpo.Controls.Add(_graficoInventario);

        _tarjetaOrdenes.Cuerpo.Controls.Add(ConstruirCuerpoOrdenes());
        _tarjetaExistencias.Cuerpo.Controls.Add(ConstruirCuerpoExistencias());

        _graficoTendencia.Dock = DockStyle.Fill;
        _tarjetaTendencia.Cuerpo.Controls.Add(_graficoTendencia);

        _listaRecientes.Dock = DockStyle.Fill;
        _tarjetaRecientes.Cuerpo.Controls.Add(_listaRecientes);
        _tarjetaRecientes.EnlaceVisible = _servicios.Sesion.TienePermiso(Permiso.GestionarOrdenes);
        _tarjetaRecientes.EnlaceClick += (_, _) => NavegacionSolicitada?.Invoke(this, Permiso.GestionarOrdenes);

        Colocar(rejilla, _tarjetaVentas, 0, 0);
        Colocar(rejilla, _tarjetaInventario, 1, 0);
        Colocar(rejilla, _tarjetaOrdenes, 2, 0);
        Colocar(rejilla, _tarjetaExistencias, 0, 1);
        Colocar(rejilla, _tarjetaTendencia, 1, 1);
        Colocar(rejilla, _tarjetaRecientes, 2, 1);

        return rejilla;
    }

    // Deja una separación entre tarjetas (la última columna y la última fila no necesitan margen).
    private static void Colocar(TableLayoutPanel rejilla, Control tarjeta, int columna, int fila)
    {
        tarjeta.Margin = new Padding(0, 0, columna < 2 ? 16 : 0, fila < 1 ? 16 : 0);
        rejilla.Controls.Add(tarjeta, columna, fila);
    }

    private Control ConstruirCuerpoOrdenes()
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Color.White,
            Margin = new Padding(0)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        foreach (var etiqueta in new[] { _lblCompletadas, _lblAnuladas })
        {
            etiqueta.Dock = DockStyle.Fill;
            etiqueta.ForeColor = Tema.TextoPrincipal;
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;
            etiqueta.BackColor = Color.White;
        }

        _barraCompletadas.Dock = DockStyle.Fill;
        _barraAnuladas.Dock = DockStyle.Fill;

        tabla.Controls.Add(_lblCompletadas, 0, 0);
        tabla.Controls.Add(_barraCompletadas, 0, 1);
        tabla.Controls.Add(_lblAnuladas, 0, 3);
        tabla.Controls.Add(_barraAnuladas, 0, 4);

        return tabla;
    }

    private Control ConstruirCuerpoExistencias()
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            BackColor = Color.White,
            Margin = new Padding(0)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        ConfigurarNumeroGrande(_lblPocoStock, Tema.Naranja);
        ConfigurarNumeroGrande(_lblStockSuficiente, Tema.Acento);

        _barraExistencias.Dock = DockStyle.Fill;
        _barraExistencias.Margin = new Padding(0, 9, 0, 9);

        _lblUmbral.Dock = DockStyle.Fill;
        _lblUmbral.ForeColor = Tema.TextoSecundario;
        _lblUmbral.BackColor = Color.White;
        _lblUmbral.TextAlign = ContentAlignment.TopLeft;

        tabla.Controls.Add(_lblPocoStock, 0, 0);
        tabla.Controls.Add(_lblStockSuficiente, 1, 0);
        tabla.Controls.Add(CrearLeyendaPequena("Con poco stock"), 0, 1);
        tabla.Controls.Add(CrearLeyendaPequena("Con stock suficiente"), 1, 1);
        tabla.Controls.Add(_barraExistencias, 0, 2);
        tabla.SetColumnSpan(_barraExistencias, 2);
        tabla.Controls.Add(_lblUmbral, 0, 3);
        tabla.SetColumnSpan(_lblUmbral, 2);

        return tabla;
    }

    private static void ConfigurarNumeroGrande(Label etiqueta, Color color)
    {
        etiqueta.Dock = DockStyle.Fill;
        etiqueta.Font = Tema.FuenteValorGrande;
        etiqueta.ForeColor = color;
        etiqueta.BackColor = Color.White;
        etiqueta.TextAlign = ContentAlignment.MiddleLeft;
        etiqueta.Text = "0";
    }

    private static Label CrearLeyendaPequena(string texto) => new()
    {
        Text = texto,
        Dock = DockStyle.Fill,
        ForeColor = Tema.TextoSecundario,
        BackColor = Color.White,
        TextAlign = ContentAlignment.TopLeft
    };

    // Pestaña "Acciones rápidas": una tarjeta por cada cosa que la cuenta puede hacer.
    private Control ConstruirAcciones()
    {
        var flujo = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true,
            BackColor = Tema.Fondo,
            Padding = new Padding(0, 16, 0, 0)
        };

        var sesion = _servicios.Sesion;

        if (sesion.TienePermiso(Permiso.GestionarOrdenes))
        {
            var boton = FabricaControles.CrearBoton("+ Nueva orden", EstiloBoton.Primario);
            boton.Click += (_, _) => AbrirNuevaOrden();
            flujo.Controls.Add(CrearTarjetaAccion(
                "Registrar una venta",
                CrearDescripcion("Elija un cliente y los productos. El stock se descuenta al registrar la orden."),
                boton));
        }

        AgregarAccionDeNavegacion(flujo, Permiso.GestionarClientes, "Agregar un cliente",
            "Registre los datos de un cliente para poder venderle.", "Ir a Clientes");

        AgregarAccionDeNavegacion(flujo, Permiso.GestionarProductos, "Agregar un producto",
            "Registre un producto con su precio, su stock y su categoría.", "Ir a Productos");

        if (sesion.TienePermiso(Permiso.VerAutorizaciones))
        {
            _lblPendientes = CrearDescripcion(string.Empty);

            var boton = FabricaControles.CrearBoton("Ir a Autorizaciones", EstiloBoton.Secundario);
            boton.Width = 170;
            boton.Click += (_, _) => NavegacionSolicitada?.Invoke(this, Permiso.VerAutorizaciones);
            flujo.Controls.Add(CrearTarjetaAccion("Revisar solicitudes", _lblPendientes, boton));
        }

        AgregarAccionDeNavegacion(flujo, Permiso.VerReportes, "Consultar reportes",
            "Ventas por período, productos con poco stock y valor del inventario.", "Ir a Reportes");

        return flujo;
    }

    private void AgregarAccionDeNavegacion(
        FlowLayoutPanel flujo, Permiso permiso, string titulo, string texto, string textoBoton)
    {
        if (!_servicios.Sesion.TienePermiso(permiso))
            return;

        var boton = FabricaControles.CrearBoton(textoBoton, EstiloBoton.Secundario);
        boton.Width = 170;
        boton.Click += (_, _) => NavegacionSolicitada?.Invoke(this, permiso);

        flujo.Controls.Add(CrearTarjetaAccion(titulo, CrearDescripcion(texto), boton));
    }

    private static Label CrearDescripcion(string texto) => new()
    {
        Text = texto,
        AutoSize = false,
        ForeColor = Tema.TextoSecundario,
        BackColor = Color.White
    };

    private static PanelTarjeta CrearTarjetaAccion(string titulo, Label descripcion, Button boton)
    {
        var tarjeta = new PanelTarjeta
        {
            Size = new Size(340, 176),
            Margin = new Padding(0, 0, 16, 16),
            Padding = new Padding(18, 14, 18, 14)
        };

        var lblTitulo = new Label
        {
            Text = titulo,
            Font = Tema.FuenteTarjetaTitulo,
            ForeColor = Tema.TextoPrincipal,
            BackColor = Color.White,
            Dock = DockStyle.Top,
            Height = 30,
            TextAlign = ContentAlignment.MiddleLeft
        };

        descripcion.Dock = DockStyle.Fill;

        var zonaBoton = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.White };
        boton.Location = new Point(0, 6);
        zonaBoton.Controls.Add(boton);

        tarjeta.Controls.Add(descripcion);   // Fill primero
        tarjeta.Controls.Add(zonaBoton);     // Bottom
        tarjeta.Controls.Add(lblTitulo);     // Top, el último
        return tarjeta;
    }

    // =========================================================================================
    //  Datos
    // =========================================================================================

    // Con la privacidad activada, los importes se reemplazan por puntos.
    private string Monto(decimal valor) => _privado ? Oculto : valor.ToString("N2");

    private string? MensajeGrafico(bool hayDatos, string mensajeSinDatos) =>
        _privado ? MensajePrivado : hayDatos ? null : mensajeSinDatos;

    // Recalcula todas las tarjetas a partir de los datos actuales.
    private void Refrescar()
    {
        string nombreNegocio = _servicios.Configuracion.NombreNegocio;
        _lblNegocio.Text = nombreNegocio;
        _logo.Nombre = nombreNegocio;

        DateTime hoy = DateTime.Today;
        var ordenes = _servicios.Ordenes.Ordenes.ToList();
        var completadas = ordenes.Where(o => o.Status == EstadoOrden.Completada).ToList();
        var anuladas = ordenes.Where(o => o.Status == EstadoOrden.Anulada).ToList();

        // ----- Ventas de los últimos 7 días (de la más antigua a la de hoy) -----
        var dias = Enumerable.Range(0, 7).Select(i => hoy.AddDays(i - 6)).ToList();
        string[] etiquetas = dias.Select(d => d.ToString("dd/MM")).ToArray();
        double[] ventasPorDia = dias
            .Select(d => (double)completadas.Where(o => o.Timestamp.Date == d).Sum(o => o.Total))
            .ToArray();
        double[] anuladasPorDia = dias
            .Select(d => (double)anuladas.Where(o => o.Timestamp.Date == d).Sum(o => o.Total))
            .ToArray();

        decimal ventasSemana = completadas.Where(o => o.Timestamp.Date >= dias[0]).Sum(o => o.Total);
        decimal ventasHoy = completadas.Where(o => o.Timestamp.Date == hoy).Sum(o => o.Total);
        bool hayVentas = ventasPorDia.Any(v => v > 0);
        bool hayMovimientos = hayVentas || anuladasPorDia.Any(v => v > 0);

        _tarjetaVentas.Establecer(Monto(ventasSemana), "Últimos 7 días · órdenes completadas");
        _graficoVentas.Mostrar(etiquetas, ventasPorDia, anuladasPorDia,
            MensajeGrafico(hayMovimientos, "Sin ventas en los últimos 7 días"));

        _tarjetaTendencia.Establecer(Monto(ventasHoy), "Ventas de hoy");
        _graficoTendencia.Mostrar(etiquetas, ventasPorDia,
            MensajeGrafico(hayVentas, "Sin ventas en los últimos 7 días"));

        // ----- Inventario por categoría -----
        var productos = _servicios.Productos.Productos.ToList();
        decimal valorInventario = productos.Sum(p => p.Price * p.Stock);

        var porCategoria = productos
            .GroupBy(p => p.Category)
            .Select(g => (Categoria: g.Key, Valor: g.Sum(p => p.Price * p.Stock)))
            .Where(c => c.Valor > 0)
            .OrderByDescending(c => c.Valor)
            .ToList();

        var datosDona = _privado
            ? new List<(string Etiqueta, string Valor, decimal Peso)>()
            : porCategoria.Select(c => (Etiqueta: c.Categoria, Valor: Monto(c.Valor), Peso: c.Valor)).ToList();

        _tarjetaInventario.Establecer(Monto(valorInventario), "Valor del inventario por categoría");
        _graficoInventario.Mostrar(datosDona, _privado ? MensajePrivado : "Sin productos con stock");

        // ----- Estado de las órdenes -----
        int totalOrdenes = ordenes.Count;
        decimal importeCompletadas = completadas.Sum(o => o.Total);

        _tarjetaOrdenes.Establecer(totalOrdenes.ToString(), "Órdenes registradas");
        _lblCompletadas.Text = $"Completadas  ·  {completadas.Count}  ·  {Monto(importeCompletadas)}";
        _barraCompletadas.Establecer(totalOrdenes, (completadas.Count, Tema.Acento));
        _lblAnuladas.Text = $"Anuladas  ·  {anuladas.Count}";
        _barraAnuladas.Establecer(totalOrdenes, (anuladas.Count, Tema.Turquesa));

        // ----- Existencias -----
        int umbral = _servicios.Configuracion.UmbralStockBajo;
        int totalProductos = productos.Count;
        int conPocoStock = productos.Count(p => p.Stock <= umbral);
        int conStockSuficiente = totalProductos - conPocoStock;

        _tarjetaExistencias.Establecer(totalProductos.ToString(), "Productos registrados");
        _lblPocoStock.Text = conPocoStock.ToString();
        _lblStockSuficiente.Text = conStockSuficiente.ToString();
        _barraExistencias.Establecer(totalProductos, (conPocoStock, Tema.Naranja), (conStockSuficiente, Tema.Acento));
        _lblUmbral.Text = $"Se considera poco stock: {umbral} unidad(es) o menos.";

        // ----- Órdenes recientes -----
        var filas = ordenes
            .OrderByDescending(o => o.Id)
            .Take(6)
            .Select(o => new FilaResumen(
                $"Orden #{o.Id}",
                $"{o.CustomerName} · {o.Timestamp:dd/MM HH:mm}",
                Monto(o.Total),
                o.Status.ToString(),
                o.Status == EstadoOrden.Completada ? Tema.Acento : Tema.Naranja))
            .ToList();

        _listaRecientes.Establecer(filas, "Aún no hay órdenes");

        // ----- Pestaña de acciones rápidas -----
        if (_lblPendientes is not null)
        {
            int pendientes = _servicios.Autorizaciones.Solicitudes.Count(s => s.Status == EstadoSolicitud.Pendiente);
            _lblPendientes.Text = pendientes == 0
                ? "No hay solicitudes de anulación pendientes."
                : $"Hay {pendientes} solicitud(es) de anulación pendiente(s) de revisión.";
        }
    }

    private void AbrirNuevaOrden()
    {
        using var dialogo = new FormNuevaOrden(_servicios.Ordenes, _servicios.Clientes, _servicios.Productos);
        dialogo.ShowDialog(this);   // El panel se actualiza solo si se registró la orden.
    }

    private void AlCambiarLista(object? sender, ListChangedEventArgs e) => Refrescar();

    private void AlCambiarConfiguracion(object? sender, EventArgs e) => Refrescar();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _servicios.Ordenes.Ordenes.ListChanged -= AlCambiarLista;
            _servicios.Clientes.Clientes.ListChanged -= AlCambiarLista;
            _servicios.Productos.Productos.ListChanged -= AlCambiarLista;
            _servicios.Autorizaciones.Solicitudes.ListChanged -= AlCambiarLista;
            _servicios.Configuracion.Cambio -= AlCambiarConfiguracion;
        }

        base.Dispose(disposing);
    }
}
