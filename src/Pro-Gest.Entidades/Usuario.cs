namespace Pro_Gest.Entidades;

// Usuario que puede iniciar sesión. Solo un administrador crea cuentas.
public class Usuario : IEntidad
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    // Nunca se guarda la contraseña: solo su hash PBKDF2 y la sal aleatoria (ambos en Base64).
    // Por eso ni siquiera un administrador puede "ver" una contraseña: solo puede restablecerla.
    public string PasswordHash { get; set; } = string.Empty;

    public string PasswordSalt { get; set; } = string.Empty;

    public RolUsuario Role { get; set; }

    // Datos de la cuenta que sí puede consultar un administrador.
    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public DateTime? PasswordChangedAt { get; set; }
}
