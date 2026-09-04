using escuchadorQrTarjetas.Domain.Enums;
using escuchadorQrTarjetas.Domain.Models;

namespace escuchadorQrTarjetas.Interfaces;

/// <summary>
/// contratos de las actividades que se realizar en
/// la base de datos
/// </summary>
public interface IDatabaseService
{
    Task<EnumEstadoLector> ObtenerEstadoLectorAsync(string ip);
    Task<EnumForzadoPuerta> ObtenerEstadoForzadoAsync(string ip);
    Task<RespuestaPlActividad> ValidarAccesoTarjetaAsync(string tipo, string ip, string serial, string cufe);
    Task<string> ObtenerPuertoSocketAsync();
    Task<string> ObtenerPuertoComandosAsync();
}
