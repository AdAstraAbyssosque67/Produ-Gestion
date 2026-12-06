using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>Registrar, editar, eliminar y listar categorías.</summary>
[DesignerCategory("Code")]
internal sealed class VistaCategorias : VistaCrudBase<Categoria>
{
    private readonly ServicioCategorias _categorias;

    private readonly TextBox _txtNombre = FabricaControles.CrearTexto(ValidadorCategoria.LongitudMaximaNombre);
    private readonly TextBox _txtDescripcion = FabricaControles.CrearTexto(ValidadorCategoria.LongitudMaximaDescripcion);

    public VistaCategorias(ServicioCategorias categorias)
    {
        ArgumentNullException.ThrowIfNull(categorias);
        _categorias = categorias;

        Inicializar();
    }

    protected override string TituloFormulario => "Datos de la categoría";

    protected override BindingList<Categoria> Origen => _categorias.Categorias;

    protected override void ConstruirCampos(CamposFormulario campos)
    {
        campos.Agregar("Nombre", _txtNombre);
        campos.Agregar("Descripción (opcional)", _txtDescripcion);
    }

    protected override void ConfigurarColumnas(DataGridView grilla)
    {
        grilla.Columns.AddRange(
            FabricaControles.Columna("ID", nameof(Categoria.Id), 10),
            FabricaControles.Columna("Nombre", nameof(Categoria.Name), 35),
            FabricaControles.Columna("Descripción", nameof(Categoria.Description), 55));
    }

    protected override void CargarEnFormulario(Categoria categoria)
    {
        _txtNombre.Text = categoria.Name;
        _txtDescripcion.Text = categoria.Description;
    }

    protected override void LimpiarFormulario()
    {
        _txtNombre.Clear();
        _txtDescripcion.Clear();
    }

    protected override ResultadoValidacion Registrar() => _categorias.Registrar(LeerFormulario());

    protected override ResultadoValidacion Actualizar(Categoria seleccionada)
    {
        var categoria = LeerFormulario();
        categoria.Id = seleccionada.Id;
        return _categorias.Actualizar(categoria);
    }

    protected override ResultadoValidacion Eliminar(Categoria seleccionada) => _categorias.Eliminar(seleccionada.Id);

    protected override string Describir(Categoria categoria) => $"la categoría '{categoria.Name}'";

    private Categoria LeerFormulario() => new()
    {
        Name = _txtNombre.Text,
        Description = _txtDescripcion.Text
    };
}
