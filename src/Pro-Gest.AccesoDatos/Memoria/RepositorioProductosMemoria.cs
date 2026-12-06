using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

public class RepositorioProductosMemoria : RepositorioMemoriaBase<Producto>, IRepositorioProductos
{
    protected override Producto Clonar(Producto origen) => new()
    {
        Id = origen.Id,
        Name = origen.Name,
        Price = origen.Price,
        Stock = origen.Stock,
        Category = origen.Category
    };
}
