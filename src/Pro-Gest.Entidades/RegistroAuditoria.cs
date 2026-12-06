namespace Pro_Gest.Entidades;

/// <summary>Entrada del historial de auditoría: quién hizo qué y cuándo.</summary>
public class RegistroAuditoria : IEntidad
{
    public int Id { get; set; }

    public DateTime Timestamp { get; set; }

    public string UserName { get; set; } = string.Empty;

    public AccionAuditoria Action { get; set; }

    // Nombre de la entidad afectada (por ejemplo "Producto").
    public string Entity { get; set; } = string.Empty;

    public int? EntityId { get; set; }

    public string Detail { get; set; } = string.Empty;
}
