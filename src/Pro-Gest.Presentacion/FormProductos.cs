// src/Pro-Gest.Presentacion/FormProductos.cs
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;

namespace Pro_Gest.Presentacion;

public partial class FormProductos : Form
{
    private readonly ServicioProductos _servicio;

    public FormProductos(ServicioProductos servicio)
    {
        ArgumentNullException.ThrowIfNull(servicio);
        _servicio = servicio;

        InitializeComponent();
        ConfigurarGrilla();
        CargarCategorias();
    }

    /// <summary>Define las columnas y enlaza la grilla a la lista observable del servicio.</summary>
    private void ConfigurarGrilla()
    {
        // Columnas manuales: controlamos encabezados y formato.
        dgvProductos.AutoGenerateColumns = false;
        dgvProductos.Columns.Clear();

        // nameof evita errores de tipeo: un DataPropertyName mal escrito deja la columna vacía sin avisar.
        dgvProductos.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = nameof(Producto.Id),
                FillWeight = 10
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                DataPropertyName = nameof(Producto.Name),
                FillWeight = 40
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colPrecio",
                HeaderText = "Precio",
                DataPropertyName = nameof(Producto.Price),
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colStock",
                HeaderText = "Stock",
                DataPropertyName = nameof(Producto.Stock),
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colCategoria",
                HeaderText = "Categoría",
                DataPropertyName = nameof(Producto.Category),
                FillWeight = 25
            });

        // Se enlaza la BindingList real (no una copia) para que la grilla se refresque sola.
        dgvProductos.DataSource = _servicio.Productos;
    }

    /// <summary>Llena el combo desde el catálogo único de categorías.</summary>
    private void CargarCategorias()
    {
        cmbCategoria.Items.AddRange(CategoriasProducto.Todas.ToArray());
        cmbCategoria.SelectedIndex = -1;   // Sin selección: la categoría es obligatoria.
    }

    // ---- TEMPORAL FASE 4: solo para verificar el enlace. BORRAR antes de hacer commit. ----
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _servicio.Registrar(new Producto
        {
            Name = "Producto de prueba",
            Price = 10.5m,
            Stock = 3,
            Category = "Hogar"
        });
    }
    // ---- FIN TEMPORAL ----
}