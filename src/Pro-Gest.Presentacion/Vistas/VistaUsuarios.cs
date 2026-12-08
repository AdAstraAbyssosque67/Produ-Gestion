using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

// 
// Usuarios y roles (solo administradores). "Registrar" crea una cuenta con el nombre, la contraseña y el rol que
// decida el administrador. Al elegir un usuario de la lista, "Guardar cambios" cambia su rol y, si se escribe una
// contraseña, la restablece. La lista muestra los datos de cada cuenta; las contraseñas nunca se pueden ver
// porque no se guardan: solo se guarda su hash.
// 
[DesignerCategory("Code")]
internal sealed class VistaUsuarios : VistaCrudBase<Usuario>
{
    private readonly ServicioUsuarios _usuarios;

    private readonly TextBox _txtUsuario = FabricaControles.CrearTexto(ReglasCredenciales.LongitudMaximaUsuario);
    private readonly TextBox _txtContrasena = FabricaControles.CrearTexto(128);
    private readonly TextBox _txtConfirmacion = FabricaControles.CrearTexto(128);
    private readonly ComboBox _cmbRol = FabricaControles.CrearCombo();

    public VistaUsuarios(ServicioUsuarios usuarios)
    {
        ArgumentNullException.ThrowIfNull(usuarios);
        _usuarios = usuarios;

        _txtContrasena.UseSystemPasswordChar = true;
        _txtConfirmacion.UseSystemPasswordChar = true;
        foreach (var rol in Enum.GetValues<RolUsuario>())
            _cmbRol.Items.Add(rol);
        _cmbRol.SelectedItem = RolUsuario.Usuario;

        Inicializar();
    }

    protected override string TituloFormulario => "Datos del usuario (al editar: rol y, si lo escribe, nueva contraseña)";

    protected override BindingList<Usuario> Origen => _usuarios.Usuarios;

    protected override void ConstruirCampos(CamposFormulario campos)
    {
        campos.Agregar("Nombre de usuario", _txtUsuario);
        campos.Agregar("Rol", _cmbRol);
        campos.Agregar("Contraseña (al crear, o para restablecerla)", _txtContrasena);
        campos.Agregar("Confirmar contraseña", _txtConfirmacion);
    }

    protected override void ConfigurarColumnas(DataGridView grilla)
    {
        var creado = FabricaControles.Columna("Creado", nameof(Usuario.CreatedAt), 18, "dd/MM/yyyy HH:mm");

        var ultimoAcceso = FabricaControles.Columna("Último acceso", nameof(Usuario.LastLoginAt), 18, "dd/MM/yyyy HH:mm");
        ultimoAcceso.DefaultCellStyle.NullValue = "Nunca";

        var contrasenaCambiada = FabricaControles.Columna(
            "Contraseña cambiada", nameof(Usuario.PasswordChangedAt), 20, "dd/MM/yyyy HH:mm");
        contrasenaCambiada.DefaultCellStyle.NullValue = "Nunca";

        grilla.Columns.AddRange(
            FabricaControles.Columna("ID", nameof(Usuario.Id), 6),
            FabricaControles.Columna("Usuario", nameof(Usuario.UserName), 20),
            FabricaControles.Columna("Rol", nameof(Usuario.Role), 16),
            creado,
            ultimoAcceso,
            contrasenaCambiada);
    }

    protected override void CargarEnFormulario(Usuario usuario)
    {
        _txtUsuario.Text = usuario.UserName;
        _cmbRol.SelectedItem = usuario.Role;
        _txtContrasena.Clear();
        _txtConfirmacion.Clear();
    }

    protected override void LimpiarFormulario()
    {
        _txtUsuario.Clear();
        _cmbRol.SelectedItem = RolUsuario.Usuario;
        _txtContrasena.Clear();
        _txtConfirmacion.Clear();
    }

    protected override ResultadoValidacion Registrar() =>
        _usuarios.Crear(_txtUsuario.Text, _txtContrasena.Text, _txtConfirmacion.Text, LeerRol());

    protected override ResultadoValidacion Actualizar(Usuario seleccionado)
    {
        // Primero la contraseña (si se escribió una): si es inválida, no se cambia nada.
        bool restablecer = !string.IsNullOrEmpty(_txtContrasena.Text) || !string.IsNullOrEmpty(_txtConfirmacion.Text);

        if (restablecer)
        {
            var clave = _usuarios.RestablecerContrasena(seleccionado.Id, _txtContrasena.Text, _txtConfirmacion.Text);
            if (!clave.EsValido)
                return clave;
        }

        return _usuarios.CambiarRol(seleccionado.Id, LeerRol());
    }

    protected override ResultadoValidacion Eliminar(Usuario seleccionado) =>
        _usuarios.Eliminar(seleccionado.Id);

    protected override string Describir(Usuario usuario) => $"el usuario '{usuario.UserName}'";

    private RolUsuario LeerRol() => _cmbRol.SelectedItem is RolUsuario rol ? rol : RolUsuario.Usuario;
}
