// Tema.cs
namespace Pro_Gest.Presentacion;

// Colores y fuentes de la aplicación en un solo lugar.
internal static class Tema
{
    // Menú lateral
    public static readonly Color Menu = Color.FromArgb(47, 51, 56);
    public static readonly Color MenuHover = Color.FromArgb(62, 67, 74);
    public static readonly Color MenuActivo = Color.FromArgb(28, 31, 35);
    public static readonly Color TextoMenu = Color.FromArgb(225, 228, 232);

    // Contenido
    public static readonly Color Acento = Color.FromArgb(43, 162, 76);
    public static readonly Color Fondo = Color.FromArgb(244, 245, 248);
    public static readonly Color Tarjeta = Color.White;
    public static readonly Color Borde = Color.FromArgb(222, 225, 230);
    public static readonly Color TextoPrincipal = Color.FromArgb(38, 42, 48);
    public static readonly Color TextoSecundario = Color.FromArgb(108, 115, 125);
    public static readonly Color SeleccionGrilla = Color.FromArgb(220, 240, 226);

    // Fuentes
    public static readonly Font FuenteMenu = new("Segoe UI", 10.5f);
    public static readonly Font FuenteIconos = new("Segoe MDL2 Assets", 13f);
    public static readonly Font FuenteMarca = new("Segoe UI Semibold", 13f);
    public static readonly Font FuenteTitulo = new("Segoe UI Semibold", 16f);
    public static readonly Font FuenteTarjetaTitulo = new("Segoe UI Semibold", 11f);
    public static readonly Font FuenteEncabezadoGrilla = new("Segoe UI Semibold", 9f);
}