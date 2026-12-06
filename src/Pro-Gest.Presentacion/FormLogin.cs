using System.ComponentModel;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion;

/// <summary>
/// Pantalla de inicio de sesión. La primera vez (cuando todavía no hay usuarios)
/// pide crear la cuenta de administrador, así no hay contraseñas escritas en el código.
/// No contiene lógica de seguridad: delega todo en ServicioAutenticacion.
/// </summary>
[DesignerCategory("Code")]
internal sealed class FormLogin : Form
{
    private const int Margen = 32;
    private const int AnchoCampos = 356;

    private readonly ServicioAutenticacion _autenticacion;
    private readonly bool _esPrimerUso;

    private readonly TextBox _txtUsuario = FabricaControles.CrearTexto(30);
    private readonly TextBox _txtContrasena = FabricaControles.CrearTexto(128);
    private readonly TextBox _txtConfirmacion = FabricaControles.CrearTexto(128);
    private readonly Label _lblError = new();
    private readonly Button _btnEntrar;

    public FormLogin(ServicioAutenticacion autenticacion)
    {
        ArgumentNullException.ThrowIfNull(autenticacion);

        _autenticacion = autenticacion;
        _esPrimerUso = !autenticacion.HayUsuarios;
        _btnEntrar = FabricaControles.CrearBoton(
            _esPrimerUso ? "Crear administrador y entrar" : "Iniciar sesión", EstiloBoton.Primario);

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
        StartPosition = FormStartPosition.CenterScreen;
        Text = _esPrimerUso ? "Crear administrador" : "Iniciar sesión";

        // ----- Cabecera oscura, igual que el menú lateral -----
        var cabecera = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Tema.Menu };
        cabecera.Controls.Add(new Label
        {
            Text = "Gestión de Productos",
            Font = Tema.FuenteMarca,
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(Margen, 22)
        });
        cabecera.Controls.Add(new Label
        {
            Text = _esPrimerUso
                ? "Primer uso: cree la cuenta de administrador."
                : "Ingrese sus credenciales para continuar.",
            ForeColor = Tema.TextoMenu,
            AutoSize = true,
            Location = new Point(Margen, 58)
        });
        Controls.Add(cabecera);

        // ----- Campos -----
        _txtContrasena.UseSystemPasswordChar = true;
        _txtConfirmacion.UseSystemPasswordChar = true;

        int y = 116;
        y = AgregarCampo("Usuario", _txtUsuario, y);
        y = AgregarCampo("Contraseña", _txtContrasena, y);
        if (_esPrimerUso)
            y = AgregarCampo($"Confirmar contraseña (mínimo {ServicioAutenticacion.LongitudMinimaContrasena} caracteres)", _txtConfirmacion, y);

        // El mensaje de error ocupa más sitio en el primer uso: puede haber varios a la vez.
        int alturaError = _esPrimerUso ? 64 : 36;
        _lblError.AutoSize = false;
        _lblError.ForeColor = Color.FromArgb(192, 57, 43);
        _lblError.SetBounds(Margen, y, AnchoCampos, alturaError);
        Controls.Add(_lblError);

        _btnEntrar.SetBounds(Margen, y + alturaError + 8, AnchoCampos, 40);
        _btnEntrar.Click += AlPresionarEntrar;
        Controls.Add(_btnEntrar);

        // Enter equivale a pulsar el botón principal.
        AcceptButton = _btnEntrar;

        ClientSize = new Size(Margen * 2 + AnchoCampos, y + alturaError + 8 + 40 + Margen);

        ResumeLayout(false);
    }

    /// <summary>Coloca una etiqueta con su caja de texto y devuelve la posición vertical del siguiente campo.</summary>
    private int AgregarCampo(string etiqueta, TextBox caja, int y)
    {
        var rotulo = FabricaControles.CrearEtiqueta(etiqueta);
        rotulo.Location = new Point(Margen, y);

        caja.SetBounds(Margen, y + 22, AnchoCampos, 23);

        Controls.Add(rotulo);
        Controls.Add(caja);

        return y + 62;
    }

    private void AlPresionarEntrar(object? sender, EventArgs e)
    {
        _lblError.Text = string.Empty;

        ResultadoValidacion resultado;
        Cursor = Cursors.WaitCursor;   // Calcular el hash de la contraseña tarda una fracción de segundo.
        try
        {
            resultado = Procesar();
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        if (resultado.EsValido)
        {
            DialogResult = DialogResult.OK;   // Cierra el formulario y avisa que se entró.
            return;
        }

        _lblError.Text = string.Join(Environment.NewLine, resultado.Errores);

        // Tras un fallo, las contraseñas se borran para no dejarlas a la vista.
        _txtContrasena.Clear();
        _txtConfirmacion.Clear();
        _txtContrasena.Focus();
    }

    private ResultadoValidacion Procesar()
    {
        if (_esPrimerUso)
        {
            var creacion = _autenticacion.CrearAdministradorInicial(
                _txtUsuario.Text, _txtContrasena.Text, _txtConfirmacion.Text);

            if (!creacion.EsValido)
                return creacion;
        }

        return _autenticacion.IniciarSesion(_txtUsuario.Text, _txtContrasena.Text);
    }
}
