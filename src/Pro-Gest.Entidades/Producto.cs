namespace Pro_Gest.Entidades;

/// <summary>
/// Entidad que representa un producto. Solo contiene datos:
/// las reglas de negocio viven en la capa Negocio.
/// </summary>
public class Producto : IEntidad
{
    // Identificador único; lo asigna el repositorio.
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // decimal y no double: evita errores de representación binaria en dinero.
    public decimal Price { get; set; }

    // int con signo a propósito: la regla "nunca negativo" la valida Negocio.
    public int Stock { get; set; }

    // Nombre de una categoría existente (se valida contra las categorías registradas).
    public string Category { get; set; } = string.Empty;
}
