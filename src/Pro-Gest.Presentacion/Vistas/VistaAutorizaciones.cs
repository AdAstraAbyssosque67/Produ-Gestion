using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>
/// Solicitudes de anulación de órdenes. Todos las ven; solo un administrador
/// puede aprobarlas (la orden se anula) o rechazarlas.
/// </summary>
[DesignerCategory("Code")]
internal sealed class VistaAutorizaciones : UserControl
{
    private readonly ContenedorServicios _servicios;
    private readonly bool _esAdministrador;

    private readonly DataGridView _grilla = new();
    private readonly Button _btnAprobar = FabricaControles.CrearBoton("Aprobar", EstiloBoton.Primario);
    private readonly Button _btnRechazar = FabricaControles.CrearBoton("Rechazar", EstiloBoton.Peligro);

    private int? _solicitudSeleccionadaId;

    public VistaAutorizaciones(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);

        _servicios = servicios;
        _esAdministrador = servicios.Sesion.EsAdministrador;

        ConstruirInterfaz();
        Refrescar();

        _servicios.Autorizaciones.Solicitudes.ListChanged += AlCambiarSolicitudes;
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        _btnAprobar.Enabled = false;
        _btnAprobar.Click += AlAprobar;
        _btnRechazar.Enabled = false;
        _btnRechazar.Click += AlRechazar;

        var barra = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };
        _btnAprobar.Margin = new Padding(0, 4, 10, 0);
        _btnRechazar.Margin = new Padding(0, 4, 10, 0);
        barra.Controls.Add(_btnAprobar);
        barra.Controls.Add(_btnRechazar);

        if (!_esAdministrador)
        {
            barra.Controls.Add(new Label
            {
                Text = "Solo un administrador puede aprobar o rechazar solicitudes.",
                AutoSize = true,
                ForeColor = Tema.TextoSecundario,
                Margin = new Padding(10, 12, 0, 0)
            });
        }

        FabricaControles.EstilizarGrilla(_grilla);
        _grilla.Dock = DockStyle.Fill;
        _grilla.Columns.AddRange(
            FabricaControles.Columna("N°", nameof(SolicitudAnulacion.Id), 6),
            FabricaControles.Columna("Orden", nameof(SolicitudAnulacion.OrderId), 8),
            FabricaControles.Columna("Solicitada por", nameof(SolicitudAnulacion.RequestedBy), 14),
            FabricaControles.Columna("Fecha", nameof(SolicitudAnulacion.RequestedAt), 16, "dd/MM/yyyy HH:mm"),
            FabricaControles.Columna("Motivo", nameof(SolicitudAnulacion.Reason), 28),
            FabricaControles.Columna("Estado", nameof(SolicitudAnulacion.Status), 11),
            FabricaControles.Columna("Resuelta por", nameof(SolicitudAnulacion.ResolvedBy), 14));
        _grilla.SelectionChanged += (_, _) => ActualizarBotones();

        var tarjeta = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjeta.Controls.Add(_grilla);

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Tema.Fondo,
            Margin = new Padding(0)
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        raiz.Controls.Add(barra, 0, 0);
        raiz.Controls.Add(tarjeta, 0, 1);

        Controls.Add(raiz);
        ResumeLayout(true);
    }

    private void Refrescar()
    {
        int? recordar = _solicitudSeleccionadaId;

        // Las solicitudes más recientes aparecen primero.
        _grilla.DataSource = new BindingList<SolicitudAnulacion>(
            _servicios.Autorizaciones.Solicitudes.OrderByDescending(s => s.Id).ToList());
        _grilla.ClearSelection();

        if (recordar is not null)
        {
            foreach (DataGridViewRow fila in _grilla.Rows)
            {
                if (fila.DataBoundItem is SolicitudAnulacion solicitud && solicitud.Id == recordar)
                {
                    fila.Selected = true;
                    break;
                }
            }
        }

        ActualizarBotones();
    }

    private SolicitudAnulacion? Seleccionada() =>
        _grilla.SelectedRows.Count > 0
            ? _grilla.SelectedRows[0].DataBoundItem as SolicitudAnulacion
            : null;

    private void ActualizarBotones()
    {
        var solicitud = Seleccionada();
        _solicitudSeleccionadaId = solicitud?.Id;

        bool puedeResolver = _esAdministrador
            && solicitud is not null
            && solicitud.Status == EstadoSolicitud.Pendiente;

        _btnAprobar.Enabled = puedeResolver;
        _btnRechazar.Enabled = puedeResolver;
    }

    private void AlCambiarSolicitudes(object? sender, ListChangedEventArgs e) => Refrescar();

    private void AlAprobar(object? sender, EventArgs e)
    {
        var solicitud = Seleccionada();
        if (solicitud is null)
            return;

        bool confirmado = Mensajes.Confirmar(
            this, "Aprobar solicitud",
            $"¿Aprobar la anulación de la orden {solicitud.OrderId}? La orden se anulará y se devolverá su stock.");
        if (!confirmado)
            return;

        MostrarSiHayErrores(_servicios.Autorizaciones.Aprobar(solicitud.Id), "No se pudo aprobar la solicitud");
    }

    private void AlRechazar(object? sender, EventArgs e)
    {
        var solicitud = Seleccionada();
        if (solicitud is null)
            return;

        bool confirmado = Mensajes.Confirmar(
            this, "Rechazar solicitud", $"¿Rechazar la anulación de la orden {solicitud.OrderId}?");
        if (!confirmado)
            return;

        MostrarSiHayErrores(_servicios.Autorizaciones.Rechazar(solicitud.Id), "No se pudo rechazar la solicitud");
    }

    private void MostrarSiHayErrores(ResultadoValidacion resultado, string titulo)
    {
        if (!resultado.EsValido)
            Mensajes.MostrarErrores(this, titulo, resultado.Errores);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _servicios.Autorizaciones.Solicitudes.ListChanged -= AlCambiarSolicitudes;

        base.Dispose(disposing);
    }
}
