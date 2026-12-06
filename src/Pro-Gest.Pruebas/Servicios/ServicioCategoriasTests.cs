using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioCategoriasTests
{
    private readonly RepositorioCategoriasMemoria _repositorioCategorias = new();
    private readonly RepositorioProductosMemoria _repositorioProductos = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioCategorias _servicio;

    public ServicioCategoriasTests()
    {
        _servicio = new ServicioCategorias(
            _repositorioCategorias,
            _repositorioProductos,
            new ValidadorCategoria(_repositorioCategorias),
            _auditor);
    }

    // Registra la categoría "Hogar" (Id 1) y un producto que la usa.
    private void PrepararCategoriaEnUso()
    {
        _servicio.Registrar(new Categoria { Name = "Hogar" });
        _repositorioProductos.Agregar(Datos.ProductoValido("Lámpara", "Hogar"));
    }

    [Fact]
    public void Registrar_CategoriaValida_LaGuardaYLaAudita()
    {
        var resultado = _servicio.Registrar(new Categoria { Name = "  Ropa  ", Description = "Prendas" });

        Assert.True(resultado.EsValido);
        var guardada = Assert.Single(_servicio.Categorias);
        Assert.Equal("Ropa", guardada.Name);
        Assert.Equal(AccionAuditoria.Alta, Assert.Single(_auditor.Llamadas).Accion);
    }

    [Fact]
    public void Registrar_NombreDuplicado_NoLaGuarda()
    {
        _servicio.Registrar(new Categoria { Name = "Ropa" });

        var resultado = _servicio.Registrar(new Categoria { Name = "ropa" });

        Assert.False(resultado.EsValido);
        Assert.Single(_servicio.Categorias);
    }

    [Fact]
    public void Eliminar_CategoriaSinProductos_LaElimina()
    {
        _servicio.Registrar(new Categoria { Name = "Ropa" });

        var resultado = _servicio.Eliminar(1);

        Assert.True(resultado.EsValido);
        Assert.Empty(_servicio.Categorias);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Baja);
    }

    [Fact]
    public void Eliminar_CategoriaConProductos_ElRechazaYNoLaElimina()
    {
        PrepararCategoriaEnUso();

        var resultado = _servicio.Eliminar(1);

        Assert.False(resultado.EsValido);
        Assert.Single(_servicio.Categorias);
    }

    [Fact]
    public void Eliminar_CategoriaInexistente_DevuelveError()
    {
        Assert.False(_servicio.Eliminar(99).EsValido);
    }

    [Fact]
    public void Actualizar_RenombrarCategoriaEnUso_ElRechaza()
    {
        PrepararCategoriaEnUso();

        var resultado = _servicio.Actualizar(new Categoria { Id = 1, Name = "Casa" });

        Assert.False(resultado.EsValido);
        Assert.Equal("Hogar", _servicio.Categorias[0].Name);
    }

    [Fact]
    public void Actualizar_CambiarSoloLaDescripcionDeUnaCategoriaEnUso_EsValido()
    {
        PrepararCategoriaEnUso();

        var resultado = _servicio.Actualizar(new Categoria { Id = 1, Name = "Hogar", Description = "Artículos del hogar" });

        Assert.True(resultado.EsValido);
        Assert.Equal("Artículos del hogar", _servicio.Categorias[0].Description);
    }

    [Fact]
    public void Actualizar_RenombrarCategoriaSinProductos_EsValido()
    {
        _servicio.Registrar(new Categoria { Name = "Ropa" });

        var resultado = _servicio.Actualizar(new Categoria { Id = 1, Name = "Vestimenta" });

        Assert.True(resultado.EsValido);
        Assert.Equal("Vestimenta", _servicio.Categorias[0].Name);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);
    }
}
