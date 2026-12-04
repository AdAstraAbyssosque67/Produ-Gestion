// VistaDashboard.cs
namespace Pro_Gest.Presentacion;

// Marcador de posición: aquí irán las tarjetas y gráficos del dashboard (fase posterior).
public class VistaDashboard : UserControl
{
    public VistaDashboard()
    {
        BackColor = Tema.Fondo;

        var tarjeta = new PanelTarjeta { Dock = DockStyle.Top, Height = 120 };
        tarjeta.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "Las tarjetas y gráficos del dashboard llegarán en una fase posterior.",
            Font = Tema.FuenteMenu,
            ForeColor = Tema.TextoSecundario,
            TextAlign = ContentAlignment.MiddleLeft
        });

        Controls.Add(tarjeta);
    }
}