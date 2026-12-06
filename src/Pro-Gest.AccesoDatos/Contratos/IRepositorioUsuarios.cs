using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Contratos;

public interface IRepositorioUsuarios : IRepositorio<Usuario>
{
    /// <summary>Busca por nombre de usuario sin distinguir mayúsculas. Devuelve una copia o null.</summary>
    Usuario? ObtenerPorNombre(string nombreUsuario);
}
