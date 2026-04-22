namespace escuchadorQrTarjetas.Domain.Enums;

/// <summary>
/// esta enumeracion tiene como tal los posibles 
/// objetivos que ha de tener la trama recibida
/// </summary>
public enum EnumObjetivoTrama
{
    ESTADO_LECTOR,
    COMANDO_ACK,
    CIERRE_AUTOMATICO,
    CEDULA_O_TARJETA,
    REGISTRO_ACTIVIDAD,
    OTRO
}
