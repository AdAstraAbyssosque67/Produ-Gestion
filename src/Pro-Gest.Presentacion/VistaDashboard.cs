using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Pro_Gest.Presentacion.Controles;
using Pro_Gest.Presentacion.Dialogos;

namespace Pro_Gest.Presentacion;

/// <summary>
/// Panel de ventas: cuatro tarjetas con cifras, las órdenes recientes y un gráfico con los importes
/// de las últimas cinco ventas. Se actualiza solo cuando cambian órdenes, clientes, productos o la configuración.
/// </summary>
[DesignerCategory("Code")]
internal sealed class VistaDashboard : UserControl
{
    private readonly ContenedorServicios _servicios;

    private readonly TarjetaIndicador _tarjetaUltimaVenta = new("Última venta");
    private readonly TarjetaIndicador _tarjetaOrdenes = new("Órdenes registradas");
    private readonly TarjetaIndicador _tarjetaClientes = new("Clientes");
    private readonly TarjetaIndicador _tarjetaProductos = new("Productos");
    private readonly DataGridView _grillaRecientes = new();
    private readonly GraficoImportes _grafico = new();

    public VistaDashboard(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);
        _servicios = servicios;

        ConstruirInterfaz();
        Refrescar();

        _servicios.Ordenes.Ordenes.ListChanged += AlCambiarLista;
        _servicios.Clientes.Clientes.ListChanged += AlCambiarLista;
        _servicios.Productos.Productos.ListChanged += AlCambiarLista;
        _servicios.Configuracion.Cambio += AlCambiarConfiguracion;
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        // ----- Botones de acción -----
        var btnActualizar = FabricaControles.CrearBoton("Actualizar", EstiloBoton.Secundario);
        btnActualizar.Click += (_, _) => Refrescar();

        var btnNuevaOrden = FabricaControles.CrearBoton("+ Nueva orden", EstiloBoton.Primario);
        btnNuevaOrden.Click += AlNuevaOrden;

        // De derecha a izquierda: el primero que se agrega queda en el extremo derecho.
        var acciones = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(0)
        };
        btnNuevaOrden.Margin = new Padding(10, 4, 0, 0);
        btnActualizar.Margin = new Padding(10, 4, 0, 0);
        acciones.Controls.Add(btnNuevaOrden);
        acciones.Controls.Add(btnActualizar);

        // ----- Tarjetas de cifras -----
        var tarjetas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0)
        };
        for (int i = 0; i < 4; i++)
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var indicadores = new[] { _tarjetaUltimaVenta, _tarjetaOrdenes, _tarjetaClientes, _tarjetaProductos };
        for (int i = 0; i < indicadores.Length; i++)
        {
            // Separación entre tarjetas (la última no necesita margen derecho).
            indicadores[i].Margin = new Padding(0, 0, i < indicadores.Length - 1 ? 16 : 0, 0);
            tarjetas.Controls.Add(indicadores[i], i, 0);
        }

        // ----- Órdenes recientes -----
        FabricaControles.EstilizarGrilla(_grillaRecientes);
        _grillaRecientes.Dock = DockStyle.Fill;
        _grillaRecientes.Columns.AddRange(
            FabricaControles.Columna("Orden", nameof(OrdenVenta.Id), 10),
            FabricaControles.Columna("Fecha y hora", nameof(OrdenVenta.Timestamp), 25, "dd/MM/yyyy HH:mm"),
            FabricaControles.Columna("Cliente", nameof(OrdenVenta.CustomerName), 30),
            FabricaControles.Columna("Estado", nameof(OrdenVenta.Status), 15),
            FabricaControles.Columna("Total", nameof(OrdenVenta.Total), 20, "N2", alinearDerecha: true));

        var tarjetaRecientes = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaRecientes.Controls.Add(_grillaRecientes);   // Fill primero
        tarjetaRecientes.Controls.Add(CrearTituloTarjeta("Órdenes recientes"));

        // ----- Importes de venta -----
        _grafico.Dock = DockStyle.Fill;

        var subtitulo = new Label
        {
            Text = "Últimas cinco órdenes",
            Dock = DockStyle.Top,
            Height = 24,
            ForeColor = Tema.TextoSecundario,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var tarjetaImportes = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaImportes.Controls.Add(_grafico);                              // Fill primero
        tarjetaImportes.Controls.Add(subtitulo);
        tarjetaImportes.Controls.Add(CrearTituloTarjeta("Importes de venta"));   // El último queda arriba

        var inferior = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0)
        };
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
        inferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        inferior.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inferior.Controls.Add(tarjetaRecientes, 0, 0);
        inferior.Controls.Add(tarjetaImportes, 2, 0);

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Tema.Fondo,
            Margin = new Padding(0)
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        raiz.Controls.Add(acciones, 0, 0);
        raiz.Controls.Add(tarjetas, 0, 1);
        raiz.Controls.Add(inferior, 0, 3);

        Controls.Add(raiz);
        ResumeLayout(true);
    }

    private static Label CrearTituloTarjeta(string texto) => new()
    {
        Text = texto,
        Font = Tema.FuenteTarjetaTitulo,
        ForeColor = Tema.TextoPrincipal,
        Dock = DockStyle.Top,
        Height = 30,
        TextAlign = ContentAlignment.MiddleLeft
    };

    /// <summary>Recalcula las cifras, la tabla y el gráfico a partir de los datos actuales.</summary>
    private void Refrescar()
    {
        var ordenes = _servicios.Ordenes.Ordenes;
        var completadas = ordenes
            .Where(o => o.Status == EstadoOrden.Completada)
            .OrderByDescending(o => o.Id)
            .ToList();
        int anuladas = ordenes.Count - completadas.Count;

        var ultima = completadas.FirstOrDefault();
        _tarjetaUltimaVenta.Establecer(
            ultima is null ? "—" : ultima.Total.ToString("N2"),
            ultima is null ? "Aún no hay ventas" : $"{ultima.Timestamp:dd/MM/yyyy HH:mm} | {ultima.CustomerName}");

        _tarjetaOrdenes.Establecer(
            completadas.Count.ToString(),
            anuladas == 0 ? "Sin órdenes anuladas" : $"{anuladas} anulada(s)");

        _tarjetaClientes.Establecer(_servicios.Clientes.Clientes.Count.ToString(), "Registrados");

        int umbral = _servicios.Configuracion.UmbralStockBajo;
        int totalProductos = _servicios.Productos.Productos.Count;
        int conPocoStock = _servicios.Productos.Productos.Count(p => p.Stock <= umbral);
        _tarjetaProductos.Establecer(
            totalProductos.ToString(),
            conPocoStock == 0 ? "Stock suficiente" : $"{conPocoStock} con poco stock");

        _grillaRecientes.DataSource = new BindingList<OrdenVenta>(
            ordenes.OrderByDescending(o => o.Id).Take(8).ToList());

        // Los importes se muestran de la más antigua a la más reciente.
        var ultimasCinco = completadas
            .Take(5)
            .Reverse()
            .Select(o => ($"#{o.Id}", (double)o.Total))
            .ToList();
        _grafico.Mostrar(ultimasCinco);
    }

    private void AlNuevaOrden(object? sender, EventArgs e)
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
            _servicios.Configuracion.Cambio -= AlCambiarConfiguracion;
        }

        base.Dispose(disposing);
    }
}
