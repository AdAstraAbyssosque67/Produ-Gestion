namespace Pro_Gest.Entidades;

/// <summary>Cliente registrado en el sistema.</summary>
public class Cliente : IEntidad
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Documento de identificación: obligatorio y único.
    public string Document { get; set; } = string.Empty;

    // Opcional.
    public string Phone { get; set; } = string.Empty;

    // Opcional; si se indica, debe tener un formato válido.
    public string Email { get; set; } = string.Empty;
}
