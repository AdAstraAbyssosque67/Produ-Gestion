using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioClientesTests
{
    private readonly RepositorioOrdenesMemoria _ordenes = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioClientes _servicio;

    public ServicioClientesTests()
    {
        var repositorio = new RepositorioClientesMemoria();
        _servicio = new ServicioClientes(repositorio, new ValidadorCliente(repositorio), _ordenes, _auditor);
    }

    [Fact]
    public void Registrar_ClienteValido_LoGuardaYLoAudita()
    {
        var resultado = _servicio.Registrar(Datos.ClienteValido());

        Assert.True(resultado.EsValido);
        Assert.Single(_servicio.Clientes);
        Assert.Equal(AccionAuditoria.Alta, Assert.Single(_auditor.Llamadas).Accion);
    }

    [Fact]
    public void Registrar_DocumentoDuplicado_NoLoGuarda()
    {
        _servicio.Registrar(Datos.ClienteValido("Ana", "DOC-001"));

        var resultado = _servicio.Registrar(Datos.ClienteValido("Otra Ana", "DOC-001"));

        Assert.False(resultado.EsValido);
        Assert.Single(_servicio.Clientes);
    }

    [Fact]
    public void Actualizar_DatosValidos_CambiaElCliente()
    {
        _servicio.Registrar(Datos.ClienteValido("Ana", "DOC-001"));
        var cambio = Datos.ClienteValido("Ana María", "DOC-001");
        cambio.Id = 1;

        var resultado = _servicio.Actualizar(cambio);

        Assert.True(resultado.EsValido);
        Assert.Equal("Ana María", _servicio.Clientes[0].Name);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);
    }

    [Fact]
    public void Actualizar_ClienteInexistente_DevuelveError()
    {
        var cliente = Datos.ClienteValido();
        cliente.Id = 99;

        Assert.False(_servicio.Actualizar(cliente).EsValido);
    }

    [Fact]
    public void Eliminar_ClienteExistente_LoQuitaYLoAudita()
    {
        _servicio.Registrar(Datos.ClienteValido());

        var resultado = _servicio.Eliminar(1);

        Assert.True(resultado.EsValido);
        Assert.Empty(_servicio.Clientes);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Baja);
    }

    [Fact]
    public void Eliminar_ClienteInexistente_DevuelveError()
    {
        Assert.False(_servicio.Eliminar(99).EsValido);
    }

    [Fact]
    public void Eliminar_ClienteConOrdenes_ElRechazaYNoLoElimina()
    {
        _servicio.Registrar(Datos.ClienteValido());
        _ordenes.Agregar(new OrdenVenta { CustomerId = 1 });

        var resultado = _servicio.Eliminar(1);

        Assert.False(resultado.EsValido);
        Assert.Single(_servicio.Clientes);
    }
}
