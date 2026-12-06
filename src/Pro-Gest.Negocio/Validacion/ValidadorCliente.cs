using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Validacion;

/// <summary>Reglas de negocio de un cliente.</summary>
public class ValidadorCliente
{
    private readonly IRepositorioClientes _clientes;

    public ValidadorCliente(IRepositorioClientes clientes)
    {
        ArgumentNullException.ThrowIfNull(clientes);
        _clientes = clientes;
    }

    public ResultadoValidacion Validar(Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        var errores = new List<string>();
        string nombre = (cliente.Name ?? string.Empty).Trim();
        string documento = (cliente.Document ?? string.Empty).Trim();
        string correo = (cliente.Email ?? string.Empty).Trim();

        if (nombre.Length == 0)
            errores.Add("El nombre del cliente es obligatorio.");

        if (documento.Length == 0)
        {
            errores.Add("El documento de identificación es obligatorio.");
        }
        else if (_clientes.Items.Any(c => c.Id != cliente.Id &&
                     string.Equals(c.Document.Trim(), documento, StringComparison.OrdinalIgnoreCase)))
        {
            errores.Add($"Ya existe un cliente con el documento '{documento}'.");
        }

        // El correo es opcional, pero si se escribe debe tener un formato válido.
        if (correo.Length > 0 && !EsCorreoValido(correo))
            errores.Add("El correo electrónico no tiene un formato válido.");

        return new ResultadoValidacion(errores);
    }

    private static bool EsCorreoValido(string correo)
    {
        if (correo.Contains(' '))
            return false;

        string[] partes = correo.Split('@');

        return partes.Length == 2
            && partes[0].Length > 0
            && partes[1].Contains('.')
            && !partes[1].StartsWith('.')
            && !partes[1].EndsWith('.');
    }
}
