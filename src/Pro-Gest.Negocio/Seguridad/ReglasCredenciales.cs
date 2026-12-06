namespace Pro_Gest.Negocio.Seguridad;

/// <summary>
/// Reglas de los nombres de usuario y las contraseñas, en un solo lugar para que
/// el administrador inicial, la creación de usuarios y el cambio de contraseña usen las mismas.
/// </summary>
public static class ReglasCredenciales
{
    public const int LongitudMinimaUsuario = 3;
    public const int LongitudMaximaUsuario = 30;
    public const int LongitudMinimaContrasena = 8;

    /// <summary>Devuelve la lista de errores (vacía si el nombre es válido).</summary>
    public static List<string> ValidarNombreUsuario(string? nombre)
    {
        var errores = new List<string>();
        string limpio = (nombre ?? string.Empty).Trim();

        if (limpio.Length < LongitudMinimaUsuario || limpio.Length > LongitudMaximaUsuario)
        {
            errores.Add($"El nombre de usuario debe tener entre {LongitudMinimaUsuario} y {LongitudMaximaUsuario} caracteres.");
        }
        else if (!limpio.All(c => char.IsLetterOrDigit(c) || c is '.' or '_' or '-'))
        {
            errores.Add("El nombre de usuario solo puede tener letras, números, punto, guion y guion bajo.");
        }

        return errores;
    }

    /// <summary>Devuelve la lista de errores (vacía si la contraseña es válida y coincide con su confirmación).</summary>
    public static List<string> ValidarContrasenaNueva(string? contrasena, string? confirmacion)
    {
        var errores = new List<string>();

        if (string.IsNullOrEmpty(contrasena) || contrasena.Length < LongitudMinimaContrasena)
        {
            errores.Add($"La contraseña debe tener al menos {LongitudMinimaContrasena} caracteres.");
        }
        else if (contrasena != confirmacion)
        {
            errores.Add("La confirmación no coincide con la contraseña.");
        }

        return errores;
    }
}
