using escuchadorQrTarjetas.Domain.Models;

namespace escuchadorQrTarjetas.Services.Communication;

public class AdminConexionesActivas
{
    private readonly Dictionary<string, ClienteActivo> _conexiones = new();
    private readonly object _lock = new();

    public void Registrar(string idEquipo, ClienteActivo cliente)
    {
        lock (_lock)
        {
            idEquipo = idEquipo.Trim();

            _conexiones[idEquipo] = cliente;

            Console.WriteLine(
                $"REGISTRADO [{idEquipo}] - TOTAL: {_conexiones.Count}"
            );
        }
    }

    public ClienteActivo? Obtener(string idEquipo)
    {
        lock (_lock)
        {
            idEquipo = idEquipo.Trim();

            Console.WriteLine(
                $"BUSCANDO [{idEquipo}] - TOTAL: {_conexiones.Count}"
            );

            return _conexiones.TryGetValue(idEquipo, out var cliente)
                ? cliente
                : null;
        }
    }

    public void Remover(string idEquipo)
    {
        lock (_lock)
        {
            _conexiones.Remove(idEquipo);
        }
    }

    public List<ClienteActivo> ObtenerTodas()
    {
        lock (_lock)
        {
            return _conexiones.Values.ToList();
        }
    }
}
