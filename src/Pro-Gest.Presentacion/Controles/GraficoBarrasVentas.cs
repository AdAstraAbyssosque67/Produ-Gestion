using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;

namespace Pro_Gest.Presentacion.Controles;

// 
// Columnas por día con dos series: ventas completadas (verde) y anuladas (turquesa).
// Junto con GraficoLineaVentas es lo único que usa LiveCharts.
// 
internal sealed class GraficoBarrasVentas : UserControl
{
    private readonly CartesianChart _grafico = new();
    private readonly Label _lblMensaje = new();
    private readonly Leyenda _leyenda = new();

    public GraficoBarrasVentas()
    {
        BackColor = Color.White;

        _grafico.Dock = DockStyle.Fill;

        _lblMensaje.Dock = DockStyle.Fill;
        _lblMensaje.ForeColor = Tema.TextoSecundario;
        _lblMensaje.TextAlign = ContentAlignment.MiddleCenter;

        _leyenda.Dock = DockStyle.Bottom;
        _leyenda.Establecer(("Ventas", Tema.Acento), ("Anuladas", Tema.Turquesa));

        // Orden de acoplamiento: el Fill primero y el Bottom después.
        Controls.Add(_grafico);
        Controls.Add(_lblMensaje);
        Controls.Add(_leyenda);

        Mostrar(Array.Empty<string>(), Array.Empty<double>(), Array.Empty<double>(), "Sin datos");
    }

    // Con mensaje no nulo se oculta el gráfico y se muestra ese texto en su lugar.
    public void Mostrar(string[] etiquetas, double[] ventas, double[] anuladas, string? mensaje)
    {
        if (mensaje is not null)
        {
            _grafico.Visible = false;
            _leyenda.Visible = false;
            _lblMensaje.Visible = true;
            _lblMensaje.Text = mensaje;
            return;
        }

        _lblMensaje.Visible = false;
        _grafico.Visible = true;
        _leyenda.Visible = true;

        _grafico.Series = new ISeries[]
        {
            new ColumnSeries<double> { Values = ventas, Fill = new SolidColorPaint(ConvertirColor(Tema.Acento)) },
            new ColumnSeries<double> { Values = anuladas, Fill = new SolidColorPaint(ConvertirColor(Tema.Turquesa)) }
        };

        _grafico.XAxes = new Axis[] { new Axis { Labels = etiquetas } };
    }

    private static SKColor ConvertirColor(Color color) => new(color.R, color.G, color.B);
}
