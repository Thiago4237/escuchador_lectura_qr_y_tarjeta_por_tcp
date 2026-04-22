namespace escuchadorQrTarjetas.Domain.Enums;

public enum EnumRespuestasSolicitud
{
    //--------------------------------------
    ACCESO_CONCEDIDO                    = 0,
    LECTOR_INACTIVO                     = 1,
    TARJETA_NO_REGISTRADA               = 2,
    TARJETA_INACTIVA                    = 3,
    SIN_ACCESO_A_DEPENDENCIA            = 4,
    SIN_ACCESO_PARA_EL_DIA              = 5,
    SIN_ACCESO_PARA_LA_HORA             = 6,
    DOBLE_SALIDA                        = 7,
    DOBLE_ENTRADA                       = 8,
    SALIDA_AUTORIZADA                   = 9,
    SALIDA_NO_AUTORIZADA                = 10,
    ACCESO_AUTORIZADO                   = 11,
    ACCESO_NO_AUTORIZADO                = 12,
    //--------------------------------------
    PRESTAMO_DE_MATERIAL_AUTORIZADO     = 13,
    PRESTAMO_DE_MATERIAL_NO_AUTORIZADO  = 14,
    ENTREGA_DE_MATERIAL_AUTORIZADO      = 15,
    ENTREGA_DE_MATERIAL_NO_AUTORIZADO   = 16,
    //--------------------------------------
    PUERTA_ABIERTA                      = 17,
    PUERTA_CERRADA                      = 18,
    PARQUEADERO_SIN_CUPO                = 19,
    //--------------------------------------
    CONSUMO_AUTORIZADO                  = 20,
    CONSUMO_NO_AUTORIZADO               = 21
}
