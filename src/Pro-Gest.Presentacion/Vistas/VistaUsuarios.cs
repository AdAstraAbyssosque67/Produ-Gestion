using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>
/// Usuarios y roles. "Registrar" crea un usuario; al elegir uno de la lista, "Guardar cambios"
/// solo cambia su rol (las contraseñas no se editan aquí).
/// </summary>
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

    protected override string TituloFormulario => "Datos del usuario (al editar solo cambia el rol)";

    protected override BindingList<Usuario> Origen => _usuarios.Usuarios;

    protected override void ConstruirCampos(CamposFormulario campos)
    {
        campos.Agregar("Nombre de usuario", _txtUsuario);
        campos.Agregar("Rol", _cmbRol);
        campos.Agregar("Contraseña (solo al crear)", _txtContrasena);
        campos.Agregar("Confirmar contraseña", _txtConfirmacion);
    }

    protected override void ConfigurarColumnas(DataGridView grilla)
    {
        grilla.Columns.AddRange(
            FabricaControles.Columna("ID", nameof(Usuario.Id), 10),
            FabricaControles.Columna("Usuario", nameof(Usuario.UserName), 50),
            FabricaControles.Columna("Rol", nameof(Usuario.Role), 40));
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

    protected override ResultadoValidacion Actualizar(Usuario seleccionado) =>
        _usuarios.CambiarRol(seleccionado.Id, LeerRol());

    protected override ResultadoValidacion Eliminar(Usuario seleccionado) =>
        _usuarios.Eliminar(seleccionado.Id);

    protected override string Describir(Usuario usuario) => $"el usuario '{usuario.UserName}'";

    private RolUsuario LeerRol() => _cmbRol.SelectedItem is RolUsuario rol ? rol : RolUsuario.Usuario;
}
