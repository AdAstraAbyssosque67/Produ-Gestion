namespace Pro_Gest.Negocio.Servicios;

/// <summary>Ventas de un día.</summary>
public sealed record VentaDia(DateTime Fecha, int Ordenes, decimal Total);

/// <summary>Ventas de un período, día por día, con sus totales.</summary>
public sealed record ResumenVentas(IReadOnlyList<VentaDia> Dias, int Ordenes, decimal Total);

/// <summary>Valor del inventario de una categoría (precio por stock).</summary>
public sealed record ValorCategoria(string Categoria, int Productos, int Unidades, decimal Valor);

/// <summary>Valor del inventario por categoría, con sus totales.</summary>
public sealed record ResumenInventario(IReadOnlyList<ValorCategoria> Categorias, int Unidades, decimal Valor);
