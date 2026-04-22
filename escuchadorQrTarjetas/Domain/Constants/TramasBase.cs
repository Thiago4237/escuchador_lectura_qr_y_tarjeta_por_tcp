using escuchadorQrTarjetas.Domain.Enums;

namespace escuchadorQrTarjetas.Domain.Constants;

/// <summary>
/// 
/// informacion general de los bytes usados en las tramas con 
/// las cuales el sistema funciona
/// 
/// <author>cristhian loaiza</author>
/// </summary>
public static class TramasBase
{
    // Inicio y fin de trama
    public static readonly byte[] InicioTrama = { 0x3C, 0x80 };
    public static readonly byte[] FinalTrama = { 0xEE, 0x3E };
    public static readonly byte[] SaltoFinalTrama = { 0x0D, 0x0A };

    // Respuestas
    public static readonly byte[] RespuestaNoConfigurada = { 0x00, 0x00 };
    public static readonly byte[] RespuestaDefecto = { 0x06, 0x06 };

    public static readonly byte[] InformacionNoValida = { 0x02, 0x02 };
    public static readonly byte[] QrPropioVencido = { 0x7E, 0x7E };
    public static readonly byte[] ActivarLector = { 0x06, 0xCE };
    public static readonly byte[] InactivandoLector = { 0x06, 0xFF };
    public static readonly byte[] RespuestaComandoAck = { 0x06, 0xAC };
    public static readonly byte[] ForzarCierrePuerta = { 0x06, 0x1B };
    public static readonly byte[] ForzarAperturaPuerta = { 0x06, 0x09 };
    public static readonly byte[] TarjetaNoValida = { 0x06, 0x06 };

    // Trama base construida
    public static readonly byte[] TramaBase = InicioTrama.Concat(RespuestaNoConfigurada).Concat(FinalTrama).ToArray();


    /// <summary>
    /// Identificadores de tipo de trama (byte[2])
    /// </summary>
    public static class Tipo
    {
        public const byte Comando = 0x40;
        public const byte CedulaTarjeta = 0x23;
        public const byte ActividadMinimo = 0x24; // >= este valor es RegistroActividad
    }

    /// <summary>
    /// Comandos específicos (byte[3] cuando byte[2] == Tipo.Comando)
    /// </summary>
    public static class Comando
    {
        public const byte EstadoLector = 0xCC;
        public const byte Ack = 0xAC;
        public const byte CierreAutomatico = 0x1D;
    }

    /// <summary>
    /// Identificadores de método de acceso (byte[3] en trama base) 
    /// </summary>
    public static class Acceso
    {
        public const byte Tarjeta = 0x54;
        public const byte Cedula = 0x43;
    }

    /// <summary>
    /// esta funcion se encarga de realizar la validacion de si ya acabo 
    /// la trama con los caracteres de cierre y los de salto de linea
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static bool EsFinDeTrama(List<byte> data)
    {
        int len = data.Count;
        if (len < 4) return false;

        return data[len - 4] == FinalTrama[0]       // 0xEE
            && data[len - 3] == FinalTrama[1]       // 0x3E
            && data[len - 2] == SaltoFinalTrama[0]  // 0x0D
            && data[len - 1] == SaltoFinalTrama[1]  // 0x0A
        ;
    }

    /// <summary>
    /// segun la opcion escogida retorna una de las trama de respuesta basica
    /// </summary>
    /// <param name="opcion"></param>
    /// <returns></returns>
    public static byte[] ObtenerRespuestaDirecta(int opcion)
    {
        return opcion switch
        {
            (int)EnumRespuestaObjetivo.forzarAperturaPuerta => ForzarAperturaPuerta, // no usda
            (int)EnumRespuestaObjetivo.informacionNoValida => InformacionNoValida,
            (int)EnumRespuestaObjetivo.qrPropioVencido => QrPropioVencido,
            (int)EnumRespuestaObjetivo.activarLector => ActivarLector,
            (int)EnumRespuestaObjetivo.inactivarLector => InactivandoLector,
            (int)EnumRespuestaObjetivo.forzarCierrePuerta => ForzarCierrePuerta,
            (int)EnumRespuestaObjetivo.tarjetaNoValida => TarjetaNoValida,
            (int)EnumRespuestaObjetivo.comandoAck => RespuestaComandoAck, // no se usa
            _ => RespuestaDefecto
        };
    }

}
