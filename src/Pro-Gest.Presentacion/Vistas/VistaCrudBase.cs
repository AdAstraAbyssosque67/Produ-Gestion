using System.ComponentModel;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Presentacion.Controles;

namespace Pro_Gest.Presentacion.Vistas;

/// <summary>
/// Esqueleto común de las vistas con registrar / editar / eliminar:
/// tarjeta de formulario arriba y grilla de solo lectura abajo.
/// Al elegir una fila, sus datos pasan al formulario y se habilitan Guardar cambios y Eliminar.
/// Las subclases solo declaran sus campos y llaman al servicio: no contienen reglas de negocio.
/// </summary>
[DesignerCategory("Code")]
internal abstract class VistaCrudBase<T> : UserControl where T : class, IEntidad
{
    private const int AlturaTitulo = 32;
    private const int AlturaFilaCampo = 62;
    private const int AlturaBotones = 46;
    private const int Separacion = 16;

    private readonly DataGridView _grilla = new();
    private readonly Button _btnRegistrar = FabricaControles.CrearBoton("Registrar", EstiloBoton.Primario);
    private readonly Button _btnEditar = FabricaControles.CrearBoton("Guardar cambios", EstiloBoton.Secundario);
    private readonly Button _btnEliminar = FabricaControles.CrearBoton("Eliminar", EstiloBoton.Peligro);
    private readonly Button _btnLimpiar = FabricaControles.CrearBoton("Limpiar", EstiloBoton.Secundario);

    private T? _seleccionado;

    /// <summary>Título de la tarjeta del formulario.</summary>
    protected abstract string TituloFormulario { get; }

    /// <summary>Lista observable que muestra la grilla (la del servicio, sin copias).</summary>
    protected abstract BindingList<T> Origen { get; }

    protected abstract void ConstruirCampos(CamposFormulario campos);

    protected abstract void ConfigurarColumnas(DataGridView grilla);

    protected abstract void CargarEnFormulario(T entidad);

    protected abstract void LimpiarFormulario();

    protected abstract ResultadoValidacion Registrar();

    protected abstract ResultadoValidacion Actualizar(T seleccionado);

    protected abstract ResultadoValidacion Eliminar(T seleccionado);

    /// <summary>Texto con artículo para la confirmación, por ejemplo: el producto 'Laptop'.</summary>
    protected abstract string Describir(T entidad);

    /// <summary>
    /// Cada subclase la llama al final de su constructor, cuando ya asignó sus servicios y controles.
    /// (Llamarla desde el constructor de esta clase usaría campos de la subclase aún sin inicializar.)
    /// </summary>
    protected void Inicializar()
    {
        SuspendLayout();
        BackColor = Tema.Fondo;

        var campos = new CamposFormulario();
        ConstruirCampos(campos);

        int filas = Math.Max(1, (campos.Items.Count + 1) / 2);
        int alturaTarjeta = 28 + AlturaTitulo + (filas * AlturaFilaCampo) + AlturaBotones + 8;

        var tarjetaFormulario = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tarjetaFormulario.Controls.Add(ConstruirInteriorFormulario(campos, filas));

        var tarjetaGrilla = new PanelTarjeta { Dock = DockStyle.Fill, Margin = new Padding(0) };
        ConfigurarGrilla();
        tarjetaGrilla.Controls.Add(_grilla);

        var raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Tema.Fondo,
            Margin = new Padding(0)
        };
        raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, alturaTarjeta));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, Separacion));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        raiz.Controls.Add(tarjetaFormulario, 0, 0);
        raiz.Controls.Add(tarjetaGrilla, 0, 2);

        Controls.Add(raiz);

        _btnRegistrar.Click += AlRegistrar;
        _btnEditar.Click += AlEditar;
        _btnEliminar.Click += AlEliminar;
        _btnLimpiar.Click += (_, _) => LimpiarSeleccionYFormulario();

        ActualizarEstadoBotones();
        ResumeLayout(true);
    }

    private Control ConstruirInteriorFormulario(CamposFormulario campos, int filas)
    {
        var titulo = new Label
        {
            Text = TituloFormulario,
            Font = Tema.FuenteTarjetaTitulo,
            ForeColor = Tema.TextoPrincipal,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        // Dos columnas de campos; cada fila mide lo mismo.
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = filas,
            Margin = new Padding(0)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        for (int fila = 0; fila < filas; fila++)
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, AlturaFilaCampo));

        for (int i = 0; i < campos.Items.Count; i++)
        {
            var (etiqueta, control) = campos.Items[i];
            tabla.Controls.Add(FabricaControles.CrearCampo(etiqueta, control), i % 2, i / 2);
        }

        var botones = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };

        foreach (var boton in new[] { _btnRegistrar, _btnEditar, _btnEliminar, _btnLimpiar })
        {
            boton.Margin = new Padding(0, 6, 10, 0);
            botones.Controls.Add(boton);
        }

        var interior = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Margin = new Padding(0)
        };
        interior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        interior.RowStyles.Add(new RowStyle(SizeType.Absolute, AlturaTitulo));
        interior.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        interior.RowStyles.Add(new RowStyle(SizeType.Absolute, AlturaBotones));
        interior.Controls.Add(titulo, 0, 0);
        interior.Controls.Add(tabla, 0, 1);
        interior.Controls.Add(botones, 0, 2);

        return interior;
    }

    private void ConfigurarGrilla()
    {
        _grilla.Dock = DockStyle.Fill;
        FabricaControles.EstilizarGrilla(_grilla);
        ConfigurarColumnas(_grilla);

        // Al enlazar, el DataGridView selecciona la primera fila por su cuenta:
        // se limpia la selección para que el formulario arranque vacío.
        _grilla.DataBindingComplete += (_, e) =>
        {
            if (e.ListChangedType == ListChangedType.Reset)
                _grilla.ClearSelection();
        };

        // Se enlaza la lista real (no una copia) para que la grilla se refresque sola.
        _grilla.DataSource = Origen;
        _grilla.ClearSelection();
        _grilla.SelectionChanged += AlCambiarSeleccionGrilla;
    }

    private void AlCambiarSeleccionGrilla(object? sender, EventArgs e)
    {
        var elegido = _grilla.SelectedRows.Count > 0
            ? _grilla.SelectedRows[0].DataBoundItem as T
            : null;

        if (elegido is null)
        {
            // Si ya no había nada elegido, no se toca lo que el usuario esté escribiendo.
            if (_seleccionado is null)
                return;

            _seleccionado = null;
            LimpiarFormulario();
        }
        else
        {
            _seleccionado = elegido;
            CargarEnFormulario(elegido);
        }

        ActualizarEstadoBotones();
    }

    private void AlRegistrar(object? sender, EventArgs e)
    {
        if (!ResultadoCorrecto(Registrar(), "No se pudo registrar"))
            return;

        LimpiarSeleccionYFormulario();
    }

    private void AlEditar(object? sender, EventArgs e)
    {
        if (_seleccionado is null)
            return;

        if (!ResultadoCorrecto(Actualizar(_seleccionado), "No se pudieron guardar los cambios"))
            return;

        LimpiarSeleccionYFormulario();
    }

    private void AlEliminar(object? sender, EventArgs e)
    {
        if (_seleccionado is null)
            return;

        bool confirmado = Mensajes.Confirmar(
            this, "Confirmar eliminación", $"¿Eliminar {Describir(_seleccionado)}? Esta acción no se puede deshacer.");
        if (!confirmado)
            return;

        if (!ResultadoCorrecto(Eliminar(_seleccionado), "No se pudo eliminar"))
            return;

        LimpiarSeleccionYFormulario();
    }

    /// <summary>Si hay errores, los muestra todos juntos y devuelve false.</summary>
    private bool ResultadoCorrecto(ResultadoValidacion resultado, string titulo)
    {
        if (resultado.EsValido)
            return true;

        Mensajes.MostrarErrores(this, titulo, resultado.Errores);
        return false;
    }

    private void LimpiarSeleccionYFormulario()
    {
        _grilla.CurrentCell = null;
        _grilla.ClearSelection();
        _seleccionado = null;
        LimpiarFormulario();
        ActualizarEstadoBotones();
    }

    private void ActualizarEstadoBotones()
    {
        bool haySeleccion = _seleccionado is not null;

        // Con una fila elegida se edita o elimina; sin ella solo se registra.
        _btnRegistrar.Enabled = !haySeleccion;
        _btnEditar.Enabled = haySeleccion;
        _btnEliminar.Enabled = haySeleccion;
    }
}
