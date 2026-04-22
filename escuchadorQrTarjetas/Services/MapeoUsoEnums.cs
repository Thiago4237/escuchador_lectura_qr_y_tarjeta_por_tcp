using escuchadorQrTarjetas.Domain.Enums;
using escuchadorQrTarjetas.Interfaces;

namespace escuchadorQrTarjetas.Services;

/// <summary>
/// esta clase es destinada para retornar el valor de las enumeraciones segun el dato recibido
/// </summary>
internal class MapeoUsoEnums : IMapeoUsoEnum
{
    /// <summary>
    /// esta funcion se encarga de parsear la respuesta de la solicitud 
    /// dada por los pls a la enumeracion de respuesta de solicitud
    /// </summary>
    /// <param name="dato"></param>
    /// <returns></returns>
    public EnumRespuestasSolicitud ParsearEnumRespuestaSolicitud(string? dato)
    {
        if (int.TryParse(dato, out var codigo) && Enum.IsDefined(typeof(EnumRespuestasSolicitud), codigo))
        {
            return (EnumRespuestasSolicitud)codigo;
        }

        return EnumRespuestasSolicitud.ACCESO_NO_AUTORIZADO;
    }

    /// <summary>
    /// esta funcion recibe el valor en string del estado del lecto y lo mapea al codigo de la enumeracion 
    /// </summary>
    /// <param name="dato"></param>
    /// <returns></returns>
    public EnumEstadoLector ParsearEnumEstadoLector(string? dato)
    {
        if (!string.IsNullOrEmpty(dato) && int.TryParse(dato, out var codigo))
        {
            return codigo == 0 ? EnumEstadoLector.ACTIVO : EnumEstadoLector.INACTIVO;
        }
        
        return EnumEstadoLector.INACTIVO;
    }

    /// <summary>
    /// esta funcion se encarga de realizar el parseo del valor en string al 
    /// valor que le corresponde segun la enumeracion 
    /// </summary>
    /// <param name="dato"></param>
    /// <returns></returns>
    public EnumForzadoPuerta ParsearEnumForzadoPuerta(string? dato)
    {
        if (!string.IsNullOrEmpty(dato) && int.TryParse(dato, out var codigo))
        {
            return codigo == 0 ? EnumForzadoPuerta.FORZADO_PUERTA_CERRADA : EnumForzadoPuerta.FORZADO_PUERTA_ABIERTA;
        }

        return EnumForzadoPuerta.FORZADO_PUERTA_CERRADA;
    }

}
