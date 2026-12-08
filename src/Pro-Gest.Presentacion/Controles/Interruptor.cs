using System.Drawing.Drawing2D;

namespace Pro_Gest.Presentacion.Controles;

// Interruptor deslizante (encendido / apagado), como el de "Privacidad" del panel.
internal sealed class Interruptor : Control
{
    private bool _activo;

    public Interruptor()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        BackColor = Tema.Fondo;
        Size = new Size(44, 24);
    }

    public event EventHandler? ActivoCambiado;

    public bool Activo
    {
        get => _activo;
        set
        {
            if (_activo == value)
                return;

            _activo = value;
            Invalidate();
            ActivoCambiado?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override void OnClick(EventArgs e)
    {
        Activo = !Activo;
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var pista = new Rectangle(1, 1, Width - 3, Height - 3);
        using (var ruta = Redondeo.Crear(pista, pista.Height / 2))
        using (var relleno = new SolidBrush(_activo ? Tema.Acento : Color.FromArgb(160, 163, 168)))
            g.FillPath(relleno, ruta);

        int diametro = pista.Height - 4;
        int x = _activo ? pista.Right - diametro - 2 : pista.X + 2;
        using var perilla = new SolidBrush(Color.White);
        g.FillEllipse(perilla, x, pista.Y + 2, diametro, diametro);
    }
}
