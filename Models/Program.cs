// Models/Producto.cs
namespace GestionProductos.Models;

/// <summary>
/// Entidad que representa un producto del inventario.
/// Solo contiene datos: las reglas de negocio viven en la capa de validación.
/// </summary>
public class Producto
{
    // Identificador único. Lo asignará el repositorio (Fase 3), no la UI.
    public int Id { get; set; }

    // Con nullable habilitado, string.Empty evita warnings de referencia nula.
    public string Name { get; set; } = string.Empty;

    // decimal, no double: evita errores de representación binaria en dinero.
    public decimal Price { get; set; }

    // int con signo a propósito: así podemos detectar y rechazar valores
    // negativos en la validación. Con uint, el error aparecería antes, en la conversión.
    public int Stock { get; set; }

    public string Category { get; set; } = string.Empty;
}