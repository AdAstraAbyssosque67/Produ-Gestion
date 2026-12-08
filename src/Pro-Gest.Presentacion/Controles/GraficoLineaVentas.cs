using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;

namespace Pro_Gest.Presentacion.Controles;

// Línea con las ventas de cada día (verde). Junto con GraficoBarrasVentas es lo único que usa LiveCharts.
internal sealed class GraficoLineaVentas : UserControl
{
    private readonly CartesianChart _grafico = new();
    private readonly Label _lblMensaje = new();

    public GraficoLineaVentas()
    {
        BackColor = Color.White;

        _grafico.Dock = DockStyle.Fill;

        _lblMensaje.Dock = DockStyle.Fill;
        _lblMensaje.ForeColor = Tema.TextoSecundario;
        _lblMensaje.TextAlign = ContentAlignment.MiddleCenter;

        Controls.Add(_grafico);
        Controls.Add(_lblMensaje);

        Mostrar(Array.Empty<string>(), Array.Empty<double>(), "Sin datos");
    }

    // Con mensaje no nulo se oculta el gráfico y se muestra ese texto en su lugar.
    public void Mostrar(string[] etiquetas, double[] valores, string? mensaje)
    {
        if (mensaje is not null)
        {
            _grafico.Visible = false;
            _lblMensaje.Visible = true;
            _lblMensaje.Text = mensaje;
            return;
        }

        _lblMensaje.Visible = false;
        _grafico.Visible = true;

        _grafico.Series = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = valores,
                Fill = null,
                LineSmoothness = 0,
                Stroke = new SolidColorPaint(ConvertirColor(Tema.Acento)) { StrokeThickness = 3 }
            }
        };

        _grafico.XAxes = new Axis[] { new Axis { Labels = etiquetas } };
    }

    private static SKColor ConvertirColor(Color color) => new(color.R, color.G, color.B);
}
