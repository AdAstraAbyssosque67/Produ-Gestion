using System.ComponentModel;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Dialogos;

/// <summary>
/// Cambio de la contraseña del usuario con sesión abierta. Delega las reglas en ServicioAutenticacion.
/// En modo obligatorio (contraseña temporal) avisa que no se puede continuar sin cambiarla.
/// </summary>
[DesignerCategory("Code")]
internal sealed class FormCambiarContrasena : Form
{
    private const int Margen = 28;
    private const int AnchoCampos = 344;

    private readonly ServicioAutenticacion _autenticacion;
    private readonly bool _obligatorio;

    private readonly TextBox _txtActual = FabricaControles.CrearTexto(128);
    private readonly TextBox _txtNueva = FabricaControles.CrearTexto(128);
    private readonly TextBox _txtConfirmacion = FabricaControles.CrearTexto(128);
    private readonly Label _lblError = new();
    private readonly Button _btnGuardar = FabricaControles.CrearBoton("Cambiar contraseña", EstiloBoton.Primario);
    private readonly Button _btnCancelar;

    public FormCambiarContrasena(ServicioAutenticacion autenticacion, bool obligatorio = false)
    {
        ArgumentNullException.ThrowIfNull(autenticacion);

        _autenticacion = autenticacion;
        _obligatorio = obligatorio;
        _btnCancelar = FabricaControles.CrearBoton(obligatorio ? "Salir" : "Cancelar", EstiloBoton.Secundario);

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
        Text = _obligatorio ? "Cambiar contraseña temporal" : "Cambiar contraseña";

        Controls.Add(new Label
        {
            Text = "Cambiar contraseña",
            Font = Tema.FuenteTarjetaTitulo,
            ForeColor = Tema.TextoPrincipal,
            AutoSize = true,
            Location = new Point(Margen, 20)
        });

        int y = 60;

        if (_obligatorio)
        {
            var aviso = new Label
            {
                Text = "Su contraseña es temporal. Por seguridad, debe cambiarla antes de continuar.",
                AutoSize = false,
                ForeColor = Tema.TextoSecundario
            };
            aviso.SetBounds(Margen, y, AnchoCampos, 40);
            Controls.Add(aviso);
            y += 48;
        }

        _txtActual.UseSystemPasswordChar = true;
        _txtNueva.UseSystemPasswordChar = true;
        _txtConfirmacion.UseSystemPasswordChar = true;

        y = AgregarCampo(_obligatorio ? "Contraseña temporal" : "Contraseña actual", _txtActual, y);
        y = AgregarCampo($"Nueva contraseña (mínimo {ServicioAutenticacion.LongitudMinimaContrasena} caracteres)", _txtNueva, y);
        y = AgregarCampo("Confirmar nueva contraseña", _txtConfirmacion, y);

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

        var resultado = _autenticacion.CambiarContrasena(_txtActual.Text, _txtNueva.Text, _txtConfirmacion.Text);

        if (resultado.EsValido)
        {
            ControlesExtra.Informar(this, "Contraseña cambiada", "Su contraseña se cambió correctamente.");
            DialogResult = DialogResult.OK;
            return;
        }

        _lblError.Text = string.Join(Environment.NewLine, resultado.Errores);

        // Tras un fallo, las contraseñas se borran para no dejarlas a la vista.
        _txtActual.Clear();
        _txtNueva.Clear();
        _txtConfirmacion.Clear();
        _txtActual.Focus();
    }
}
