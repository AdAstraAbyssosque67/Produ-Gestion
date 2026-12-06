using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>Registrar, editar, eliminar y listar productos.</summary>
[DesignerCategory("Code")]
internal sealed class VistaProductos : VistaCrudBase<Producto>
{
    private readonly ServicioProductos _productos;
    private readonly ServicioCategorias _categorias;

    private readonly TextBox _txtNombre = FabricaControles.CrearTexto();
    private readonly ComboBox _cmbCategoria = FabricaControles.CrearCombo();
    private readonly NumericUpDown _nudPrecio = FabricaControles.CrearNumero(2);
    private readonly NumericUpDown _nudStock = FabricaControles.CrearNumero(0);

    public VistaProductos(ServicioProductos productos, ServicioCategorias categorias)
    {
        ArgumentNullException.ThrowIfNull(productos);
        ArgumentNullException.ThrowIfNull(categorias);

        _productos = productos;
        _categorias = categorias;

        Inicializar();

        // La lista de categorías del combo sigue a la de la sección Categorías.
        RecargarCategorias();
        _categorias.Categorias.ListChanged += AlCambiarCategorias;
    }

    protected override string TituloFormulario => "Datos del producto";

    protected override BindingList<Producto> Origen => _productos.Productos;

    protected override void ConstruirCampos(CamposFormulario campos)
    {
        campos.Agregar("Nombre", _txtNombre);
        campos.Agregar("Categoría", _cmbCategoria);
        campos.Agregar("Precio", _nudPrecio);
        campos.Agregar("Stock", _nudStock);
    }

    protected override void ConfigurarColumnas(DataGridView grilla)
    {
        // nameof evita errores de tipeo: un DataPropertyName mal escrito deja la columna vacía sin avisar.
        grilla.Columns.AddRange(
            FabricaControles.Columna("ID", nameof(Producto.Id), 10),
            FabricaControles.Columna("Nombre", nameof(Producto.Name), 40),
            FabricaControles.Columna("Precio", nameof(Producto.Price), 20, "N2", alinearDerecha: true),
            FabricaControles.Columna("Stock", nameof(Producto.Stock), 12, alinearDerecha: true),
            FabricaControles.Columna("Categoría", nameof(Producto.Category), 25));
    }

    protected override void CargarEnFormulario(Producto producto)
    {
        _txtNombre.Text = producto.Name;
        _cmbCategoria.SelectedItem = producto.Category;
        _nudPrecio.Value = Math.Clamp(producto.Price, _nudPrecio.Minimum, _nudPrecio.Maximum);
        _nudStock.Value = Math.Clamp(producto.Stock, _nudStock.Minimum, _nudStock.Maximum);
    }

    protected override void LimpiarFormulario()
    {
        _txtNombre.Clear();
        _cmbCategoria.SelectedIndex = -1;   // Sin selección: la categoría es obligatoria.
        _nudPrecio.Value = 0;
        _nudStock.Value = 0;
    }

    protected override ResultadoValidacion Registrar() => _productos.Registrar(LeerFormulario());

    protected override ResultadoValidacion Actualizar(Producto seleccionado)
    {
        var producto = LeerFormulario();
        producto.Id = seleccionado.Id;
        return _productos.Actualizar(producto);
    }

    protected override ResultadoValidacion Eliminar(Producto seleccionado) => _productos.Eliminar(seleccionado.Id);

    protected override string Describir(Producto producto) => $"el producto '{producto.Name}'";

    private Producto LeerFormulario() => new()
    {
        Name = _txtNombre.Text,
        Category = _cmbCategoria.SelectedItem as string ?? string.Empty,
        Price = _nudPrecio.Value,
        Stock = (int)_nudStock.Value
    };

    private void AlCambiarCategorias(object? sender, ListChangedEventArgs e) => RecargarCategorias();

    /// <summary>Vuelve a llenar el combo conservando la categoría elegida, si todavía existe.</summary>
    private void RecargarCategorias()
    {
        string? actual = _cmbCategoria.SelectedItem as string;

        _cmbCategoria.Items.Clear();
        foreach (var categoria in _categorias.Categorias)
            _cmbCategoria.Items.Add(categoria.Name);

        _cmbCategoria.SelectedItem = actual;
    }

    protected override void Dispose(bool disposing)
    {
        // Se deja de escuchar la lista de categorías para no mantener viva esta vista.
        if (disposing)
            _categorias.Categorias.ListChanged -= AlCambiarCategorias;

        base.Dispose(disposing);
    }
}
