using escuchadorQrTarjetas.Domain.Constants;
using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace escuchadorQrTarjetas.Services.Communication;

public class ProcesarComandoRemoto
{
    private readonly AdminConexionesActivas _admin;
    private readonly ILoggerService _logger;

    public ProcesarComandoRemoto(
        AdminConexionesActivas admin,
        ILoggerService logger
    )
    {
        _admin = admin;
        _logger = logger;
    }

    public async Task<byte[]?> EjecutarAsync(ComandoRemoto comando)
    {
        if (comando is null)
            throw new ArgumentNullException(nameof(comando));

        if (string.IsNullOrWhiteSpace(comando.EquCodigo))
            throw new InvalidOperationException("EquCodigo es requerido");

        if (string.IsNullOrWhiteSpace(comando.Clase))
            throw new InvalidOperationException("Clase es requerida");

        var cliente = _admin.Obtener(comando.EquCodigo);

        if (cliente is null)
        {
            await _logger.EscribirAsync($"Dispositivo no conectado: {comando.EquCodigo}");
            throw new InvalidOperationException($"Dispositivo '{comando.EquCodigo}' no está conectado");
        }

        try
        {
            var bytes = string.IsNullOrWhiteSpace(comando.Datos)
                ? new byte[0]
                : Convert.FromHexString(comando.Datos)
            ;

            await _logger.EscribirAsync($"Enviando comando a {comando.EquCodigo}: {comando.Clase}", comando.EquCodigo);

            await cliente.Stream.WriteAsync(bytes);
            await cliente.Stream.FlushAsync();

            var respuesta = new RespuestaComando
            {
                Success = true,
                Mensaje = MensajesDelSistema.ComunicacionConEquipos.ComandoRemotoProcesado,
                Equipo = comando.EquCodigo,
                Clase = comando.Clase
            };

            var json = JsonSerializer.Serialize(respuesta);

            return Encoding.UTF8.GetBytes(json + "\n");
        }
        catch (FormatException)
        {
            await _logger.EscribirAsync($"Datos hex inválido: {comando.Datos}");
            throw new InvalidOperationException($"Datos no es un valor hex válido: '{comando.Datos}'"
            );
        }
    }

}
