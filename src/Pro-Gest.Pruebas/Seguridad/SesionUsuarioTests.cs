using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Xunit;

namespace Pro_Gest.Pruebas.Seguridad;

public class SesionUsuarioTests
{
    private readonly SesionUsuario _sesion = new();

    [Fact]
    public void SinIniciar_NoEstaAutenticada()
    {
        Assert.False(_sesion.EstaAutenticado);
        Assert.False(_sesion.EsAdministrador);
        Assert.Null(_sesion.UsuarioActual);
    }

    [Fact]
    public void Iniciar_GuardaElUsuarioSinHashNiSal()
    {
        _sesion.Iniciar(new Usuario
        {
            Id = 3,
            UserName = "ana",
            PasswordHash = "hash-secreto",
            PasswordSalt = "sal-secreta",
            Role = RolUsuario.Administrador
        });

        Assert.True(_sesion.EstaAutenticado);
        Assert.True(_sesion.EsAdministrador);
        Assert.Equal("ana", _sesion.NombreUsuarioActual);
        Assert.Equal(string.Empty, _sesion.UsuarioActual!.PasswordHash);
        Assert.Equal(string.Empty, _sesion.UsuarioActual.PasswordSalt);
    }

    [Fact]
    public void Iniciar_UsuarioConRolUsuario_NoEsAdministrador()
    {
        _sesion.Iniciar(new Usuario { Id = 4, UserName = "luis", Role = RolUsuario.Usuario });

        Assert.True(_sesion.EstaAutenticado);
        Assert.False(_sesion.EsAdministrador);
    }

    [Fact]
    public void Cerrar_QuitaLaSesion()
    {
        _sesion.Iniciar(new Usuario { Id = 1, UserName = "ana" });

        _sesion.Cerrar();

        Assert.False(_sesion.EstaAutenticado);
    }
}
