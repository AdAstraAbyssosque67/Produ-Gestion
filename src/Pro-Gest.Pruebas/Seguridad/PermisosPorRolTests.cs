using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Xunit;

namespace Pro_Gest.Pruebas.Seguridad;

public class PermisosPorRolTests
{
    [Fact]
    public void Administrador_TieneTodosLosPermisos()
    {
        foreach (var permiso in Enum.GetValues<Permiso>())
            Assert.True(PermisosPorRol.Tiene(RolUsuario.Administrador, permiso), $"Falta el permiso: {permiso}");
    }

    [Theory]
    [InlineData(Permiso.VerPanel)]
    [InlineData(Permiso.GestionarOrdenes)]
    [InlineData(Permiso.GestionarClientes)]
    [InlineData(Permiso.GestionarProductos)]
    [InlineData(Permiso.GestionarCategorias)]
    [InlineData(Permiso.VerAutorizaciones)]
    [InlineData(Permiso.VerReportes)]
    public void Usuario_TieneLosPermisosOperativos(Permiso permiso)
    {
        Assert.True(PermisosPorRol.Tiene(RolUsuario.Usuario, permiso));
    }

    [Theory]
    [InlineData(Permiso.VerAuditoria)]
    [InlineData(Permiso.GestionarUsuarios)]
    [InlineData(Permiso.GestionarConfiguracion)]
    public void Usuario_NoTieneLosPermisosDeAdministracion(Permiso permiso)
    {
        Assert.False(PermisosPorRol.Tiene(RolUsuario.Usuario, permiso));
    }

    [Fact]
    public void Sesion_SinIniciar_NoTieneNingunPermiso()
    {
        var sesion = new SesionUsuario();

        foreach (var permiso in Enum.GetValues<Permiso>())
            Assert.False(sesion.TienePermiso(permiso), $"No debería tener el permiso: {permiso}");
    }

    [Fact]
    public void Sesion_DeAdministrador_TienePermisoDeUsuarios()
    {
        var sesion = new SesionUsuario();
        sesion.Iniciar(new Usuario { Id = 1, UserName = "admin", Role = RolUsuario.Administrador });

        Assert.True(sesion.TienePermiso(Permiso.GestionarUsuarios));
    }

    [Fact]
    public void Sesion_DeUsuario_NoTienePermisoDeUsuarios()
    {
        var sesion = new SesionUsuario();
        sesion.Iniciar(new Usuario { Id = 2, UserName = "ana", Role = RolUsuario.Usuario });

        Assert.False(sesion.TienePermiso(Permiso.GestionarUsuarios));
        Assert.True(sesion.TienePermiso(Permiso.GestionarOrdenes));
    }

    [Fact]
    public void Sesion_TrasCerrar_PierdeLosPermisos()
    {
        var sesion = new SesionUsuario();
        sesion.Iniciar(new Usuario { Id = 1, UserName = "admin", Role = RolUsuario.Administrador });

        sesion.Cerrar();

        Assert.False(sesion.TienePermiso(Permiso.VerPanel));
    }

    [Fact]
    public void Sesion_ContrasenaCambiada_QuitaLaMarcaDeContrasenaTemporal()
    {
        var sesion = new SesionUsuario();
        sesion.Iniciar(new Usuario { Id = 2, UserName = "ana", Role = RolUsuario.Usuario, MustChangePassword = true });
        Assert.True(sesion.DebeCambiarContrasena);

        sesion.ContrasenaCambiada();

        Assert.False(sesion.DebeCambiarContrasena);
    }
}
