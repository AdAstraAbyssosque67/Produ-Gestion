// VistaProductos.cs  (reemplaza todo el contenido)
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;

namespace Pro_Gest.Presentacion;

public partial class VistaProductos : UserControl
{
    private readonly ServicioProductos _servicio;

    public VistaProductos(ServicioProductos servicio)
    {
        ArgumentNullException.ThrowIfNull(servicio);
        _servicio = servicio;

        InitializeComponent();
        AplicarEstilo();
        ConfigurarGrilla();
        CargarCategorias();
    }

    // Colores y fuentes; el diseñador no los toca, así que no se pierden al guardarlo.
    private void AplicarEstilo()
    {
        BackColor = Tema.Fondo;
        tlpPrincipal.BackColor = Tema.Fondo;

        lblTituloDatos.Font = Tema.FuenteTarjetaTitulo;
        lblTituloDatos.ForeColor = Tema.TextoPrincipal;

        foreach (var etiqueta in new[] { lblNombre, lblCategoria, lblPrecio, lblStock })
            etiqueta.ForeColor = Tema.TextoSecundario;

        EstilizarBoton(btnRegistrar, Tema.Acento, Color.White, Tema.Acento);
        EstilizarBoton(btnEditar, Color.White, Tema.TextoPrincipal, Tema.Borde);
        EstilizarBoton(btnEliminar, Color.White, Tema.TextoPrincipal, Tema.Borde);
    }

    private static void EstilizarBoton(Button boton, Color fondo, Color texto, Color borde)
    {
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 1;
        boton.FlatAppearance.BorderColor = borde;
        boton.BackColor = fondo;
        boton.ForeColor = texto;
        boton.Cursor = Cursors.Hand;
    }

    // Estilo, columnas y enlace de la grilla a la lista observable del servicio.
    private void ConfigurarGrilla()
    {
        // ----- Estilo -----
        dgvProductos.BorderStyle = BorderStyle.None;
        dgvProductos.BackgroundColor = Tema.Tarjeta;
        dgvProductos.EnableHeadersVisualStyles = false;
        dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvProductos.GridColor = Tema.Borde;
        dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvProductos.ColumnHeadersHeight = 38;
        dgvProductos.RowTemplate.Height = 34;

        dgvProductos.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.TextoSecundario,
            Font = Tema.FuenteEncabezadoGrilla,
            SelectionBackColor = Tema.Tarjeta,
            SelectionForeColor = Tema.TextoSecundario,
            Padding = new Padding(6, 0, 0, 0)
        };
        dgvProductos.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.TextoPrincipal,
            SelectionBackColor = Tema.SeleccionGrilla,
            SelectionForeColor = Tema.TextoPrincipal,
            Padding = new Padding(6, 0, 0, 0)
        };

        // ----- Columnas manuales: controlamos encabezados y formato -----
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

    // Llena el combo desde el catálogo único de categorías.
    private void CargarCategorias()
    {
        cmbCategoria.Items.AddRange(CategoriasProducto.Todas.ToArray());
        cmbCategoria.SelectedIndex = -1;   // Sin selección: la categoría es obligatoria.
    }
}