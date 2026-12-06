using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;
using Pro_Gest.Presentacion.Dialogos;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>
/// Órdenes de venta: lista (la más reciente primero) y, debajo, el detalle de la orden elegida.
/// Un administrador anula directamente; los demás usuarios solicitan la anulación.
/// </summary>
[DesignerCategory("Code")]
internal sealed class VistaOrdenes : UserControl
{
    private readonly ContenedorServicios _servicios;
    private readonly bool _esAdministrador;

    private readonly DataGridView _grillaOrdenes = new();
    private readonly DataGridView _grillaLineas = new();
    private readonly Button _btnNueva = FabricaControles.CrearBoton("+ Nueva orden", EstiloBoton.Primario);
    private readonly Button _btnAnular;

    private int? _ordenSeleccionadaId;

    public VistaOrdenes(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);

        _servicios = servicios;
        _esAdministrador = servicios.Sesion.EsAdministrador;
        _btnAnular = FabricaControles.CrearBoton(
            _esAdministrador ? "Anular orden" : "Solicitar anulación", EstiloBoton.Peligro);

        ConstruirInterfaz();
        RefrescarOrdenes();

        // La lista se actualiza sola cuando cambian las órdenes (nueva, anulada...).
        _servicios.Ordenes.Ordenes.ListChanged += AlCambiarOrdenes;
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        _btnNueva.Click += AlNuevaOrden;
        _btnAnular.Width = 170;
        _btnAnular.Click += AlAnular;
        _btnAnular.Enabled = false;

        var barra = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };
        _btnNueva.Margin = new Padding(0, 4, 10, 0);
        _btnAnular.Margin = new Padding(0, 4, 10, 0);
        barra.Controls.Add(_btnNueva);
        barra.Controls.Add(_btnAnular);

        // ----- Lista de órdenes -----
        FabricaControles.EstilizarGrilla(_grillaOrdenes);
        _grillaOrdenes.Dock = DockStyle.Fill;
        _grillaOrdenes.Columns.AddRange(
            FabricaControles.Columna("Orden", nameof(OrdenVenta.Id), 8),
            FabricaControles.Columna("Fecha y hora", nameof(OrdenVenta.Timestamp), 22, "dd/MM/yyyy HH:mm"),
            FabricaControles.Columna("Cliente", nameof(OrdenVenta.CustomerName), 30),
            FabricaControles.Columna("Estado", nameof(OrdenVenta.Status), 15),
            FabricaControles.Columna("Total", nameof(OrdenVenta.Total), 20, "N2", alinearDerecha: true));
        _grillaOrdenes.SelectionChanged += (_, _) => ActualizarDetalleYBotones();

        var tarjetaOrdenes = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaOrdenes.Controls.Add(_grillaOrdenes);

        // ----- Detalle de la orden elegida -----
        FabricaControles.EstilizarGrilla(_grillaLineas);
        _grillaLineas.Dock = DockStyle.Fill;
        _grillaLineas.Columns.AddRange(
            FabricaControles.Columna("Producto", nameof(LineaOrden.ProductName), 45),
            FabricaControles.Columna("Cantidad", nameof(LineaOrden.Quantity), 15, alinearDerecha: true),
            FabricaControles.Columna("Precio", nameof(LineaOrden.UnitPrice), 20, "N2", alinearDerecha: true),
            FabricaControles.Columna("Subtotal", nameof(LineaOrden.Subtotal), 20, "N2", alinearDerecha: true));

        var tituloDetalle = new Label
        {
            Text = "Detalle de la orden elegida",
            Font = Tema.FuenteTarjetaTitulo,
            ForeColor = Tema.TextoPrincipal,
            Dock = DockStyle.Top,
            Height = 30,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var tarjetaLineas = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaLineas.Controls.Add(_grillaLineas);   // Fill primero
        tarjetaLineas.Controls.Add(tituloDetalle);   // Top después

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
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(tarjetaOrdenes, 0, 1);
        raiz.Controls.Add(tarjetaLineas, 0, 3);

        Controls.Add(raiz);
        ResumeLayout(true);
    }

    private void RefrescarOrdenes()
    {
        // Al reenlazar, la grilla pierde la selección: se recuerda para volver a elegir la misma orden.
        int? recordar = _ordenSeleccionadaId;

        _grillaOrdenes.DataSource = new BindingList<OrdenVenta>(
            _servicios.Ordenes.Ordenes.OrderByDescending(o => o.Id).ToList());
        _grillaOrdenes.ClearSelection();

        if (recordar is not null)
        {
            foreach (DataGridViewRow fila in _grillaOrdenes.Rows)
            {
                if (fila.DataBoundItem is OrdenVenta orden && orden.Id == recordar)
                {
                    fila.Selected = true;
                    break;
                }
            }
        }

        ActualizarDetalleYBotones();
    }

    private OrdenVenta? OrdenSeleccionada() =>
        _grillaOrdenes.SelectedRows.Count > 0
            ? _grillaOrdenes.SelectedRows[0].DataBoundItem as OrdenVenta
            : null;

    private void ActualizarDetalleYBotones()
    {
        var orden = OrdenSeleccionada();
        _ordenSeleccionadaId = orden?.Id;

        _grillaLineas.DataSource = orden is null
            ? new BindingList<LineaOrden>()
            : new BindingList<LineaOrden>(orden.Lines.ToList());

        // Solo se puede anular (o pedir la anulación de) una orden completada.
        _btnAnular.Enabled = orden is not null && orden.Status == EstadoOrden.Completada;
    }

    private void AlCambiarOrdenes(object? sender, ListChangedEventArgs e) => RefrescarOrdenes();

    private void AlNuevaOrden(object? sender, EventArgs e)
    {
        using var dialogo = new FormNuevaOrden(_servicios.Ordenes, _servicios.Clientes, _servicios.Productos);
        dialogo.ShowDialog(this);   // La lista se actualiza sola si se registró la orden.
    }

    private void AlAnular(object? sender, EventArgs e)
    {
        var orden = OrdenSeleccionada();
        if (orden is null)
            return;

        if (_esAdministrador)
        {
            bool confirmado = Mensajes.Confirmar(
                this, "Anular orden", $"¿Anular la orden {orden.Id}? Se devolverá el stock de sus productos.");
            if (!confirmado)
                return;

            MostrarSiHayErrores(
                _servicios.Ordenes.Anular(orden.Id, "Anulada por el administrador"),
                "No se pudo anular la orden");
            return;
        }

        string? motivo = DialogoMotivo.Solicitar(
            this, "Solicitar anulación", $"Indique el motivo para anular la orden {orden.Id}:");
        if (motivo is null)
            return;

        bool enviada = MostrarSiHayErrores(
            _servicios.Autorizaciones.SolicitarAnulacion(orden.Id, motivo),
            "No se pudo enviar la solicitud");

        if (enviada)
        {
            ControlesExtra.Informar(this, "Solicitud enviada",
                "La solicitud quedó pendiente de aprobación por un administrador.");
        }
    }

    /// <summary>Si el resultado trae errores los muestra todos juntos y devuelve false.</summary>
    private bool MostrarSiHayErrores(ResultadoValidacion resultado, string titulo)
    {
        if (resultado.EsValido)
            return true;

        Mensajes.MostrarErrores(this, titulo, resultado.Errores);
        return false;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _servicios.Ordenes.Ordenes.ListChanged -= AlCambiarOrdenes;

        base.Dispose(disposing);
    }
}
