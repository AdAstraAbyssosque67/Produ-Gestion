using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;

namespace Pro_Gest.Pruebas.Soporte;

/// <summary>Datos de ejemplo reutilizables por las pruebas.</summary>
internal static class Datos
{
    public static RepositorioCategoriasMemoria CategoriasConDatos(params string[] nombres)
    {
        var repositorio = new RepositorioCategoriasMemoria();

        foreach (var nombre in nombres)
            repositorio.Agregar(new Categoria { Name = nombre });

        return repositorio;
    }

    public static Producto ProductoValido(string nombre = "Laptop", string categoria = "Electrónica") => new()
    {
        Name = nombre,
        Price = 999.99m,
        Stock = 5,
        Category = categoria
    };

    public static Cliente ClienteValido(string nombre = "Ana Pérez", string documento = "DOC-001") => new()
    {
        Name = nombre,
        Document = documento,
        Phone = "555-0100",
        Email = "ana@example.com"
    };
}
