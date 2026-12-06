using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioAutorizacionesTests
{
    private readonly RepositorioProductosMemoria _productos = new();
    private readonly RepositorioClientesMemoria _clientes = new();
    private readonly RepositorioOrdenesMemoria _repositorioOrdenes = new();
    private readonly RepositorioSolicitudesMemoria _repositorioSolicitudes = new();
    private readonly SesionUsuario _sesion = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioOrdenes _ordenes;
    private readonly ServicioAutorizaciones _servicio;

    public ServicioAutorizacionesTests()
    {
        _ordenes = new ServicioOrdenes(_repositorioOrdenes, _productos, _clientes, _sesion, _auditor);
        _servicio = new ServicioAutorizaciones(
            _repositorioSolicitudes, _repositorioOrdenes, _ordenes, _sesion, _auditor);

        _clientes.Agregar(Datos.ClienteValido());            // Cliente 1.
        _productos.Agregar(Datos.ProductoValido("Laptop"));  // Producto 1: stock 5.

        // Existe la orden 1 (2 unidades) y quien la pide es un usuario sin rol de administrador.
        _ordenes.Registrar(1, new[] { new LineaOrden { ProductId = 1, Quantity = 2 } });
        IniciarSesion(RolUsuario.Usuario);
    }

    private void IniciarSesion(RolUsuario rol) =>
        _sesion.Iniciar(new Usuario { Id = rol == RolUsuario.Administrador ? 1 : 2, UserName = rol.ToString().ToLowerInvariant(), Role = rol });

    [Fact]
    public void SolicitarAnulacion_DatosValidos_CreaUnaSolicitudPendienteYLaAudita()
    {
        var resultado = _servicio.SolicitarAnulacion(1, "El cliente se arrepintió");

        Assert.True(resultado.EsValido);
        var solicitud = Assert.Single(_servicio.Solicitudes);
        Assert.Equal(EstadoSolicitud.Pendiente, solicitud.Status);
        Assert.Equal(1, solicitud.OrderId);
        Assert.Equal("usuario", solicitud.RequestedBy);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Autorizacion);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SolicitarAnulacion_SinMotivo_DevuelveError(string motivo)
    {
        var resultado = _servicio.SolicitarAnulacion(1, motivo);

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Solicitudes);
    }

    [Fact]
    public void SolicitarAnulacion_OrdenInexistente_DevuelveError()
    {
        Assert.False(_servicio.SolicitarAnulacion(99, "motivo").EsValido);
    }

    [Fact]
    public void SolicitarAnulacion_YaHaySolicitudPendiente_DevuelveError()
    {
        _servicio.SolicitarAnulacion(1, "primera");

        var resultado = _servicio.SolicitarAnulacion(1, "segunda");

        Assert.False(resultado.EsValido);
        Assert.Single(_servicio.Solicitudes);
    }

    [Fact]
    public void SolicitarAnulacion_SinSesion_DevuelveError()
    {
        _sesion.Cerrar();

        Assert.False(_servicio.SolicitarAnulacion(1, "motivo").EsValido);
    }

    [Fact]
    public void Aprobar_ComoAdministrador_AnulaLaOrdenYMarcaLaSolicitudComoAprobada()
    {
        _servicio.SolicitarAnulacion(1, "motivo");
        IniciarSesion(RolUsuario.Administrador);

        var resultado = _servicio.Aprobar(1);

        Assert.True(resultado.EsValido);
        Assert.Equal(EstadoOrden.Anulada, _repositorioOrdenes.ObtenerPorId(1)!.Status);
        Assert.Equal(5, _productos.ObtenerPorId(1)!.Stock);   // Se devolvió el stock.

        var solicitud = _servicio.Solicitudes[0];
        Assert.Equal(EstadoSolicitud.Aprobada, solicitud.Status);
        Assert.Equal("administrador", solicitud.ResolvedBy);
        Assert.NotNull(solicitud.ResolvedAt);
    }

    [Fact]
    public void Aprobar_SinSerAdministrador_DevuelveErrorYNoAnulaLaOrden()
    {
        _servicio.SolicitarAnulacion(1, "motivo");

        var resultado = _servicio.Aprobar(1);   // Sigue con la sesión de un usuario normal.

        Assert.False(resultado.EsValido);
        Assert.Equal(EstadoOrden.Completada, _repositorioOrdenes.ObtenerPorId(1)!.Status);
        Assert.Equal(EstadoSolicitud.Pendiente, _servicio.Solicitudes[0].Status);
    }

    [Fact]
    public void Aprobar_SolicitudYaResuelta_DevuelveError()
    {
        _servicio.SolicitarAnulacion(1, "motivo");
        IniciarSesion(RolUsuario.Administrador);
        _servicio.Aprobar(1);

        Assert.False(_servicio.Aprobar(1).EsValido);
    }

    [Fact]
    public void Aprobar_SolicitudInexistente_DevuelveError()
    {
        IniciarSesion(RolUsuario.Administrador);

        Assert.False(_servicio.Aprobar(99).EsValido);
    }

    [Fact]
    public void Rechazar_ComoAdministrador_NoAnulaLaOrden()
    {
        _servicio.SolicitarAnulacion(1, "motivo");
        IniciarSesion(RolUsuario.Administrador);

        var resultado = _servicio.Rechazar(1);

        Assert.True(resultado.EsValido);
        Assert.Equal(EstadoSolicitud.Rechazada, _servicio.Solicitudes[0].Status);
        Assert.Equal(EstadoOrden.Completada, _repositorioOrdenes.ObtenerPorId(1)!.Status);
        Assert.Equal(3, _productos.ObtenerPorId(1)!.Stock);   // El stock sigue descontado.
    }

    [Fact]
    public void Rechazar_SinSerAdministrador_DevuelveError()
    {
        _servicio.SolicitarAnulacion(1, "motivo");

        Assert.False(_servicio.Rechazar(1).EsValido);
        Assert.Equal(EstadoSolicitud.Pendiente, _servicio.Solicitudes[0].Status);
    }

    [Fact]
    public void SolicitarAnulacion_TrasUnRechazo_PermiteVolverAPedirla()
    {
        _servicio.SolicitarAnulacion(1, "primera");
        IniciarSesion(RolUsuario.Administrador);
        _servicio.Rechazar(1);
        IniciarSesion(RolUsuario.Usuario);

        var resultado = _servicio.SolicitarAnulacion(1, "segunda");

        Assert.True(resultado.EsValido);
        Assert.Equal(2, _servicio.Solicitudes.Count);
    }
}
