using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

public class RepositorioClientesMemoria : RepositorioMemoriaBase<Cliente>, IRepositorioClientes
{
    protected override Cliente Clonar(Cliente origen) => new()
    {
        Id = origen.Id,
        Name = origen.Name,
        Document = origen.Document,
        Phone = origen.Phone,
        Email = origen.Email
    };
}
