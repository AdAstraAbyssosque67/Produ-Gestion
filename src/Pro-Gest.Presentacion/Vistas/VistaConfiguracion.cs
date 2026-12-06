using System.ComponentModel;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>Ajustes de la aplicación: nombre del negocio y umbral de stock bajo.</summary>
[DesignerCategory("Code")]
internal sealed class VistaConfiguracion : UserControl
{
    private readonly ServicioConfiguracion _configuracion;

    private readonly TextBox _txtNegocio = FabricaControles.CrearTexto(ServicioConfiguracion.LongitudMaximaNombre);
    private readonly NumericUpDown _nudUmbral = FabricaControles.CrearNumero(0, ServicioConfiguracion.UmbralMaximo);
    private readonly Button _btnGuardar = FabricaControles.CrearBoton("Guardar configuración", EstiloBoton.Primario);

    public VistaConfiguracion(ServicioConfiguracion configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);
        _configuracion = configuracion;

        ConstruirInterfaz();
        CargarValores();
    }

    private void ConstruirInterfaz()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        var titulo = new Label
        {
            Text = "Configuración general",
            Font = Tema.FuenteTarjetaTitulo,
            ForeColor = Tema.TextoPrincipal,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var campos = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        campos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        campos.Controls.Add(FabricaControles.CrearCampo("Nombre del negocio", _txtNegocio), 0, 0);
        campos.Controls.Add(FabricaControles.CrearCampo("Umbral de stock bajo (unidades)", _nudUmbral), 1, 0);

        var ayuda = new Label
        {
            Text = "El umbral se usa en el panel de ventas y en el reporte de productos con poco stock: " +
                   "un producto con ese stock o menos se considera con poco stock.",
            Dock = DockStyle.Fill,
            ForeColor = Tema.TextoSecundario
        };

        _btnGuardar.Width = 190;
        _btnGuardar.Click += AlGuardar;
        var celdaBoton = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        _btnGuardar.Location = new Point(0, 6);
        celdaBoton.Controls.Add(_btnGuardar);

        var interior = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Margin = new Padding(0)
        };
        interior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        interior.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        interior.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        interior.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        interior.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        interior.Controls.Add(titulo, 0, 0);
        interior.Controls.Add(campos, 0, 1);
        interior.Controls.Add(ayuda, 0, 2);
        interior.Controls.Add(celdaBoton, 0, 3);

        var tarjeta = new PanelTarjeta { Dock = DockStyle.Top, Height = 28 + 32 + 62 + 44 + 48 + 8 };
        tarjeta.Controls.Add(interior);

        Controls.Add(tarjeta);
        ResumeLayout(true);
    }

    private void CargarValores()
    {
        _txtNegocio.Text = _configuracion.NombreNegocio;
        _nudUmbral.Value = Math.Clamp(_configuracion.UmbralStockBajo, _nudUmbral.Minimum, _nudUmbral.Maximum);
    }

    private void AlGuardar(object? sender, EventArgs e)
    {
        var resultado = _configuracion.Guardar(_txtNegocio.Text, (int)_nudUmbral.Value);

        if (!resultado.EsValido)
        {
            Mensajes.MostrarErrores(this, "No se pudo guardar la configuración", resultado.Errores);
            return;
        }

        CargarValores();   // Muestra el nombre ya sin espacios sobrantes.
        ControlesExtra.Informar(this, "Configuración guardada", "Los cambios se aplicaron.");
    }
}
