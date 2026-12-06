namespace Pro_Gest.Presentacion.Controles;

/// <summary>Pequeño cuadro de diálogo que pide un texto corto (por ejemplo, el motivo de una anulación).</summary>
internal static class DialogoMotivo
{
    /// <summary>Devuelve el texto escrito, o null si el usuario cancela.</summary>
    public static string? Solicitar(IWin32Window propietario, string titulo, string pregunta)
    {
        using var formulario = new Form
        {
            Text = titulo,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = Tema.Fondo,
            ClientSize = new Size(420, 196)
        };

        var etiqueta = new Label
        {
            Text = pregunta,
            AutoSize = false,
            ForeColor = Tema.TextoPrincipal
        };
        etiqueta.SetBounds(20, 16, 380, 40);

        var caja = FabricaControles.CrearTexto(200);
        caja.Multiline = true;
        caja.SetBounds(20, 60, 380, 70);

        var aceptar = FabricaControles.CrearBoton("Aceptar", EstiloBoton.Primario);
        aceptar.DialogResult = DialogResult.OK;
        aceptar.SetBounds(200, 146, 95, 34);

        var cancelar = FabricaControles.CrearBoton("Cancelar", EstiloBoton.Secundario);
        cancelar.DialogResult = DialogResult.Cancel;
        cancelar.SetBounds(305, 146, 95, 34);

        formulario.Controls.Add(etiqueta);
        formulario.Controls.Add(caja);
        formulario.Controls.Add(aceptar);
        formulario.Controls.Add(cancelar);
        formulario.AcceptButton = aceptar;
        formulario.CancelButton = cancelar;

        return formulario.ShowDialog(propietario) == DialogResult.OK
            ? caja.Text.Trim()
            : null;
    }
}
