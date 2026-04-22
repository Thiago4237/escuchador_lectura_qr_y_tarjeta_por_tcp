using escuchadorQrTarjetas.Domain.Enums;

namespace escuchadorQrTarjetas.Interfaces;

public interface IMapeoUsoEnum
{
    EnumRespuestasSolicitud ParsearEnumRespuestaSolicitud(string? dato);
    EnumEstadoLector ParsearEnumEstadoLector(string? dato);
    EnumForzadoPuerta ParsearEnumForzadoPuerta(string? dato);
}
