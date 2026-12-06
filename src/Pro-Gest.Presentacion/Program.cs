using Pro_Gest.Negocio;

namespace Pro_Gest.Presentacion;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Raíz de composición: aquí se arman los servicios y se entregan a las ventanas.
        var servicios = FabricaServicios.Crear();

        // Inicio de sesión -> aplicación -> (si el usuario cierra sesión) vuelta al inicio de sesión.
        while (true)
        {
            using (var login = new FormLogin(servicios.Autenticacion))
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;   // Cerró la pantalla de inicio de sesión: la aplicación termina.
            }

            using var principal = new FormPrincipal(servicios);
            Application.Run(principal);

            if (!principal.SeCerroSesion)
                return;   // Cerró la ventana principal sin pedir "Cerrar sesión": termina.
        }
    }
}
