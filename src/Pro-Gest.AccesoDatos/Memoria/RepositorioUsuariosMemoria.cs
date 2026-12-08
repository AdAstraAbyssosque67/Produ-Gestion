using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

public class RepositorioUsuariosMemoria : RepositorioMemoriaBase<Usuario>, IRepositorioUsuarios
{
    public Usuario? ObtenerPorNombre(string nombreUsuario)
    {
        var encontrado = Items.FirstOrDefault(
            u => string.Equals(u.UserName, nombreUsuario, StringComparison.OrdinalIgnoreCase));

        return encontrado is null ? null : Clonar(encontrado);
    }

    protected override Usuario Clonar(Usuario origen) => new()
    {
        Id = origen.Id,
        UserName = origen.UserName,
        PasswordHash = origen.PasswordHash,
        PasswordSalt = origen.PasswordSalt,
        Role = origen.Role,
        CreatedAt = origen.CreatedAt,
        LastLoginAt = origen.LastLoginAt,
        PasswordChangedAt = origen.PasswordChangedAt
    };
}
