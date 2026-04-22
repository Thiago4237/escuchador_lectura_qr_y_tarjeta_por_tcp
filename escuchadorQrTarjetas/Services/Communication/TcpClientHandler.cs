using escuchadorQrTarjetas.Domain.Constants;
using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using System.Net.Sockets;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services.Comunication;

/// <summary>
/// Controla la lectura de trama y escritura de respuesta para una conexión TCP.
/// Una instancia por conexión (Scoped).
/// </summary>
internal class TcpClientHandler
{
    private readonly TcpSettings _settings;
    private readonly IProcesarTrama _parser;
    private readonly ILoggerService _logger;
    private readonly ICasoUsoAcceso _useCase;

    /// <summary>
    /// constructor de la clase, todo va por inyeccion de dependencias
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="parser"></param
    /// <param name="logger"></param>
    /// <param name="useCase"></param>
    public TcpClientHandler(
        TcpSettings settings,
        IProcesarTrama parser,
        ILoggerService logger,
        ICasoUsoAcceso useCase
    ) {
        _settings = settings;
        _parser = parser;
        _logger = logger;
        _useCase = useCase;
    }

    /// <summary>
    /// Punto de entrada por conexión: lee la trama, la procesa y escribe la respuesta.
    /// El stream no se dispone aquí — el TcpClient owner lo gestiona.
    /// </summary>
    /// <param name="client"></param>
    /// <param name="ip"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task ProcesarAsync(TcpClient client, string ip, CancellationToken ct)
    {
        // inicializa el stream
        var stream = client.GetStream();

        try
        {
            // lee la trama enviada por el lector
            var bytes = await LeerTramaAsync(stream, ip, ct);
            if (bytes is null) return;

            // escribe en los logs la trama recibida 
            await LogHexAsync(bytes, ip);

            // toma la trama recibida en bytes y la transforma en un modelo que 
            // simplifica el uso de de los datos para toma de decisiones
            var lectura = _parser.Parsear(bytes, ip);

            // segun la informacion de la lectura de la trama realiza la 
            // actividad correspondiente
            var respuestaBytes = await _useCase.EjecutarAsync(lectura);

            // segun la respuesta asociada realiza la escritura de la respuesta 
            // en caso de ser por tarjeta o cedula tambien hace las configuraciones extras
            if (respuestaBytes is not null)
            {
                await stream.WriteAsync(respuestaBytes, ct);
                await stream.FlushAsync(ct);
            }

        }
        catch (OperationCanceledException)
        {
            await _logger.EscribirAsync(InformacionGeneral.DetencionServidorTcp, ip);
        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{ComunicacionConEquipos.ErrorProcesandoCliente} -- {ex.Message}", ip);
        }
        // sin importar si hay fallos o no realiza el cierre del stream 
        finally
        {
            await _logger.EscribirAsync(ComunicacionConEquipos.CierreDeConexion, ip);
            // no llamar client.Close() — el caller (ServidorTcp) lo dispone con using
            //client.Close();
        }
    }

    /// <summary>
    /// Lee bytes del stream acumulando hasta detectar el fin de trama.
    /// Retorna null si hay timeout o el cliente cierra la conexión antes de completar.
    /// </summary>
    private async Task<byte[]?> LeerTramaAsync(NetworkStream stream, string ip, CancellationToken ct)
    {
        var acumulador = new List<byte>(128);
        var buffer = new byte[64];

        stream.ReadTimeout = _settings.TimeoutMs;

        try
        {
            while (true)
            {
                int leidos = await stream.ReadAsync(buffer, ct);

                // 0 bytes = cliente cerró la conexión limpiamente
                if (leidos == 0)
                {
                    await _logger.EscribirAsync(ComunicacionConEquipos.CierreDeConexionPorCliente, ip);
                    return null;
                }

                acumulador.AddRange(buffer[..leidos]);

                // solo convierte a array cuando hay datos nuevos para chequear fin de trama
                if (TramasBase.EsFinDeTrama(acumulador)) break;
            }

            return acumulador.ToArray();
        }
        catch (IOException)
        {
            await _logger.EscribirAsync(ComunicacionConEquipos.CierreDeConexionPorTimeOut, ip);
            return null;
        }
    }

    /// <summary>
    /// Registra los bytes recibidos en formato hex. Útil para depurar el protocolo.
    /// </summary>
    private async Task LogHexAsync(byte[] data, string ip)
    {
        var hex = string.Join(" ", data.Select(b => $"0x{b:X2}"));
        await _logger.EscribirAsync($"DATOS LEIDOS", ip);
        await _logger.EscribirAsync($"longitud = {data.Length}", ip);
        await _logger.EscribirAsync($"Trama = {hex}", ip);
    }
}