using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services.Communication;

public class ServidorTcpComandos
{
    private readonly TcpSettings _settings;
    private readonly ILoggerService _logger;
    private readonly IServiceProvider _provider;
    private readonly AdminConexionesActivas _admin;

    public ServidorTcpComandos(
        TcpSettings settings,
        ILoggerService logger,
        IServiceProvider provider,
        AdminConexionesActivas admin
    )
    {
        _settings = settings;
        _logger = logger;
        _provider = provider;
        _admin = admin;
    }

    public async Task IniciarAsync(CancellationToken ct)
    {
        try
        {
            await _logger.EscribirAsync(InformacionGeneral.ServidorTcpComandosActivo);

            // configuraa la direccion y el escuchador
            if (!IPAddress.TryParse(_settings.IpServidor, out var direccion))
            {
                var msn = $"{InformacionGeneral.DireccionIpServidorNoValida} -- '{_settings.IpServidor}'";
                await _logger.EscribirAsync(msn);
                throw new InvalidOperationException(msn);
            }

            var listener = new TcpListener(direccion, _settings.PuertoComandoRemoto);
            listener.Start();

            await _logger.EscribirAsync($"{InformacionGeneral.ServidorComandosActivoEN} {_settings.IpServidor}:{_settings.PuertoComandoRemoto}");


            while (!ct.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(ct);
                var ipCliente = ((IPEndPoint)client.Client.RemoteEndPoint!).Address.ToString();

                await _logger.EscribirAsync($"Conexión de comando recibida", ipCliente);

                _ = Task.Run(() => ProcesarComandoPHPAsync(client, ipCliente, ct), CancellationToken.None);
            }
        }
        catch (OperationCanceledException)
        {
            await _logger.EscribirAsync("Servidor de comandos detenido");
        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"Error en servidor de comandos: {ex.Message}");
        }
    }

    private async Task ProcesarComandoPHPAsync(TcpClient client, string ipCliente, CancellationToken ct)
    {
        using (client)
        {
            try
            {
                var stream = client.GetStream();
                var buffer = new byte[4096];
                int leidos = await stream.ReadAsync(buffer, ct);

                if (leidos == 0)
                {
                    await _logger.EscribirAsync("Conexión cerrada sin datos", ipCliente);
                    return;
                }

                var json = Encoding.UTF8.GetString(buffer[..leidos]).Trim();
                await _logger.EscribirAsync($"Comando recibido: {json}", ipCliente);

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true
                };

                var comando = JsonSerializer.Deserialize<ComandoRemoto>(json, options);

                if (comando is null)
                    throw new InvalidOperationException("Comando inválido");

                await using var scope = _provider.CreateAsyncScope();
                var procesador = scope.ServiceProvider.GetRequiredService<ProcesarComandoRemoto>();
                var respuesta = await procesador.EjecutarAsync(comando);

                if (respuesta != null)
                {
                    await stream.WriteAsync(respuesta, ct);
                    await stream.FlushAsync(ct);
                    await _logger.EscribirAsync($"Respuesta enviada: {respuesta.Length} bytes", ipCliente);
                }
            }
            catch (InvalidOperationException ex)
            {
                await _logger.EscribirAsync($"Error: {ex.Message}", ipCliente);
            }
            catch (Exception ex)
            {
                await _logger.EscribirAsync($"Error inesperado: {ex.Message}", ipCliente);
            }
        }
    }
}