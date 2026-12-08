namespace Pro_Gest.Negocio.Servicios;

// Ventas de un día.
public sealed record VentaDia(DateTime Fecha, int Ordenes, decimal Total);

// Ventas de un período, día por día, con sus totales.
public sealed record ResumenVentas(IReadOnlyList<VentaDia> Dias, int Ordenes, decimal Total);

// Valor del inventario de una categoría (precio por stock).
public sealed record ValorCategoria(string Categoria, int Productos, int Unidades, decimal Valor);

// Valor del inventario por categoría, con sus totales.
public sealed record ResumenInventario(IReadOnlyList<ValorCategoria> Categorias, int Unidades, decimal Valor);
