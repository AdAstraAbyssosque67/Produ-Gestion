// VistaProductos.Designer.cs  (reemplaza todo el contenido)
namespace Pro_Gest.Presentacion;

partial class VistaProductos
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tlpPrincipal = new TableLayoutPanel();
        tarjetaDatos = new PanelTarjeta();
        lblTituloDatos = new Label();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblCategoria = new Label();
        cmbCategoria = new ComboBox();
        lblPrecio = new Label();
        nudPrecio = new NumericUpDown();
        lblStock = new Label();
        nudStock = new NumericUpDown();
        btnRegistrar = new Button();
        btnEditar = new Button();
        btnEliminar = new Button();
        tarjetaGrilla = new PanelTarjeta();
        dgvProductos = new DataGridView();
        tlpPrincipal.SuspendLayout();
        tarjetaDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
        tarjetaGrilla.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
        SuspendLayout();
        //
        // tlpPrincipal: fila 0 = formulario, fila 1 = separación, fila 2 = grilla
        //
        tlpPrincipal.ColumnCount = 1;
        tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPrincipal.Controls.Add(tarjetaDatos, 0, 0);
        tlpPrincipal.Controls.Add(tarjetaGrilla, 0, 2);
        tlpPrincipal.Dock = DockStyle.Fill;
        tlpPrincipal.Location = new Point(0, 0);
        tlpPrincipal.Margin = new Padding(0);
        tlpPrincipal.Name = "tlpPrincipal";
        tlpPrincipal.RowCount = 3;
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpPrincipal.TabIndex = 0;
        //
        // tarjetaDatos
        //
        tarjetaDatos.Controls.Add(lblTituloDatos);
        tarjetaDatos.Controls.Add(lblNombre);
        tarjetaDatos.Controls.Add(txtNombre);
        tarjetaDatos.Controls.Add(lblCategoria);
        tarjetaDatos.Controls.Add(cmbCategoria);
        tarjetaDatos.Controls.Add(lblPrecio);
        tarjetaDatos.Controls.Add(nudPrecio);
        tarjetaDatos.Controls.Add(lblStock);
        tarjetaDatos.Controls.Add(nudStock);
        tarjetaDatos.Controls.Add(btnRegistrar);
        tarjetaDatos.Controls.Add(btnEditar);
        tarjetaDatos.Controls.Add(btnEliminar);
        tarjetaDatos.Dock = DockStyle.Fill;
        tarjetaDatos.Margin = new Padding(0);
        tarjetaDatos.Name = "tarjetaDatos";
        tarjetaDatos.TabIndex = 0;
        //
        // lblTituloDatos
        //
        lblTituloDatos.AutoSize = true;
        lblTituloDatos.Location = new Point(16, 12);
        lblTituloDatos.Name = "lblTituloDatos";
        lblTituloDatos.Text = "Datos del producto";
        //
        // lblNombre / txtNombre
        //
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(16, 53);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre";
        txtNombre.Location = new Point(96, 50);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(260, 23);
        txtNombre.TabIndex = 0;
        //
        // lblCategoria / cmbCategoria
        //
        lblCategoria.AutoSize = true;
        lblCategoria.Location = new Point(390, 53);
        lblCategoria.Name = "lblCategoria";
        lblCategoria.Text = "Categoría";
        cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoria.Location = new Point(470, 50);
        cmbCategoria.Name = "cmbCategoria";
        cmbCategoria.Size = new Size(200, 23);
        cmbCategoria.TabIndex = 1;
        //
        // lblPrecio / nudPrecio
        //
        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(16, 91);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Text = "Precio";
        nudPrecio.DecimalPlaces = 2;
        nudPrecio.Location = new Point(96, 88);
        nudPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudPrecio.Name = "nudPrecio";
        nudPrecio.Size = new Size(120, 23);
        nudPrecio.TabIndex = 2;
        nudPrecio.TextAlign = HorizontalAlignment.Right;
        //
        // lblStock / nudStock
        //
        lblStock.AutoSize = true;
        lblStock.Location = new Point(390, 91);
        lblStock.Name = "lblStock";
        lblStock.Text = "Stock";
        nudStock.Location = new Point(470, 88);
        nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudStock.Name = "nudStock";
        nudStock.Size = new Size(120, 23);
        nudStock.TabIndex = 3;
        nudStock.TextAlign = HorizontalAlignment.Right;
        //
        // Botones (se activan en las fases 5, 6 y 7)
        //
        btnRegistrar.Enabled = false;
        btnRegistrar.Location = new Point(16, 124);
        btnRegistrar.Name = "btnRegistrar";
        btnRegistrar.Size = new Size(110, 34);
        btnRegistrar.TabIndex = 4;
        btnRegistrar.Text = "Registrar";
        btnEditar.Enabled = false;
        btnEditar.Location = new Point(136, 124);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(110, 34);
        btnEditar.TabIndex = 5;
        btnEditar.Text = "Editar";
        btnEliminar.Enabled = false;
        btnEliminar.Location = new Point(256, 124);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(110, 34);
        btnEliminar.TabIndex = 6;
        btnEliminar.Text = "Eliminar";
        //
        // tarjetaGrilla
        //
        tarjetaGrilla.Controls.Add(dgvProductos);
        tarjetaGrilla.Dock = DockStyle.Fill;
        tarjetaGrilla.Margin = new Padding(0);
        tarjetaGrilla.Name = "tarjetaGrilla";
        tarjetaGrilla.TabIndex = 1;
        //
        // dgvProductos
        //
        dgvProductos.AllowUserToAddRows = false;
        dgvProductos.AllowUserToDeleteRows = false;
        dgvProductos.AllowUserToResizeRows = false;
        dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProductos.Dock = DockStyle.Fill;
        dgvProductos.MultiSelect = false;
        dgvProductos.Name = "dgvProductos";
        dgvProductos.ReadOnly = true;
        dgvProductos.RowHeadersVisible = false;
        dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProductos.TabIndex = 0;
        //
        // VistaProductos
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(tlpPrincipal);
        Name = "VistaProductos";
        Size = new Size(860, 560);
        tlpPrincipal.ResumeLayout(false);
        tarjetaDatos.ResumeLayout(false);
        tarjetaDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
        tarjetaGrilla.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
        ResumeLayout(false);
    }

    private TableLayoutPanel tlpPrincipal;
    private PanelTarjeta tarjetaDatos;
    private Label lblTituloDatos;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblCategoria;
    private ComboBox cmbCategoria;
    private Label lblPrecio;
    private NumericUpDown nudPrecio;
    private Label lblStock;
    private NumericUpDown nudStock;
    private Button btnRegistrar;
    private Button btnEditar;
    private Button btnEliminar;
    private PanelTarjeta tarjetaGrilla;
    private DataGridView dgvProductos;
}