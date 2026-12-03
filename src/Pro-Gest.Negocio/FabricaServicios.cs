// src/Pro-Gest.Negocio/FabricaServicios.cs
using Pro_Gest.AccesoDatos;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio;

/// <summary>
/// Ensambla el servicio con sus dependencias, para que Presentacion
/// no tenga que conocer la capa de acceso a datos.
/// </summary>
public static class FabricaServicios
{
    public static ServicioProductos CrearServicioProductos() =>
        new(new RepositorioProductosMemoria(), new ValidadorProducto());
}