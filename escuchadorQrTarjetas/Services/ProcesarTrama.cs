using escuchadorQrTarjetas.Domain.Constants;
using escuchadorQrTarjetas.Domain.Enums;
using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services;

/// <summary>
/// procesa la trama en bytes y retorna un modelo mas facil de 
/// manejar con la informacion necesaria para lograr un control 
/// completo sacando el maximo provecho
/// </summary>
public class ProcesarTrama : IProcesarTrama
{

    private readonly ManejoQr _manejoQr;
    private readonly IEncrypterService _encriptar;

    public ProcesarTrama(ManejoQr settings, IEncrypterService encriptar)
    {
        _manejoQr = settings;
        _encriptar = encriptar;
    }

    /// <summary>
    /// esta funcion se encarga de organizar la informacion de la trama 
    /// leida para mapearla en el modelo o entidad
    /// </summary>
    /// <param name="trama"></param>
    /// <param name="ip"></param>
    /// <returns></returns>
    public LecturaDispositivo Parsear(byte[] trama, string ip)
    {
        // validacion de informacion en null
        ArgumentNullException.ThrowIfNull(trama);
        ArgumentNullException.ThrowIfNull(ip);

        // datos basicos de la trama 
        var longitud = trama.Length;
        var cuerpo = ExtraerCuerpoTrama(trama);
        var tramaUtf8 = Encoding.UTF8.GetString(cuerpo);

        // validaciones de tipo de lectura realizada 
        var esQrPropio = longitud == 51;
        var esQrDian = _manejoQr.UsoDeQrCufe.ToUpper().Equals(Acronimos.Si) && longitud == 107 && tramaUtf8.ToUpper().Contains(Acronimos.Cufe);
        var esBase = !esQrPropio && !esQrDian;

        // variables con valores por defecto
        var cufe = Acronimos.NoAplica;
        var valido = true;
        var mensajeApoyo = "";

        // si se trata del qr dian se obtiene el cufe y se organiza el valor default de cedula
        if (esQrDian)
        {
            cufe = ExtraerCufeDian(tramaUtf8);
            trama = ConstruirTramaCedula(_manejoQr.DocumentoPersonaCufe);
            tramaUtf8 = Encoding.UTF8.GetString(ExtraerCuerpoTrama(trama));
        }
        // si es qr recisa se realizan procesos de control de informacion (AES)
        else if (esQrPropio)
        {
            (tramaUtf8, valido, mensajeApoyo) = ProcesarQrPropio(tramaUtf8);

            if (valido)
            {
                trama = ConstruirTramaCedula(tramaUtf8);
                tramaUtf8 = $"C{tramaUtf8}";
            }
        }

        // cuando se lee tarjeta o cedula este trae el valor de inicio clave, se llama el decriptado de dato
        if (tramaUtf8.ToUpper().StartsWith(Acronimos.IndicativoTarjeta) || (tramaUtf8.ToUpper().StartsWith(Acronimos.IndicativoCedula) && !tramaUtf8.ToUpper().StartsWith(Acronimos.Cufe)))
        {
            (tramaUtf8, valido, mensajeApoyo) = DecodificarNumeroTarjetaCedula(trama);
        }

        longitud = trama.Length;

        if (longitud > 51 && !esQrDian)
        {
            valido = false;
        }

        return new LecturaDispositivo
        {
            Fecha = DateTime.UtcNow,
            IpLector = ip,
            Trama = trama,
            TramaUtf8 = tramaUtf8,
            LongitudTrama = longitud,
            EsTramaQrPropio = esQrPropio,
            EsTramaQrDian = esQrDian,
            EsTramaBase = esBase,
            MetodoAcceso = ExtraerMetodoAcceso(trama, longitud, esQrDian, esQrPropio, esBase),
            EstadoTrama = ExtraerObjetivoTrama(trama, longitud),
            Cufe = cufe,
            LecturaValida = valido,
            MensajeApoyo = mensajeApoyo
        };
    }

    /// <summary>
    /// cuando la lectura realizada es de un qr propio se realiza el proceso 
    /// de validacion de expiracion y de informacion encriptada valida
    /// </summary>
    /// <param name="trama"></param>
    /// <returns></returns>
    private (string tramaUtf, bool valido, string mensajeApoyo) ProcesarQrPropio(string trama)
    {

        var informacionEncriptada = _encriptar.Decrypt(trama);

        if (string.IsNullOrWhiteSpace(informacionEncriptada))
        {
            return (Acronimos.NoAplica, false, LecturaDeDatos.QrExpirado);
        }

        var datosQr = informacionEncriptada?.Trim().Split(',');

        // valido solo si tiene 3 datos
        if (datosQr?.Length != 3)
        {
            return (Acronimos.NoAplica, false, $"{LecturaDeDatos.TramaQrNoValida} {informacionEncriptada}");
        }

        // valido si el documento es numerico y de maximo 12 digitos
        if (!Regex.IsMatch(datosQr[0], @"^\d{1,12}$"))
        {
            return (Acronimos.NoAplica, false, $"{LecturaDeDatos.CedulaQrNoValida} -- {datosQr[0]}");
        }

        bool qrInvitado = (datosQr?[2] == "INV");
        if (qrInvitado)
        {
            datosQr?[2] = "00:00:00";
        }

        // parsear fecha
        if (!DateTime.TryParseExact($"{datosQr[1]} {datosQr[2]}", "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaQr))
        {
            return (Acronimos.NoAplica, false, LecturaDeDatos.FechaQrNoValida);
        }

        // zona horaria Colombia
        var zona = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
        var ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zona);

        var diferenciaEnMinutos = (long)(ahora - fechaQr).TotalMinutes;

        // QR vencido
        if (diferenciaEnMinutos >= _manejoQr.MaximoMinutosVida && !qrInvitado)
        {
            return (Acronimos.NoAplica, false, $"{LecturaDeDatos.QrExpirado} -- {informacionEncriptada}");
        }
        else
        {
            return (datosQr[0], true, LecturaDeDatos.CedulaQrValida);
        }

    }

    /// <summary>
    /// estrae la informacion de la trama, quitando los datos de corte base de trama 
    /// </summary>
    /// <param name="trama"></param>
    /// <returns></returns>
    private static byte[] ExtraerCuerpoTrama(byte[] trama)
    {
        // quita los 3 bytes de inicio (0x3C, 0x80, 0x23)
        // y los 3 bytes de cierre (0xEE, 0x3E, 0x0D, 0x0A) — son 4 al final
        const int inicioOffset = 3;
        const int finalOffset = 4;

        int len = trama.Length - inicioOffset - finalOffset;
        if (len <= 0) return [];

        return trama[inicioOffset..(trama.Length - finalOffset)];
    }

    /// <summary>
    /// extrae la informacion del cufe 
    /// </summary>
    /// <param name="tramaUtf8"></param>
    /// <returns></returns>
    private static string ExtraerCufeDian(string tramaUtf8)
    {
        var inicio = tramaUtf8.IndexOf("CUFE:", StringComparison.OrdinalIgnoreCase);

        if (inicio < 0) return Acronimos.NoAplica;

        // avanza más allá de "CUFE:"
        var desde = inicio + 5;

        // toma solo caracteres hex válidos (el hash es siempre [0-9a-fA-F])
        var cufe = new string(tramaUtf8[desde..]
            .TakeWhile(c => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))
            .ToArray()
        );

        cufe = cufe.Length > 0 ? cufe : Acronimos.NoAplica;

        return cufe;
    }

    /// <summary>
    /// construye la trama base de la cedula, si no se recibe 
    /// construye la base por defecto que es de puros 2
    /// </summary>
    /// <param name="cedula"></param>
    /// <returns></returns>
    private static byte[] ConstruirTramaCedula(string cedula)
    {
        var trama = new byte[18];

        trama[0] = 0x3C;
        trama[1] = 0x80;
        trama[2] = 0x23;
        trama[3] = 0x43;

        // relleno con '0' en posiciones 4 a 13
        Array.Fill(trama, (byte)'0', 4, 10);

        trama[14] = 0xEE;
        trama[15] = 0x3E;
        trama[16] = 0x0D;
        trama[17] = 0x0A;

        // escribe la cédula alineada a la derecha dentro del rango [4..13]
        int pos = 4 + Math.Max(0, 10 - cedula.Length);

        for (int i = 0; i < cedula.Length && pos < 14; i++)
        {
            trama[pos++] = (byte)cedula[i];   // ASCII directo, igual que Java
        }

        return trama;
    }

    /// <summary>
    /// esta funcion se encarga de validar el tipo de acceso que se uso
    /// </summary>
    /// <returns></returns>
    private static EnumMetodoAcceso? ExtraerMetodoAcceso(byte[] trama, int longitud, bool esQrDian, bool esQrPropio, bool esBase)
    {
        // valor no valido en logitud
        if (longitud < 4) return null;

        // valores por 
        if (esQrDian) return EnumMetodoAcceso.CUFE;
        if (esQrPropio) return EnumMetodoAcceso.QR;

        // tipo segun el byte de identificacion 
        return trama[3] switch
        {
            TramasBase.Acceso.Tarjeta => EnumMetodoAcceso.TARJETA,
            TramasBase.Acceso.Cedula => EnumMetodoAcceso.CEDULA,
            _ => null
        };
    }

    /// <summary>
    /// Determina el objetivo de la trama según los bytes de control.
    /// Los bytes 0 y 1 son siempre el inicio de trama (0x3C, 0x80).
    /// El byte 2 y/o byte 3 determinan el comando específico.
    /// </summary>
    private static EnumObjetivoTrama ExtraerObjetivoTrama(byte[] trama, int longitud)
    {
        if (longitud < 6) return EnumObjetivoTrama.OTRO;

        // los primeros dos bytes siempre deben ser inicio de trama
        if (trama[0] != TramasBase.InicioTrama[0] || trama[1] != TramasBase.InicioTrama[1]) return EnumObjetivoTrama.OTRO;

        // tramas de longitud 6 — byte 2 = 0x40, se diferencia por byte 3
        if (trama[2] == TramasBase.Tipo.Comando && trama[4] == TramasBase.FinalTrama[0] && trama[5] == TramasBase.FinalTrama[1])
        {
            return trama[3] switch
            {
                TramasBase.Comando.EstadoLector => EnumObjetivoTrama.ESTADO_LECTOR,
                TramasBase.Comando.Ack => EnumObjetivoTrama.COMANDO_ACK,
                TramasBase.Comando.CierreAutomatico => EnumObjetivoTrama.CIERRE_AUTOMATICO,
                _ => EnumObjetivoTrama.OTRO
            };
        }

        // tramas de longitud >= 16 — byte 2 determina cedula/tarjeta vs actividad
        if (longitud >= 16 && trama[14] == TramasBase.FinalTrama[0] && trama[15] == TramasBase.FinalTrama[1])
        {
            return trama[2] switch
            {
                TramasBase.Tipo.CedulaTarjeta => EnumObjetivoTrama.CEDULA_O_TARJETA,
                >= TramasBase.Tipo.ActividadMinimo => EnumObjetivoTrama.REGISTRO_ACTIVIDAD,
                _ => EnumObjetivoTrama.OTRO
            };
        }

        return EnumObjetivoTrama.OTRO;
    }

    /// <summary>
    /// decodifica la informacion de la trama recibida para su posterior uso 
    /// esta aplica para cuando es tarjeta o cedula
    /// </summary>
    /// <param name="trama"></param>
    /// <returns></returns>
    private static (string tramaUtf, bool valido, string mensajeApoyo) DecodificarNumeroTarjetaCedula(byte[] trama)
    {
        string tramaUtf = Acronimos.NoAplica;
        string idTarjetaH = "";
        string idTarjetaC = "";

        if (trama[3] == (byte)EnumMetodoBasicoPresentado.TARJETA)
        {
            idTarjetaH = string.Concat(
                trama[6].ToString("X2"),
                trama[7].ToString("X2"),
                trama[8].ToString("X2"),
                trama[9].ToString("X2"),
                trama[10].ToString("X2"),
                trama[11].ToString("X2"),
                trama[12].ToString("X2"),
                trama[13].ToString("X2")
            );

            idTarjetaC = ConvertHexToString(idTarjetaH);

            idTarjetaC = idTarjetaC.Length < 8
                ? idTarjetaC.PadLeft(8, '0')
                : idTarjetaC
            ;

            byte[] serialT;

            try
            {
                serialT = HexStringToByteArray(idTarjetaC);
            }
            catch
            {
                Console.WriteLine($"{LecturaDeDatos.TarjetaNoValida} {idTarjetaC}");
                return (tramaUtf, false, LecturaDeDatos.TarjetaNoValida);
            }

            tramaUtf = Acronimos.IndicativoTarjeta + BytesToDecimalReverse(serialT, 3, 4);
        }
        else if (trama[3] == (byte)EnumMetodoBasicoPresentado.CEDULA)
        {
            idTarjetaH = string.Concat(
                trama[4].ToString("X2"),
                trama[5].ToString("X2"),
                trama[6].ToString("X2"),
                trama[7].ToString("X2"),
                trama[8].ToString("X2"),
                trama[9].ToString("X2"),
                trama[10].ToString("X2"),
                trama[11].ToString("X2"),
                trama[12].ToString("X2"),
                trama[13].ToString("X2")
            );

            idTarjetaC = ConvertHexToString(idTarjetaH);

            tramaUtf = Acronimos.IndicativoCedula + long.Parse(idTarjetaC);
        }

        return (tramaUtf, true, Acronimos.NoAplica);
    }

    public static string ConvertHexToString(string hex)
    {
        var sb = new StringBuilder();

        for (int i = 0; i < hex.Length - 1; i += 2)
        {
            string output = hex.Substring(i, 2);
            int decimalValue = Convert.ToInt32(output, 16);
            sb.Append((char)decimalValue);
        }

        return sb.ToString();
    }

    public static byte[] HexStringToByteArray(string hex)
    {
        int len = hex.Length;
        byte[] data = new byte[len / 2];

        for (int i = 0; i < len; i += 2)
        {
            data[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        }

        return data;
    }

    public static string BytesToDecimalReverse(byte[] data, int startIndex, int length)
    {
        if (data == null || length <= 0 || startIndex < 0 || startIndex >= data.Length)
            return "0";

        long value = 0;

        for (int i = startIndex; i > startIndex - length; i--)
        {
            value = (value << 8) | (data[i] & 0xFF);
        }

        return value.ToString();
    }

}
