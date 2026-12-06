namespace Pro_Gest.Entidades;

/// <summary>
/// Contrato mínimo de toda entidad almacenable: tiene un identificador
/// que asigna el repositorio, nunca la interfaz.
/// </summary>
public interface IEntidad
{
    int Id { get; set; }
}
