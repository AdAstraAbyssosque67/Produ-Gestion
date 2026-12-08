using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Contratos;

public interface IRepositorioUsuarios : IRepositorio<Usuario>
{
    // Busca por nombre de usuario sin distinguir mayúsculas. Devuelve una copia o null.
    Usuario? ObtenerPorNombre(string nombreUsuario);
}
