using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Sockets;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services.Communication;

/// <summary>
/// Escucha conexiones TCP entrantes y despacha cada cliente
/// a su propio scope
/// NOTA: nombrado ServidorTcp para evitar colisión
/// con System.Net.Sockets.TcpListener.
/// </summary>
internal class ServidorTcp
{
    private readonly TcpSettings _settings;
    private readonly ILoggerService _logger;
    private readonly IServiceProvider _provider;

    /// <summary>
    /// constructor de la clase, recibe por medio de injeccion de 
    /// dependencias configuraciones basicas y uso de logs
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="logger"></param>
    /// <param name="provider"></param>
    public ServidorTcp(TcpSettings settings, ILoggerService logger, IServiceProvider provider)
    {
        _settings = settings;
        _logger = logger;
        _provider = provider;
    }

    /// <summary>
    /// esta funcion inicializa el servidor tcp y lo deja activo para recibir todas 
    /// las peticiones y darles un manejo adecuado
    /// </summary>
    /// <param name="ct"></param>
    /// <returns></returns>
    public async Task IniciarAsync(CancellationToken ct = default)
    {
        await _logger.EscribirAsync(InformacionGeneral.ServidorTcpActivo);

        // configuraa la direccion y el escuchador
        if (!IPAddress.TryParse(_settings.IpServidor, out var direccion))
        {
            var msn = $"{InformacionGeneral.DireccionIpServidorNoValida} -- '{_settings.IpServidor}'";
            await _logger.EscribirAsync(msn);
            throw new InvalidOperationException(msn);
        }

        var listener = new TcpListener(direccion, _settings.Puerto);
        listener.Start();

        // registro de logs tanto en consola como en archivo txt
        await _logger.EscribirAsync($"{InformacionGeneral.ServidorActivoEN} {_settings.IpServidor}:{_settings.Puerto}");

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(ct);
                var ipCliente = ((IPEndPoint)client.Client.RemoteEndPoint!).Address.ToString();

                await _logger.EscribirAsync(ComunicacionConEquipos.ConexionAceptada, ipCliente);

                // cada cliente corre en su propio Task
                // fire-and-forget seguro: errores quedan registrados en el log
                _ = Task.Run(() => ManejarClienteAsync(client, ipCliente, ct), CancellationToken.None);
            }
        }
        catch (OperationCanceledException)
        {
            await _logger.EscribirAsync(InformacionGeneral.DetencionManualServidorTcp);
        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{InformacionGeneral.ErrorEnServidorTcp} -- {ex.Message}.");
        }
        finally
        {
            listener.Stop();
            await _logger.EscribirAsync(InformacionGeneral.DetencionServidorTcp);
        }
    }

    /// <summary>
    /// Maneja una conexión individual dentro de su propio scope de DI.
    /// El cliente TCP se dispone siempre, incluso ante errores.
    /// </summary>
    /// <param name="client"></param>
    /// <param name="ip"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    private async Task ManejarClienteAsync(TcpClient client, string ip, CancellationToken ct)
    {
        // using garantiza que el socket se cierre siempre
        using (client)
        {
            try
            {
                await using var scope = _provider.CreateAsyncScope();
                var handler = scope.ServiceProvider.GetRequiredService<TcpClientHandler>();
                await handler.ProcesarAsync(client, ip, ct);
            }
            catch (OperationCanceledException)
            {
                await _logger.EscribirAsync(ComunicacionConEquipos.CierreDeConexion, ip);
            }
            catch (Exception ex)
            {
                await _logger.EscribirAsync($"{ComunicacionConEquipos.ErrorProcesandoCliente} -- {ex.Message}", ip);
            }
        }
    }
}