using System.Security.Cryptography;

namespace Pro_Gest.Negocio.Seguridad;

/// <summary>
/// Guarda contraseñas de forma segura con PBKDF2 (incluido en .NET, sin paquetes externos).
/// Cada contraseña lleva su propia sal aleatoria: dos usuarios con la misma contraseña tienen hashes distintos.
/// </summary>
public static class HasheadorContrasenas
{
    private const int TamanoSal = 16;
    private const int TamanoHash = 32;

    // Iteraciones recomendadas por OWASP para PBKDF2 con SHA-256.
    private const int Iteraciones = 600_000;

    /// <summary>Genera la sal y el hash (ambos en Base64) de una contraseña.</summary>
    public static (string Hash, string Sal) Crear(string contrasena)
    {
        ArgumentNullException.ThrowIfNull(contrasena);

        byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);

        return (Convert.ToBase64String(hash), Convert.ToBase64String(sal));
    }

    /// <summary>Comprueba una contraseña contra el hash y la sal guardados.</summary>
    public static bool Verificar(string contrasena, string hashBase64, string salBase64)
    {
        ArgumentNullException.ThrowIfNull(contrasena);
        ArgumentNullException.ThrowIfNull(hashBase64);
        ArgumentNullException.ThrowIfNull(salBase64);

        byte[] sal = Convert.FromBase64String(salBase64);
        byte[] esperado = Convert.FromBase64String(hashBase64);
        byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(
            contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, esperado.Length);

        // Comparación en tiempo constante: no revela por el tiempo cuántos bytes coinciden.
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
