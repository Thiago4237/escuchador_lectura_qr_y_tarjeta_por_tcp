namespace escuchadorQrTarjetas.Domain.Enums;

public enum EnumRespuestaObjetivo
{
    noValido = -1,
    informacionNoValida = 1,
    qrPropioVencido = 2,
    activarLector = 3,
    inactivarLector = 4,
    comandoAck = 5,
    forzarCierrePuerta = 6,
    forzarAperturaPuerta = 7,
    tarjetaNoValida = 8,
    validacionAcceso = 9
}
