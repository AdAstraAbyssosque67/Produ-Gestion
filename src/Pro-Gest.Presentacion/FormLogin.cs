using System.ComponentModel;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion;

// 
// Pantalla de inicio de sesión: solo sirve para entrar. Las cuentas las crea un administrador
// desde "Usuarios y roles". No contiene lógica de seguridad: delega todo en ServicioAutenticacion.
// 
[DesignerCategory("Code")]
internal sealed class FormLogin : Form
{
    private const int Margen = 32;
    private const int AnchoCampos = 356;

    private readonly ContenedorServicios _servicios;

    private readonly TextBox _txtUsuario = FabricaControles.CrearTexto(30);
    private readonly TextBox _txtContrasena = FabricaControles.CrearTexto(128);
    private readonly Label _lblError = new();
    private readonly Button _btnEntrar = FabricaControles.CrearBoton("Iniciar sesión", EstiloBoton.Primario);

    public FormLogin(ContenedorServicios servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);
        _servicios = servicios;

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
        Text = "Iniciar sesión";

        // ----- Cabecera oscura, igual que el menú lateral -----
        var cabecera = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Tema.Menu };

        var logo = new LogoMarca { Location = new Point(Margen, 28), Size = new Size(40, 40) };
        logo.Nombre = _servicios.Configuracion.NombreNegocio;
        cabecera.Controls.Add(logo);

        cabecera.Controls.Add(new Label
        {
            Text = _servicios.Configuracion.NombreNegocio,
            Font = Tema.FuenteMarca,
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(Margen + 52, 22)
        });
        cabecera.Controls.Add(new Label
        {
            Text = "Ingrese sus credenciales para continuar.",
            ForeColor = Tema.TextoMenu,
            AutoSize = true,
            Location = new Point(Margen + 52, 56)
        });
        Controls.Add(cabecera);

        // ----- Campos -----
        _txtContrasena.UseSystemPasswordChar = true;

        int y = 116;
        y = AgregarCampo("Usuario", _txtUsuario, y);
        y = AgregarCampo("Contraseña", _txtContrasena, y);

        _lblError.AutoSize = false;
        _lblError.ForeColor = Color.FromArgb(192, 57, 43);
        _lblError.SetBounds(Margen, y, AnchoCampos, 40);
        Controls.Add(_lblError);

        _btnEntrar.SetBounds(Margen, y + 48, AnchoCampos, 40);
        _btnEntrar.Click += AlPresionarEntrar;
        Controls.Add(_btnEntrar);

        var ayuda = new Label
        {
            Text = "¿No tiene cuenta? Solicítela a un administrador.",
            ForeColor = Tema.TextoSecundario,
            AutoSize = true,
            Location = new Point(Margen, y + 48 + 40 + 14)
        };
        Controls.Add(ayuda);

        // Enter equivale a pulsar el botón principal.
        AcceptButton = _btnEntrar;

        ClientSize = new Size(Margen * 2 + AnchoCampos, y + 48 + 40 + 14 + 20 + Margen);

        ResumeLayout(false);
    }

    // Coloca una etiqueta con su caja de texto y devuelve la posición vertical del siguiente campo.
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
            resultado = _servicios.Autenticacion.IniciarSesion(_txtUsuario.Text, _txtContrasena.Text);
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        if (!resultado.EsValido)
        {
            _lblError.Text = string.Join(Environment.NewLine, resultado.Errores);

            // Tras un fallo, la contraseña se borra para no dejarla a la vista.
            _txtContrasena.Clear();
            _txtContrasena.Focus();
            return;
        }

        DialogResult = DialogResult.OK;   // Cierra el formulario y avisa que se entró.
    }
}
