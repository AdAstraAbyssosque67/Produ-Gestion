using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;

namespace Pro_Gest.Presentacion.Controles;

/// <summary>
/// Gráfico de columnas con los importes de las últimas ventas. Es el ÚNICO archivo que usa LiveCharts:
/// si algún día cambia la librería, solo hay que tocar este.
/// </summary>
internal sealed class GraficoImportes : UserControl
{
    private readonly CartesianChart _grafico = new();
    private readonly Label _lblVacio = new();

    public GraficoImportes()
    {
        _grafico.Dock = DockStyle.Fill;

        _lblVacio.Dock = DockStyle.Fill;
        _lblVacio.Text = "Sin ventas para mostrar";
        _lblVacio.ForeColor = Tema.TextoSecundario;
        _lblVacio.TextAlign = ContentAlignment.MiddleCenter;

        // Solo uno de los dos está visible a la vez.
        Controls.Add(_grafico);
        Controls.Add(_lblVacio);

        Mostrar(Array.Empty<(string Etiqueta, double Valor)>());
    }

    public void Mostrar(IReadOnlyList<(string Etiqueta, double Valor)> datos)
    {
        bool hayDatos = datos.Count > 0;
        _grafico.Visible = hayDatos;
        _lblVacio.Visible = !hayDatos;

        if (!hayDatos)
            return;

        _grafico.Series = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = datos.Select(d => d.Valor).ToArray(),
                Fill = new SolidColorPaint(new SKColor(43, 162, 76))
            }
        };

        _grafico.XAxes = new Axis[]
        {
            new Axis { Labels = datos.Select(d => d.Etiqueta).ToArray() }
        };
    }
}
