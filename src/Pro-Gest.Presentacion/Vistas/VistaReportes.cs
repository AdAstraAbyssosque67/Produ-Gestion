using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>Reportes de solo lectura: ventas por período, productos con poco stock y valor del inventario.</summary>
[DesignerCategory("Code")]
internal sealed class VistaReportes : UserControl
{
    private const string ReporteVentas = "Ventas por período";
    private const string ReportePocoStock = "Productos con poco stock";
    private const string ReporteInventario = "Valor del inventario";

    private readonly ServicioReportes _reportes;

    private readonly ComboBox _cmbReporte = FabricaControles.CrearCombo();
    private readonly DateTimePicker _dtpDesde = ControlesExtra.CrearFecha();
    private readonly DateTimePicker _dtpHasta = ControlesExtra.CrearFecha();
    private readonly Button _btnGenerar = FabricaControles.CrearBoton("Generar", EstiloBoton.Primario);
    private readonly DataGridView _grilla = new();
    private readonly Label _lblResumen = new();

    private Control _campoDesde = null!;
    private Control _campoHasta = null!;

    public VistaReportes(ServicioReportes reportes)
    {
        ArgumentNullException.ThrowIfNull(reportes);
        _reportes = reportes;

        ConstruirInterfaz();
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        _cmbReporte.Items.AddRange(new object[] { ReporteVentas, ReportePocoStock, ReporteInventario });
        _cmbReporte.SelectedIndex = 0;
        _cmbReporte.SelectedIndexChanged += (_, _) => ActualizarCamposFecha();

        // Por defecto: del primer día del mes a hoy.
        DateTime hoy = DateTime.Today;
        _dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1);
        _dtpHasta.Value = hoy;

        _btnGenerar.Click += AlGenerar;
        var celdaBoton = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        _btnGenerar.Location = new Point(0, 22);
        celdaBoton.Controls.Add(_btnGenerar);

        _campoDesde = FabricaControles.CrearCampo("Desde", _dtpDesde);
        _campoHasta = FabricaControles.CrearCampo("Hasta", _dtpHasta);

        var filtros = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0)
        };
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filtros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtros.Controls.Add(FabricaControles.CrearCampo("Reporte", _cmbReporte), 0, 0);
        filtros.Controls.Add(_campoDesde, 1, 0);
        filtros.Controls.Add(_campoHasta, 2, 0);
        filtros.Controls.Add(celdaBoton, 3, 0);

        var tarjetaFiltros = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaFiltros.Controls.Add(filtros);

        FabricaControles.EstilizarGrilla(_grilla);
        _grilla.Dock = DockStyle.Fill;

        _lblResumen.Dock = DockStyle.Bottom;
        _lblResumen.Height = 30;
        _lblResumen.Font = Tema.FuenteTarjetaTitulo;
        _lblResumen.ForeColor = Tema.TextoPrincipal;
        _lblResumen.TextAlign = ContentAlignment.MiddleLeft;

        var tarjetaResultado = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaResultado.Controls.Add(_grilla);        // Fill primero
        tarjetaResultado.Controls.Add(_lblResumen);    // Bottom después

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Tema.Fondo,
            Margin = new Padding(0)
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        raiz.Controls.Add(tarjetaFiltros, 0, 0);
        raiz.Controls.Add(tarjetaResultado, 0, 2);

        Controls.Add(raiz);

        ActualizarCamposFecha();
        ResumeLayout(true);
    }

    // Las fechas solo se usan en el reporte de ventas.
    private void ActualizarCamposFecha()
    {
        bool esVentas = _cmbReporte.SelectedItem as string == ReporteVentas;
        _campoDesde.Visible = esVentas;
        _campoHasta.Visible = esVentas;
    }

    private void AlGenerar(object? sender, EventArgs e)
    {
        switch (_cmbReporte.SelectedItem as string)
        {
            case ReporteVentas:
                GenerarVentas();
                break;
            case ReportePocoStock:
                GenerarPocoStock();
                break;
            case ReporteInventario:
                GenerarInventario();
                break;
            default:
                Mensajes.MostrarErrores(this, "Falta el reporte", new[] { "Elija un reporte." });
                break;
        }
    }

    private void GenerarVentas()
    {
        var periodo = _reportes.ValidarPeriodo(_dtpDesde.Value, _dtpHasta.Value);
        if (!periodo.EsValido)
        {
            Mensajes.MostrarErrores(this, "Período no válido", periodo.Errores);
            return;
        }

        var resumen = _reportes.VentasPorPeriodo(_dtpDesde.Value, _dtpHasta.Value);

        Mostrar(
            new BindingList<VentaDia>(resumen.Dias.ToList()),
            FabricaControles.Columna("Fecha", nameof(VentaDia.Fecha), 40, "dd/MM/yyyy"),
            FabricaControles.Columna("Órdenes", nameof(VentaDia.Ordenes), 25, alinearDerecha: true),
            FabricaControles.Columna("Total", nameof(VentaDia.Total), 35, "N2", alinearDerecha: true));

        _lblResumen.Text = $"{resumen.Ordenes} orden(es) completada(s) | total {resumen.Total:N2}";
    }

    private void GenerarPocoStock()
    {
        var productos = _reportes.ProductosConPocoStock();

        Mostrar(
            new BindingList<Producto>(productos.ToList()),
            FabricaControles.Columna("ID", nameof(Producto.Id), 10),
            FabricaControles.Columna("Nombre", nameof(Producto.Name), 45),
            FabricaControles.Columna("Categoría", nameof(Producto.Category), 30),
            FabricaControles.Columna("Stock", nameof(Producto.Stock), 15, alinearDerecha: true));

        _lblResumen.Text = $"{productos.Count} producto(s) con poco stock";
    }

    private void GenerarInventario()
    {
        var resumen = _reportes.ValorInventario();

        Mostrar(
            new BindingList<ValorCategoria>(resumen.Categorias.ToList()),
            FabricaControles.Columna("Categoría", nameof(ValorCategoria.Categoria), 40),
            FabricaControles.Columna("Productos", nameof(ValorCategoria.Productos), 20, alinearDerecha: true),
            FabricaControles.Columna("Unidades", nameof(ValorCategoria.Unidades), 20, alinearDerecha: true),
            FabricaControles.Columna("Valor", nameof(ValorCategoria.Valor), 20, "N2", alinearDerecha: true));

        _lblResumen.Text = $"{resumen.Unidades} unidad(es) | valor total {resumen.Valor:N2}";
    }

    /// <summary>Cambia las columnas de la grilla según el reporte y le asigna los datos.</summary>
    private void Mostrar(object datos, params DataGridViewColumn[] columnas)
    {
        _grilla.DataSource = null;
        _grilla.Columns.Clear();
        _grilla.Columns.AddRange(columnas);
        _grilla.DataSource = datos;
    }
}
