using System;
using System.Collections.Generic;
using System.Text;

// src/Pro-Gest.Entidades/CategoriasProducto.cs
namespace Pro_Gest.Entidades;

/// <summary>
/// Catálogo único de categorías válidas para un producto.
/// Solo expone datos: la regla "la categoría debe existir" la aplica la capa Negocio.
/// </summary>
public static class CategoriasProducto
{
    // IReadOnlyList impide que otra capa agregue o quite categorías por accidente.
    public static IReadOnlyList<string> Todas { get; } =
    [
        "Electrónica",
        "Hogar",
        "Ropa",
        "Alimentos"
    ];
}