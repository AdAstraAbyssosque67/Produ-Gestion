using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>Registrar, editar, eliminar y listar clientes.</summary>
[DesignerCategory("Code")]
internal sealed class VistaClientes : VistaCrudBase<Cliente>
{
    private readonly ServicioClientes _clientes;

    private readonly TextBox _txtNombre = FabricaControles.CrearTexto(100);
    private readonly TextBox _txtDocumento = FabricaControles.CrearTexto(30);
    private readonly TextBox _txtTelefono = FabricaControles.CrearTexto(30);
    private readonly TextBox _txtCorreo = FabricaControles.CrearTexto(100);

    public VistaClientes(ServicioClientes clientes)
    {
        ArgumentNullException.ThrowIfNull(clientes);
        _clientes = clientes;

        Inicializar();
    }

    protected override string TituloFormulario => "Datos del cliente";

    protected override BindingList<Cliente> Origen => _clientes.Clientes;

    protected override void ConstruirCampos(CamposFormulario campos)
    {
        campos.Agregar("Nombre", _txtNombre);
        campos.Agregar("Documento de identificación", _txtDocumento);
        campos.Agregar("Teléfono (opcional)", _txtTelefono);
        campos.Agregar("Correo electrónico (opcional)", _txtCorreo);
    }

    protected override void ConfigurarColumnas(DataGridView grilla)
    {
        grilla.Columns.AddRange(
            FabricaControles.Columna("ID", nameof(Cliente.Id), 8),
            FabricaControles.Columna("Nombre", nameof(Cliente.Name), 30),
            FabricaControles.Columna("Documento", nameof(Cliente.Document), 20),
            FabricaControles.Columna("Teléfono", nameof(Cliente.Phone), 17),
            FabricaControles.Columna("Correo", nameof(Cliente.Email), 25));
    }

    protected override void CargarEnFormulario(Cliente cliente)
    {
        _txtNombre.Text = cliente.Name;
        _txtDocumento.Text = cliente.Document;
        _txtTelefono.Text = cliente.Phone;
        _txtCorreo.Text = cliente.Email;
    }

    protected override void LimpiarFormulario()
    {
        _txtNombre.Clear();
        _txtDocumento.Clear();
        _txtTelefono.Clear();
        _txtCorreo.Clear();
    }

    protected override ResultadoValidacion Registrar() => _clientes.Registrar(LeerFormulario());

    protected override ResultadoValidacion Actualizar(Cliente seleccionado)
    {
        var cliente = LeerFormulario();
        cliente.Id = seleccionado.Id;
        return _clientes.Actualizar(cliente);
    }

    protected override ResultadoValidacion Eliminar(Cliente seleccionado) => _clientes.Eliminar(seleccionado.Id);

    protected override string Describir(Cliente cliente) => $"el cliente '{cliente.Name}'";

    private Cliente LeerFormulario() => new()
    {
        Name = _txtNombre.Text,
        Document = _txtDocumento.Text,
        Phone = _txtTelefono.Text,
        Email = _txtCorreo.Text
    };
}
