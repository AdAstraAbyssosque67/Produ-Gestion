// Program.cs
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;

namespace Pro_Gest.Presentacion;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Raíz de composición: aquí se arma el servicio y se entrega a la ventana.
        var servicio = FabricaServicios.CrearServicioProductos();

        // ---- TEMPORAL FASE 4B: datos de muestra para ver la grilla. BORRAR en la Fase 5. ----
        servicio.Registrar(new Producto { Name = "Laptop", Price = 999.99m, Stock = 5, Category = "Electrónica" });
        servicio.Registrar(new Producto { Name = "Lámpara de mesa", Price = 24.50m, Stock = 12, Category = "Hogar" });
        // ---- FIN TEMPORAL ----

        Application.Run(new FormPrincipal(servicio));
    }
}