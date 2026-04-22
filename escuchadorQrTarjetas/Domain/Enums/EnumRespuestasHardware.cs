namespace escuchadorQrTarjetas.Domain.Enums;

/// <summary>
/// Codigos con los que se responde al lector para que este valide y tome decicion
/// <author>cristhian loaiza</author>
/// </summary>
public enum EnumRespuestasHardware : byte
{
    ACERQUE_TARJETA = 0x1A,

    INGRESO_AUTORIZADO = 0x01,
    INGRESO_DENEGADO = 0x02,

    SALIDA_AUTORIZADA = 0x03,
    SALIDA_NO_AUTORIZADA = 0x04,
    
    ACCESO_AUTORIZADO = 0x05,
    ACCESO_NO_AUTORIZADO = 0x06,
    
    REGISTRO_AUTORIZADO = 0x07,
    REGISTRO_NO_AUTORIZADO = 0x08,
    
    PUERTA_ABIERTA = 0x09,
    PUERTA_CERRADA = 0x1B,
    
    PARQUEADERO_SIN_CUPO = 0x1C,
    
    QR_EXPIRADO = 0X7E,

    COMPROBANDO_COMUNICACION = 0xCC,
    CONEXION_OK = 0xCE,

    CONSUMO_AUTORIZADO = 0x1E,
    CONSUMO_NO_AUTORIZADO = 0x1F,

    PREGUNTA_ACCION = 0x1D,
    SUPERVICION = 0xAC,
    FUERA_DE_SERVICIO = 0xFF,
    DISPLAY_LIBRE = 0x2A,
    LIMPIAR_LCD = 0xDC,

    TEST = 0xBB

}