// src/Pro-Gest.Entidades/Producto.cs
namespace Pro_Gest.Entidades;

/// <summary>
/// Entidad que representa un producto. Solo contiene datos:
/// las reglas de negocio viven en la capa Negocio.
/// </summary>
public class Producto
{
    // Identificador único; lo asignará la capa de datos (Fase 3), nunca la interfaz.
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // decimal y no double: evita errores de representación binaria en dinero.
    public decimal Price { get; set; }

    // int con signo a propósito: la regla "nunca negativo" la valida Negocio.
    public int Stock { get; set; }

    public string Category { get; set; } = string.Empty;
}