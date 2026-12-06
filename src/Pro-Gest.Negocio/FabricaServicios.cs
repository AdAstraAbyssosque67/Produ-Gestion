using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio;

/// <summary>
/// Raíz de composición: único lugar que decide qué implementaciones se usan
/// (hoy, repositorios en memoria). La interfaz no construye nada por su cuenta.
/// </summary>
public static class FabricaServicios
{
    /// <summary>Cuenta de administrador con la que arranca el sistema (los datos viven en memoria).</summary>
    public const string UsuarioAdministradorInicial = "admin";

    /// <summary>
    /// Contraseña TEMPORAL de esa cuenta. Es temporal porque el sistema obliga a cambiarla
    /// en el primer inicio de sesión. Como el repositorio es público, esta clave no protege nada
    /// por sí sola: lo que protege es el cambio obligatorio.
    /// </summary>
    public const string ContrasenaAdministradorInicial = "Admin#2026";

    private static readonly string[] CategoriasIniciales = { "Electrónica", "Hogar", "Ropa", "Alimentos" };

    public static ContenedorServicios Crear()
    {
        var repositorioProductos = new RepositorioProductosMemoria();
        var repositorioCategorias = new RepositorioCategoriasMemoria();
        var repositorioClientes = new RepositorioClientesMemoria();
        var repositorioOrdenes = new RepositorioOrdenesMemoria();
        var repositorioSolicitudes = new RepositorioSolicitudesMemoria();
        var repositorioUsuarios = new RepositorioUsuariosMemoria();
        var repositorioAuditoria = new RepositorioAuditoriaMemoria();

        // Datos de partida, cargados directo en los repositorios (no son una acción de un usuario,
        // así que no quedan en la auditoría).
        foreach (var nombre in CategoriasIniciales)
            repositorioCategorias.Agregar(new Categoria { Name = nombre });

        SembrarAdministrador(repositorioUsuarios);

        var sesion = new SesionUsuario();
        var auditoria = new ServicioAuditoria(repositorioAuditoria, sesion);
        var configuracion = new ServicioConfiguracion(auditoria, sesion);

        var productos = new ServicioProductos(
            repositorioProductos, new ValidadorProducto(repositorioCategorias), repositorioOrdenes, auditoria);

        var categorias = new ServicioCategorias(
            repositorioCategorias, repositorioProductos, new ValidadorCategoria(repositorioCategorias), auditoria);

        var clientes = new ServicioClientes(
            repositorioClientes, new ValidadorCliente(repositorioClientes), repositorioOrdenes, auditoria);

        var ordenes = new ServicioOrdenes(
            repositorioOrdenes, repositorioProductos, repositorioClientes, sesion, auditoria);

        var autorizaciones = new ServicioAutorizaciones(
            repositorioSolicitudes, repositorioOrdenes, ordenes, sesion, auditoria);

        var reportes = new ServicioReportes(repositorioOrdenes, repositorioProductos, configuracion);
        var usuarios = new ServicioUsuarios(repositorioUsuarios, sesion, auditoria);
        var autenticacion = new ServicioAutenticacion(repositorioUsuarios, sesion, auditoria);

        return new ContenedorServicios(
            productos, categorias, clientes, ordenes, autorizaciones, reportes,
            usuarios, configuracion, auditoria, autenticacion, sesion);
    }

    private static void SembrarAdministrador(RepositorioUsuariosMemoria repositorio)
    {
        var (hash, sal) = HasheadorContrasenas.Crear(ContrasenaAdministradorInicial);

        repositorio.Agregar(new Usuario
        {
            UserName = UsuarioAdministradorInicial,
            PasswordHash = hash,
            PasswordSalt = sal,
            Role = RolUsuario.Administrador,
            MustChangePassword = true
        });
    }
}
