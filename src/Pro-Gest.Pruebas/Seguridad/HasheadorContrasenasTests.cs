using Pro_Gest.Negocio.Seguridad;
using Xunit;

namespace Pro_Gest.Pruebas.Seguridad;

public class HasheadorContrasenasTests
{
    [Fact]
    public void Crear_NoGuardaLaContrasenaEnTextoPlano()
    {
        var (hash, sal) = HasheadorContrasenas.Crear("ClaveSegura1");

        Assert.NotEqual("ClaveSegura1", hash);
        Assert.False(string.IsNullOrEmpty(sal));
    }

    [Fact]
    public void Crear_LaMismaContrasenaGeneraSalYHashDistintos()
    {
        var primera = HasheadorContrasenas.Crear("ClaveSegura1");
        var segunda = HasheadorContrasenas.Crear("ClaveSegura1");

        Assert.NotEqual(primera.Sal, segunda.Sal);
        Assert.NotEqual(primera.Hash, segunda.Hash);
    }

    [Fact]
    public void Verificar_ContrasenaCorrecta_DevuelveTrue()
    {
        var (hash, sal) = HasheadorContrasenas.Crear("ClaveSegura1");

        Assert.True(HasheadorContrasenas.Verificar("ClaveSegura1", hash, sal));
    }

    [Fact]
    public void Verificar_ContrasenaIncorrecta_DevuelveFalse()
    {
        var (hash, sal) = HasheadorContrasenas.Crear("ClaveSegura1");

        Assert.False(HasheadorContrasenas.Verificar("claveSegura1", hash, sal));
    }
}
