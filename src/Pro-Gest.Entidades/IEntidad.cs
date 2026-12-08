namespace Pro_Gest.Entidades;

// 
// Contrato mínimo de toda entidad almacenable: tiene un identificador
// que asigna el repositorio, nunca la interfaz.
// 
public interface IEntidad
{
    int Id { get; set; }
}
