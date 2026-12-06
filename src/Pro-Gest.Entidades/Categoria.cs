namespace Pro_Gest.Entidades;

/// <summary>Categoría a la que pertenece un producto.</summary>
public class Categoria : IEntidad
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Opcional.
    public string Description { get; set; } = string.Empty;
}
