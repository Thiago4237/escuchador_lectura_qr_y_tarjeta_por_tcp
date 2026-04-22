namespace escuchadorQrTarjetas.Domain.Enums;

/// <summary>
/// tipo de identificacion usada al momento de 
/// validar el ingreso
/// 
/// la identificacion del tipo se basa en datos leidos
/// cedula empieza con "C", tarjeta con "T" y los qr son por tamaño de trama
/// 
/// <author>cristhian loaiza</author>
/// </summary>
public enum EnumMetodoAcceso
{
    TARJETA,
    CEDULA,
    QR,
    CUFE
}
