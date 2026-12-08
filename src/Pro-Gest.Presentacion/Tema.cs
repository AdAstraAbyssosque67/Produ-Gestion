namespace Pro_Gest.Presentacion;

// Colores y fuentes de la aplicación en un solo lugar.
internal static class Tema
{
    // ----- Menú lateral (gris carbón; la sección activa va en negro) -----
    public static readonly Color Menu = Color.FromArgb(57, 58, 61);
    public static readonly Color MenuHover = Color.FromArgb(78, 79, 83);
    public static readonly Color MenuActivo = Color.FromArgb(0, 0, 0);
    public static readonly Color TextoMenu = Color.FromArgb(233, 234, 236);

    // ----- Colores de énfasis y de los gráficos -----
    public static readonly Color Acento = Color.FromArgb(44, 160, 28);
    public static readonly Color VerdeClaro = Color.FromArgb(83, 183, 0);
    public static readonly Color Turquesa = Color.FromArgb(0, 202, 202);
    public static readonly Color TurquesaOscuro = Color.FromArgb(0, 132, 140);
    public static readonly Color Naranja = Color.FromArgb(255, 122, 0);
    public static readonly Color Azul = Color.FromArgb(0, 119, 197);
    public static readonly Color GrisBarra = Color.FromArgb(224, 226, 230);

    // ----- Contenido -----
    public static readonly Color Fondo = Color.FromArgb(244, 245, 248);
    public static readonly Color Tarjeta = Color.White;
    public static readonly Color Borde = Color.FromArgb(212, 215, 220);
    public static readonly Color TextoPrincipal = Color.FromArgb(57, 58, 61);
    public static readonly Color TextoSecundario = Color.FromArgb(107, 108, 114);
    public static readonly Color SeleccionGrilla = Color.FromArgb(225, 243, 222);

    // ----- Fuentes -----
    public static readonly Font FuenteMenu = new("Segoe UI", 10.5f);
    public static readonly Font FuenteIconos = new("Segoe MDL2 Assets", 13f);
    public static readonly Font FuenteMarca = new("Segoe UI Semibold", 13f);
    public static readonly Font FuenteTitulo = new("Segoe UI Semibold", 18f);
    public static readonly Font FuenteTarjetaTitulo = new("Segoe UI Semibold", 11f);
    public static readonly Font FuenteEncabezadoGrilla = new("Segoe UI Semibold", 9f);
    public static readonly Font FuenteTituloTarjeta = new("Segoe UI Semibold", 9.5f);
    public static readonly Font FuenteValorGrande = new("Segoe UI Semibold", 22f);
    public static readonly Font FuenteNegrita = new("Segoe UI Semibold", 10f);
    public static readonly Font FuentePequena = new("Segoe UI", 8.5f);
}
