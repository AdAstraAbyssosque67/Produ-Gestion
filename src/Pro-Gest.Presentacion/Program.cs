// src/Pro-Gest.Presentacion/Program.cs
using Pro_Gest.Negocio;

namespace Pro_Gest.Presentacion;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Raíz de composición: aquí se arma el servicio y se entrega al formulario.
        var servicio = FabricaServicios.CrearServicioProductos();
        Application.Run(new FormProductos(servicio));
    }
}