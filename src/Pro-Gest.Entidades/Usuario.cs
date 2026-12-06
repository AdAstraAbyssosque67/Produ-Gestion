namespace Pro_Gest.Entidades;

/// <summary>Usuario que puede iniciar sesión. Solo un administrador crea cuentas.</summary>
public class Usuario : IEntidad
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    // Nunca se guarda la contraseña: solo su hash PBKDF2 y la sal aleatoria (ambos en Base64).
    public string PasswordHash { get; set; } = string.Empty;

    public string PasswordSalt { get; set; } = string.Empty;

    public RolUsuario Role { get; set; }

    // True mientras la contraseña sea temporal: al entrar, el usuario debe cambiarla.
    public bool MustChangePassword { get; set; }
}
