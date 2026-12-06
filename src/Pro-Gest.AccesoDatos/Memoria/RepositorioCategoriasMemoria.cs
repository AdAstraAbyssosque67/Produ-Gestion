using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

public class RepositorioCategoriasMemoria : RepositorioMemoriaBase<Categoria>, IRepositorioCategorias
{
    protected override Categoria Clonar(Categoria origen) => new()
    {
        Id = origen.Id,
        Name = origen.Name,
        Description = origen.Description
    };
}
