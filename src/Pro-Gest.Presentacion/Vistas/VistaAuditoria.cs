using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>
/// Historial de auditoría: solo lectura, con filtro por acción y búsqueda de texto.
/// Los registros más recientes aparecen primero.
/// </summary>
[DesignerCategory("Code")]
internal sealed class VistaAuditoria : UserControl
{
    private const string TextoTodas = "Todas las acciones";

    private readonly ServicioAuditoria _auditoria;
    private readonly DataGridView _grilla = new();
    private readonly ComboBox _cmbAccion = FabricaControles.CrearCombo();
    private readonly TextBox _txtBuscar = FabricaControles.CrearTexto();
    private readonly Label _lblTotal = new();

    public VistaAuditoria(ServicioAuditoria auditoria)
    {
        ArgumentNullException.ThrowIfNull(auditoria);
        _auditoria = auditoria;

        ConstruirInterfaz();
        AplicarFiltro();

        // La vista se actualiza sola cuando se registra una acción nueva.
        _auditoria.Registros.ListChanged += AlCambiarRegistros;
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        _cmbAccion.Items.Add(TextoTodas);
        foreach (var accion in Enum.GetValues<AccionAuditoria>())
            _cmbAccion.Items.Add(accion);
        _cmbAccion.SelectedIndex = 0;

        _lblTotal.Dock = DockStyle.Fill;
        _lblTotal.TextAlign = ContentAlignment.MiddleRight;
        _lblTotal.ForeColor = Tema.TextoSecundario;

        var filtros = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0)
        };
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filtros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtros.Controls.Add(FabricaControles.CrearCampo("Acción", _cmbAccion), 0, 0);
        filtros.Controls.Add(FabricaControles.CrearCampo("Buscar por usuario, entidad o detalle", _txtBuscar), 1, 0);
        filtros.Controls.Add(_lblTotal, 2, 0);

        var tarjetaFiltros = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaFiltros.Controls.Add(filtros);

        _grilla.Dock = DockStyle.Fill;
        FabricaControles.EstilizarGrilla(_grilla);
        _grilla.Columns.AddRange(
            FabricaControles.Columna("Fecha y hora", nameof(RegistroAuditoria.Timestamp), 18, "dd/MM/yyyy HH:mm:ss"),
            FabricaControles.Columna("Usuario", nameof(RegistroAuditoria.UserName), 12),
            FabricaControles.Columna("Acción", nameof(RegistroAuditoria.Action), 14),
            FabricaControles.Columna("Entidad", nameof(RegistroAuditoria.Entity), 11),
            FabricaControles.Columna("ID", nameof(RegistroAuditoria.EntityId), 6),
            FabricaControles.Columna("Detalle", nameof(RegistroAuditoria.Detail), 40));

        var tarjetaGrilla = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaGrilla.Controls.Add(_grilla);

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
        raiz.Controls.Add(tarjetaGrilla, 0, 2);

        Controls.Add(raiz);

        _cmbAccion.SelectedIndexChanged += (_, _) => AplicarFiltro();
        _txtBuscar.TextChanged += (_, _) => AplicarFiltro();

        ResumeLayout(true);
    }

    private void AplicarFiltro()
    {
        AccionAuditoria? accion = _cmbAccion.SelectedItem is AccionAuditoria seleccionada ? seleccionada : null;
        string texto = _txtBuscar.Text.Trim();

        var filtrados = _auditoria.Registros
            .Where(r => accion is null || r.Action == accion)
            .Where(r => texto.Length == 0 || Contiene(r, texto))
            .OrderByDescending(r => r.Id)
            .ToList();

        _grilla.DataSource = new BindingList<RegistroAuditoria>(filtrados);
        _lblTotal.Text = $"{filtrados.Count} de {_auditoria.Registros.Count} registros";
    }

    private static bool Contiene(RegistroAuditoria registro, string texto) =>
        registro.UserName.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || registro.Entity.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || registro.Detail.Contains(texto, StringComparison.OrdinalIgnoreCase);

    private void AlCambiarRegistros(object? sender, ListChangedEventArgs e) => AplicarFiltro();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _auditoria.Registros.ListChanged -= AlCambiarRegistros;

        base.Dispose(disposing);
    }
}
