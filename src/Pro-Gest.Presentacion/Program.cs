// src/Pro-Gest.Presentacion/Program.cs (reemplaza el contenido)
using static System.Net.Mime.MediaTypeNames;

namespace Pro_Gest.Presentacion;

internal static class Program
{
    // WinForms exige el modelo de hilo STA para componentes de interfaz y COM.
    [STAThread]
    private static void Main()
    {
        // Configura estilos visuales, fuente predeterminada y DPI.
        ApplicationConfiguration.Initialize();
        Application.Run(new FormProductos());
    }
}