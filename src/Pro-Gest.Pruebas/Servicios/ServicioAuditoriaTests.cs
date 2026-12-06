using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioAuditoriaTests
{
    // Reloj de pruebas: siempre devuelve la misma hora (y la zona horaria local es UTC).
    private sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private static readonly DateTimeOffset HoraFija = new(2026, 12, 4, 10, 30, 0, TimeSpan.Zero);

    private readonly RepositorioAuditoriaMemoria _repositorio = new();
    private readonly SesionUsuario _sesion = new();
    private readonly ServicioAuditoria _servicio;

    public ServicioAuditoriaTests()
    {
        _servicio = new ServicioAuditoria(_repositorio, _sesion, new RelojFijo(HoraFija));
    }

    [Fact]
    public void Registrar_UsaElUsuarioDeLaSesion()
    {
        _sesion.Iniciar(new Usuario { Id = 1, UserName = "ana", Role = RolUsuario.Administrador });

        _servicio.Registrar(AccionAuditoria.Alta, "Producto", 5, "detalle");

        var registro = Assert.Single(_servicio.Registros);
        Assert.Equal("ana", registro.UserName);
        Assert.Equal(AccionAuditoria.Alta, registro.Action);
        Assert.Equal("Producto", registro.Entity);
        Assert.Equal(5, registro.EntityId);
        Assert.Equal("detalle", registro.Detail);
    }

    [Fact]
    public void Registrar_ConUsuarioExplicito_LoUsaEnLugarDelDeLaSesion()
    {
        _sesion.Iniciar(new Usuario { Id = 1, UserName = "ana", Role = RolUsuario.Administrador });

        _servicio.Registrar(AccionAuditoria.InicioSesionFallido, "Usuario", null, "intento", "intruso");

        Assert.Equal("intruso", Assert.Single(_servicio.Registros).UserName);
    }

    [Fact]
    public void Registrar_SinSesion_UsaElNombreDelSistema()
    {
        _servicio.Registrar(AccionAuditoria.Alta, "Categoría", 1, "detalle");

        Assert.Equal(_sesion.NombreUsuarioActual, Assert.Single(_servicio.Registros).UserName);
    }

    [Fact]
    public void Registrar_GuardaLaFechaYHoraDelReloj()
    {
        _servicio.Registrar(AccionAuditoria.Alta, "Producto", 1, "detalle");

        Assert.Equal(HoraFija.DateTime, Assert.Single(_servicio.Registros).Timestamp);
    }

    [Fact]
    public void Registrar_AsignaIdsConsecutivos()
    {
        _servicio.Registrar(AccionAuditoria.Alta, "Producto", 1, "a");
        _servicio.Registrar(AccionAuditoria.Baja, "Producto", 1, "b");

        Assert.Equal(new[] { 1, 2 }, _servicio.Registros.Select(r => r.Id));
    }
}
