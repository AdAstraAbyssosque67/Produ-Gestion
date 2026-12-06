using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Dialogos;

/// <summary>
/// Cuadro para armar una orden de venta: cliente, productos y cantidades.
/// La orden se arma en memoria y recién se guarda al pulsar "Registrar orden":
/// todas las validaciones las hace ServicioOrdenes.
/// </summary>
[DesignerCategory("Code")]
internal sealed class FormNuevaOrden : Form
{
    private readonly ServicioOrdenes _ordenes;
    private readonly ServicioClientes _clientes;
    private readonly ServicioProductos _productos;

    private readonly ComboBox _cmbCliente = FabricaControles.CrearCombo();
    private readonly ComboBox _cmbProducto = FabricaControles.CrearCombo();
    private readonly NumericUpDown _nudCantidad = FabricaControles.CrearNumero(0);
    private readonly DataGridView _grillaLineas = new();
    private readonly BindingList<LineaOrden> _lineas = new();
    private readonly Label _lblTotal = new();
    private readonly Button _btnAgregar = FabricaControles.CrearBoton("Agregar", EstiloBoton.Secundario);
    private readonly Button _btnQuitar = FabricaControles.CrearBoton("Quitar línea", EstiloBoton.Secundario);
    private readonly Button _btnRegistrar = FabricaControles.CrearBoton("Registrar orden", EstiloBoton.Primario);
    private readonly Button _btnCancelar = FabricaControles.CrearBoton("Cancelar", EstiloBoton.Secundario);

    public FormNuevaOrden(ServicioOrdenes ordenes, ServicioClientes clientes, ServicioProductos productos)
    {
        ArgumentNullException.ThrowIfNull(ordenes);
        ArgumentNullException.ThrowIfNull(clientes);
        ArgumentNullException.ThrowIfNull(productos);

        _ordenes = ordenes;
        _clientes = clientes;
        _productos = productos;

        ConstruirInterfaz();
        CargarListas();
        ActualizarTotal();
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Tema.Fondo;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nueva orden de venta";
        ClientSize = new Size(760, 580);

        var titulo = new Label
        {
            Text = "Nueva orden de venta",
            Font = Tema.FuenteTitulo,
            ForeColor = Tema.TextoPrincipal,
            AutoSize = true,
            Location = new Point(24, 16)
        };

        var lblCliente = FabricaControles.CrearEtiqueta("Cliente");
        lblCliente.Location = new Point(24, 68);
        _cmbCliente.SetBounds(24, 90, 340, 23);

        var lblProducto = FabricaControles.CrearEtiqueta("Producto");
        lblProducto.Location = new Point(24, 128);
        _cmbProducto.SetBounds(24, 150, 340, 23);

        var lblCantidad = FabricaControles.CrearEtiqueta("Cantidad");
        lblCantidad.Location = new Point(384, 128);
        _nudCantidad.Minimum = 1;
        _nudCantidad.Value = 1;
        _nudCantidad.SetBounds(384, 150, 100, 23);

        _btnAgregar.SetBounds(504, 144, 130, 34);
        _btnAgregar.Click += AlAgregarLinea;

        FabricaControles.EstilizarGrilla(_grillaLineas);
        _grillaLineas.Columns.AddRange(
            FabricaControles.Columna("Producto", nameof(LineaOrden.ProductName), 45),
            FabricaControles.Columna("Cantidad", nameof(LineaOrden.Quantity), 15, alinearDerecha: true),
            FabricaControles.Columna("Precio", nameof(LineaOrden.UnitPrice), 20, "N2", alinearDerecha: true),
            FabricaControles.Columna("Subtotal", nameof(LineaOrden.Subtotal), 20, "N2", alinearDerecha: true));
        _grillaLineas.DataSource = _lineas;
        _grillaLineas.SetBounds(24, 196, 712, 270);

        _btnQuitar.SetBounds(24, 478, 130, 34);
        _btnQuitar.Click += AlQuitarLinea;

        _lblTotal.Font = Tema.FuenteTarjetaTitulo;
        _lblTotal.ForeColor = Tema.TextoPrincipal;
        _lblTotal.TextAlign = ContentAlignment.MiddleRight;
        _lblTotal.SetBounds(376, 478, 360, 34);

        _btnRegistrar.SetBounds(476, 530, 150, 36);
        _btnRegistrar.Click += AlRegistrar;

        _btnCancelar.DialogResult = DialogResult.Cancel;
        _btnCancelar.SetBounds(636, 530, 100, 36);

        Controls.Add(titulo);
        Controls.Add(lblCliente);
        Controls.Add(_cmbCliente);
        Controls.Add(lblProducto);
        Controls.Add(_cmbProducto);
        Controls.Add(lblCantidad);
        Controls.Add(_nudCantidad);
        Controls.Add(_btnAgregar);
        Controls.Add(_grillaLineas);
        Controls.Add(_btnQuitar);
        Controls.Add(_lblTotal);
        Controls.Add(_btnRegistrar);
        Controls.Add(_btnCancelar);

        CancelButton = _btnCancelar;

        ResumeLayout(false);
    }

    private void CargarListas()
    {
        _cmbCliente.DisplayMember = nameof(Cliente.Name);
        _cmbCliente.DataSource = _clientes.Clientes.ToList();
        _cmbCliente.SelectedIndex = -1;   // Sin selección: el cliente es obligatorio.

        // Solo se ofrecen productos con stock; el texto muestra el stock y el precio.
        _cmbProducto.FormattingEnabled = true;
        _cmbProducto.Format += (_, e) =>
        {
            if (e.ListItem is Producto producto)
                e.Value = $"{producto.Name}  (stock {producto.Stock}, precio {producto.Price:N2})";
        };
        _cmbProducto.DataSource = _productos.Productos.Where(p => p.Stock > 0).ToList();
        _cmbProducto.SelectedIndex = -1;
    }

    private void AlAgregarLinea(object? sender, EventArgs e)
    {
        if (_cmbProducto.SelectedItem is not Producto producto)
        {
            Mensajes.MostrarErrores(this, "Falta el producto", new[] { "Elija un producto." });
            return;
        }

        int cantidad = (int)_nudCantidad.Value;

        // Si el producto ya está en la orden, se suma la cantidad en vez de repetir la línea.
        var existente = _lineas.FirstOrDefault(l => l.ProductId == producto.Id);
        if (existente is not null)
        {
            existente.Quantity += cantidad;
            _lineas.ResetItem(_lineas.IndexOf(existente));
        }
        else
        {
            _lineas.Add(new LineaOrden
            {
                ProductId = producto.Id,
                ProductName = producto.Name,
                Quantity = cantidad,
                UnitPrice = producto.Price
            });
        }

        _cmbProducto.SelectedIndex = -1;
        _nudCantidad.Value = 1;
        ActualizarTotal();
    }

    private void AlQuitarLinea(object? sender, EventArgs e)
    {
        if (_grillaLineas.SelectedRows.Count == 0 ||
            _grillaLineas.SelectedRows[0].DataBoundItem is not LineaOrden linea)
        {
            return;
        }

        _lineas.Remove(linea);
        ActualizarTotal();
    }

    private void AlRegistrar(object? sender, EventArgs e)
    {
        var cliente = _cmbCliente.SelectedItem as Cliente;

        // El servicio valida cliente, líneas y stock, y devuelve todos los errores juntos.
        var resultado = _ordenes.Registrar(cliente?.Id ?? 0, _lineas.ToList());
        if (!resultado.EsValido)
        {
            Mensajes.MostrarErrores(this, "No se pudo registrar la orden", resultado.Errores);
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private void ActualizarTotal()
    {
        _lblTotal.Text = $"Total: {_lineas.Sum(l => l.Subtotal):N2}";
    }
}
