// src/Pro-Gest.Presentacion/FormProductos.Designer.cs
namespace Pro_Gest.Presentacion;

partial class FormProductos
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
        grpDatos = new GroupBox();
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
        dgvProductos = new DataGridView();
        grpDatos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblNombre);
        grpDatos.Controls.Add(txtNombre);
        grpDatos.Controls.Add(lblCategoria);
        grpDatos.Controls.Add(cmbCategoria);
        grpDatos.Controls.Add(lblPrecio);
        grpDatos.Controls.Add(nudPrecio);
        grpDatos.Controls.Add(lblStock);
        grpDatos.Controls.Add(nudStock);
        grpDatos.Controls.Add(btnRegistrar);
        grpDatos.Controls.Add(btnEditar);
        grpDatos.Controls.Add(btnEliminar);
        grpDatos.Dock = DockStyle.Top;
        grpDatos.Location = new Point(11, 13);
        grpDatos.Margin = new Padding(3, 4, 3, 4);
        grpDatos.Name = "grpDatos";
        grpDatos.Padding = new Padding(3, 4, 3, 4);
        grpDatos.Size = new Size(892, 200);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos del producto";
        // 
        // lblNombre
        // 
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(17, 44);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(67, 20);
        lblNombre.TabIndex = 0;
        lblNombre.Text = "Nombre:";
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(103, 40);
        txtNombre.Margin = new Padding(3, 4, 3, 4);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(285, 27);
        txtNombre.TabIndex = 0;
        // 
        // lblCategoria
        // 
        lblCategoria.AutoSize = true;
        lblCategoria.Location = new Point(423, 44);
        lblCategoria.Name = "lblCategoria";
        lblCategoria.Size = new Size(77, 20);
        lblCategoria.TabIndex = 1;
        lblCategoria.Text = "Categoría:";
        // 
        // cmbCategoria
        // 
        cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoria.Location = new Point(514, 40);
        cmbCategoria.Margin = new Padding(3, 4, 3, 4);
        cmbCategoria.Name = "cmbCategoria";
        cmbCategoria.Size = new Size(228, 28);
        cmbCategoria.TabIndex = 1;
        // 
        // lblPrecio
        // 
        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(17, 97);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(53, 20);
        lblPrecio.TabIndex = 2;
        lblPrecio.Text = "Precio:";
        // 
        // nudPrecio
        // 
        nudPrecio.DecimalPlaces = 2;
        nudPrecio.Location = new Point(103, 93);
        nudPrecio.Margin = new Padding(3, 4, 3, 4);
        nudPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudPrecio.Name = "nudPrecio";
        nudPrecio.Size = new Size(137, 27);
        nudPrecio.TabIndex = 2;
        nudPrecio.TextAlign = HorizontalAlignment.Right;
        // 
        // lblStock
        // 
        lblStock.AutoSize = true;
        lblStock.Location = new Point(423, 97);
        lblStock.Name = "lblStock";
        lblStock.Size = new Size(48, 20);
        lblStock.TabIndex = 3;
        lblStock.Text = "Stock:";
        // 
        // nudStock
        // 
        nudStock.Location = new Point(514, 93);
        nudStock.Margin = new Padding(3, 4, 3, 4);
        nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudStock.Name = "nudStock";
        nudStock.Size = new Size(137, 27);
        nudStock.TabIndex = 3;
        nudStock.TextAlign = HorizontalAlignment.Right;
        // 
        // btnRegistrar
        // 
        btnRegistrar.Enabled = false;
        btnRegistrar.Location = new Point(17, 144);
        btnRegistrar.Margin = new Padding(3, 4, 3, 4);
        btnRegistrar.Name = "btnRegistrar";
        btnRegistrar.Size = new Size(114, 43);
        btnRegistrar.TabIndex = 4;
        btnRegistrar.Text = "Registrar";
        btnRegistrar.UseVisualStyleBackColor = true;
        // 
        // btnEditar
        // 
        btnEditar.Enabled = false;
        btnEditar.Location = new Point(143, 144);
        btnEditar.Margin = new Padding(3, 4, 3, 4);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(114, 43);
        btnEditar.TabIndex = 5;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = true;
        // 
        // btnEliminar
        // 
        btnEliminar.Enabled = false;
        btnEliminar.Location = new Point(269, 144);
        btnEliminar.Margin = new Padding(3, 4, 3, 4);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(114, 43);
        btnEliminar.TabIndex = 6;
        btnEliminar.Text = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        // 
        // dgvProductos
        // 
        dgvProductos.AllowUserToAddRows = false;
        dgvProductos.AllowUserToDeleteRows = false;
        dgvProductos.AllowUserToResizeRows = false;
        dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProductos.ColumnHeadersHeight = 29;
        dgvProductos.Dock = DockStyle.Fill;
        dgvProductos.Location = new Point(11, 213);
        dgvProductos.Margin = new Padding(3, 4, 3, 4);
        dgvProductos.MultiSelect = false;
        dgvProductos.Name = "dgvProductos";
        dgvProductos.ReadOnly = true;
        dgvProductos.RowHeadersVisible = false;
        dgvProductos.RowHeadersWidth = 51;
        dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProductos.Size = new Size(892, 467);
        dgvProductos.TabIndex = 1;
        // 
        // FormProductos
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(914, 693);
        Controls.Add(dgvProductos);
        Controls.Add(grpDatos);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(930, 518);
        Name = "FormProductos";
        Padding = new Padding(11, 13, 11, 13);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestión de productos";
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
        ResumeLayout(false);
    }

    private GroupBox grpDatos;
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
    private DataGridView dgvProductos;
}