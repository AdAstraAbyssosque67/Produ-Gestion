namespace Pro_Gest.Presentacion.Controles;

/// <summary>Estilos de botón de la aplicación.</summary>
internal enum EstiloBoton
{
    Primario,
    Secundario,
    Peligro
}

/// <summary>
/// Crea controles con la apariencia común de la aplicación, para no repetir
/// colores y estilos en cada vista. Los colores salen de la clase Tema.
/// </summary>
internal static class FabricaControles
{
    private static readonly Color RojoPeligro = Color.FromArgb(192, 57, 43);
    private static readonly Color FondoDeshabilitado = Color.FromArgb(236, 237, 240);
    private static readonly Color TextoDeshabilitado = Color.FromArgb(150, 155, 162);

    public static Label CrearEtiqueta(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        ForeColor = Tema.TextoSecundario
    };

    public static TextBox CrearTexto(int longitudMaxima = 100) => new()
    {
        MaxLength = longitudMaxima,
        BorderStyle = BorderStyle.FixedSingle
    };

    /// <summary>Lista desplegable cerrada: el usuario solo puede elegir, no escribir.</summary>
    public static ComboBox CrearCombo() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.White
    };

    /// <summary>Campo numérico que no admite valores negativos desde la interfaz (Negocio sigue validando).</summary>
    public static NumericUpDown CrearNumero(int decimales, decimal maximo = 1_000_000m) => new()
    {
        DecimalPlaces = decimales,
        Minimum = 0,
        Maximum = maximo,
        TextAlign = HorizontalAlignment.Right
    };

    public static Button CrearBoton(string texto, EstiloBoton estilo)
    {
        Color fondo, textoColor, borde;

        switch (estilo)
        {
            case EstiloBoton.Primario:
                fondo = Tema.Acento;
                textoColor = Color.White;
                borde = Tema.Acento;
                break;
            case EstiloBoton.Peligro:
                fondo = Color.White;
                textoColor = RojoPeligro;
                borde = RojoPeligro;
                break;
            default:
                fondo = Color.White;
                textoColor = Tema.TextoPrincipal;
                borde = Tema.Borde;
                break;
        }

        var boton = new Button
        {
            Text = texto,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Size = new Size(130, 34)
        };
        boton.FlatAppearance.BorderSize = 1;

        // Un botón deshabilitado se ve apagado: sin esto, el primario seguiría verde y parecería activo.
        void AplicarColores()
        {
            if (boton.Enabled)
            {
                boton.BackColor = fondo;
                boton.ForeColor = textoColor;
                boton.FlatAppearance.BorderColor = borde;
            }
            else
            {
                boton.BackColor = FondoDeshabilitado;
                boton.ForeColor = TextoDeshabilitado;
                boton.FlatAppearance.BorderColor = Tema.Borde;
            }
        }

        boton.EnabledChanged += (_, _) => AplicarColores();
        AplicarColores();

        return boton;
    }

    /// <summary>
    /// Celda con la etiqueta arriba y el control debajo, que se estira al ancho de la celda.
    /// </summary>
    public static Control CrearCampo(string etiqueta, Control control)
    {
        var celda = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 16, 0)
        };

        var rotulo = CrearEtiqueta(etiqueta);
        rotulo.Location = new Point(0, 0);

        control.Location = new Point(0, 22);
        control.Width = celda.Width;   // Se ancla a ambos lados: crece con la celda.
        control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        celda.Controls.Add(rotulo);
        celda.Controls.Add(control);

        return celda;
    }

    /// <summary>Columna de texto enlazada a una propiedad. Las grillas no se ordenan (BindingList no lo soporta).</summary>
    public static DataGridViewTextBoxColumn Columna(
        string cabecera, string propiedad, float peso, string? formato = null, bool alinearDerecha = false)
    {
        var estilo = new DataGridViewCellStyle();

        if (formato is not null)
            estilo.Format = formato;

        if (alinearDerecha)
            estilo.Alignment = DataGridViewContentAlignment.MiddleRight;

        return new DataGridViewTextBoxColumn
        {
            HeaderText = cabecera,
            DataPropertyName = propiedad,
            FillWeight = peso,
            DefaultCellStyle = estilo,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
    }

    /// <summary>Estilo común de las grillas: solo lectura, fila completa y sin bordes verticales.</summary>
    public static void EstilizarGrilla(DataGridView grilla)
    {
        grilla.AutoGenerateColumns = false;
        grilla.AllowUserToAddRows = false;
        grilla.AllowUserToDeleteRows = false;
        grilla.AllowUserToResizeRows = false;
        grilla.ReadOnly = true;   // Todo cambio pasa por el formulario y, por tanto, por las validaciones.
        grilla.MultiSelect = false;
        grilla.RowHeadersVisible = false;
        grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grilla.BorderStyle = BorderStyle.None;
        grilla.BackgroundColor = Tema.Tarjeta;
        grilla.EnableHeadersVisualStyles = false;
        grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grilla.GridColor = Tema.Borde;
        grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grilla.ColumnHeadersHeight = 38;
        grilla.RowTemplate.Height = 34;

        grilla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.TextoSecundario,
            Font = Tema.FuenteEncabezadoGrilla,
            SelectionBackColor = Tema.Tarjeta,
            SelectionForeColor = Tema.TextoSecundario,
            Padding = new Padding(6, 0, 0, 0)
        };

        grilla.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Tema.Tarjeta,
            ForeColor = Tema.TextoPrincipal,
            SelectionBackColor = Tema.SeleccionGrilla,
            SelectionForeColor = Tema.TextoPrincipal,
            Padding = new Padding(6, 0, 0, 0)
        };
    }
}
