using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Ajustes de la aplicación (en memoria): nombre del negocio y umbral de stock bajo.
/// Solo un administrador puede cambiarlos.
/// </summary>
public class ServicioConfiguracion
{
    public const string NombreNegocioPredeterminado = "Gestión de Productos";
    public const int UmbralStockBajoPredeterminado = 5;
    public const int LongitudMaximaNombre = 40;
    public const int UmbralMaximo = 100_000;

    private readonly IAuditor _auditor;
    private readonly SesionUsuario _sesion;

    public ServicioConfiguracion(IAuditor auditor, SesionUsuario sesion)
    {
        ArgumentNullException.ThrowIfNull(auditor);
        ArgumentNullException.ThrowIfNull(sesion);

        _auditor = auditor;
        _sesion = sesion;
    }

    public string NombreNegocio { get; private set; } = NombreNegocioPredeterminado;

    /// <summary>Un producto con este stock o menos se considera "con poco stock".</summary>
    public int UmbralStockBajo { get; private set; } = UmbralStockBajoPredeterminado;

    /// <summary>Se dispara cuando se guarda una configuración nueva, para que la interfaz se actualice.</summary>
    public event EventHandler? Cambio;

    public ResultadoValidacion Guardar(string nombreNegocio, int umbralStockBajo)
    {
        if (!_sesion.EsAdministrador)
            return ResultadoValidacion.Fallido("Solo un administrador puede cambiar la configuración.");

        var errores = new List<string>();
        string nombre = (nombreNegocio ?? string.Empty).Trim();

        if (nombre.Length == 0)
            errores.Add("El nombre del negocio es obligatorio.");
        else if (nombre.Length > LongitudMaximaNombre)
            errores.Add($"El nombre del negocio no puede superar los {LongitudMaximaNombre} caracteres.");

        if (umbralStockBajo < 0 || umbralStockBajo > UmbralMaximo)
            errores.Add($"El umbral de stock bajo debe estar entre 0 y {UmbralMaximo}.");

        if (errores.Count > 0)
            return new ResultadoValidacion(errores);

        NombreNegocio = nombre;
        UmbralStockBajo = umbralStockBajo;

        _auditor.Registrar(AccionAuditoria.Modificacion, "Configuración", null,
            $"Negocio '{nombre}' | umbral de stock bajo {umbralStockBajo}");

        Cambio?.Invoke(this, EventArgs.Empty);

        return ResultadoValidacion.Exitoso();
    }
}
