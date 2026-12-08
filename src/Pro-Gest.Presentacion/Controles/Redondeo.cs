using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// Crea rectángulos con las esquinas redondeadas para pintar controles propios.
internal static class Redondeo
{
    public static GraphicsPath Crear(Rectangle rectangulo, int radio)
    {
        int diametro = Math.Max(1, radio * 2);

        var ruta = new GraphicsPath();
        ruta.AddArc(rectangulo.X, rectangulo.Y, diametro, diametro, 180, 90);
        ruta.AddArc(rectangulo.Right - diametro, rectangulo.Y, diametro, diametro, 270, 90);
        ruta.AddArc(rectangulo.Right - diametro, rectangulo.Bottom - diametro, diametro, diametro, 0, 90);
        ruta.AddArc(rectangulo.X, rectangulo.Bottom - diametro, diametro, diametro, 90, 90);
        ruta.CloseFigure();

        return ruta;
    }
}
