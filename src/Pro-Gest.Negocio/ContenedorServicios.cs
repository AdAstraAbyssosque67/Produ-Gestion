using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;

namespace Pro_Gest.Negocio;

/// <summary>
/// Todos los servicios de la aplicación, ya ensamblados. La capa de presentación recibe este objeto
/// y no necesita saber cómo ni dónde se almacenan los datos.
/// </summary>
public sealed record ContenedorServicios(
    ServicioProductos Productos,
    ServicioCategorias Categorias,
    ServicioClientes Clientes,
    ServicioOrdenes Ordenes,
    ServicioAutorizaciones Autorizaciones,
    ServicioReportes Reportes,
    ServicioUsuarios Usuarios,
    ServicioConfiguracion Configuracion,
    ServicioAuditoria Auditoria,
    ServicioAutenticacion Autenticacion,
    SesionUsuario Sesion);
