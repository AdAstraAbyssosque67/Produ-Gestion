using System.ComponentModel;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Dialogos;

// 
// Cambio del nombre de usuario de quien tiene la sesión abierta. Pide la contraseña actual
// para confirmar que es el dueño de la cuenta. Las reglas las aplica ServicioAutenticacion.
// 
[DesignerCategory("Code")]
internal sealed class FormCambiarNombreUsuario : Form
{
    private const int Margen = 28;
    private const int AnchoCampos = 344;

    private readonly ServicioAutenticacion _autenticacion;
    private readonly string _nombreActual;

    private readonly TextBox _txtNombre = FabricaControles.CrearTexto(ReglasCredenciales.LongitudMaximaUsuario);
    private readonly TextBox _txtContrasena = FabricaControles.CrearTexto(128);
    private readonly Label _lblError = new();
    private readonly Button _btnGuardar = FabricaControles.CrearBoton("Cambiar nombre", EstiloBoton.Primario);
    private readonly Button _btnCancelar = FabricaControles.CrearBoton("Cancelar", EstiloBoton.Secundario);

    public FormCambiarNombreUsuario(ServicioAutenticacion autenticacion, string nombreActual)
    {
        ArgumentNullException.ThrowIfNull(autenticacion);
        ArgumentNullException.ThrowIfNull(nombreActual);

        _autenticacion = autenticacion;
        _nombreActual = nombreActual;

        ConstruirInterfaz();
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
        Text = "Cambiar nombre de usuario";

        Controls.Add(new Label
        {
            Text = "Cambiar nombre de usuario",
            Font = Tema.FuenteTarjetaTitulo,
            ForeColor = Tema.TextoPrincipal,
            AutoSize = true,
            Location = new Point(Margen, 20)
        });

        _txtNombre.Text = _nombreActual;
        _txtContrasena.UseSystemPasswordChar = true;

        int y = 60;
        y = AgregarCampo("Nuevo nombre de usuario", _txtNombre, y);
        y = AgregarCampo("Contraseña actual (para confirmar)", _txtContrasena, y);

        _lblError.AutoSize = false;
        _lblError.ForeColor = Color.FromArgb(192, 57, 43);
        _lblError.SetBounds(Margen, y, AnchoCampos, 52);
        Controls.Add(_lblError);

        _btnGuardar.SetBounds(Margen, y + 60, 200, 36);
        _btnGuardar.Click += AlGuardar;
        Controls.Add(_btnGuardar);

        _btnCancelar.DialogResult = DialogResult.Cancel;
        _btnCancelar.SetBounds(Margen + 210, y + 60, 134, 36);
        Controls.Add(_btnCancelar);

        AcceptButton = _btnGuardar;
        CancelButton = _btnCancelar;

        ClientSize = new Size(Margen * 2 + AnchoCampos, y + 60 + 36 + Margen);

        ResumeLayout(false);
    }

    private int AgregarCampo(string etiqueta, TextBox caja, int y)
    {
        var rotulo = FabricaControles.CrearEtiqueta(etiqueta);
        rotulo.Location = new Point(Margen, y);

        caja.SetBounds(Margen, y + 22, AnchoCampos, 23);

        Controls.Add(rotulo);
        Controls.Add(caja);

        return y + 62;
    }

    private void AlGuardar(object? sender, EventArgs e)
    {
        _lblError.Text = string.Empty;

        var resultado = _autenticacion.CambiarNombreUsuario(_txtNombre.Text, _txtContrasena.Text);

        if (resultado.EsValido)
        {
            ControlesExtra.Informar(this, "Nombre cambiado", "Su nombre de usuario se cambió correctamente.");
            DialogResult = DialogResult.OK;
            return;
        }

        _lblError.Text = string.Join(Environment.NewLine, resultado.Errores);
        _txtContrasena.Clear();
        _txtContrasena.Focus();
    }
}
