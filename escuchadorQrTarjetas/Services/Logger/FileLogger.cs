using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using System.Collections.Concurrent;

namespace escuchadorQrTarjetas.Services.Logger;

/// <summary>
/// Escribe logs en archivo de texto y en consola simultáneamente.
/// Un semáforo por archivo para maximizar concurrencia entre IPs distintas.
/// </summary>
internal class FileLogger : ILoggerService
{
    // variables globales
    private readonly string _directorioLog;
    private readonly string _ipServidor;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _semaphores = new();

    /// <summary>
    /// constructor de la clase, recibe la informacion de la configuracion 
    /// ademas de registrar el directorio base en caso de que no exista
    /// </summary>
    /// <param name="settings"></param>
    public FileLogger(LoggerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _directorioLog = settings.DirectorioLog;
        _ipServidor = settings.IpServidor;

        Directory.CreateDirectory(_directorioLog);
    }

    /// <summary>
    /// Escribe usando la IP del servidor configurada por defecto.
    /// </summary>
    public Task EscribirAsync(string mensaje) => EscribirAsync(mensaje, _ipServidor);

    /// <summary>
    /// Escribe en el archivo correspondiente a la IP y fecha del día.
    /// Nombre archivo: SCA-{ip}-{yyyyMMdd}.txt
    /// </summary>
    public async Task EscribirAsync(string mensaje, string ip)
    {
        var ahora = DateTime.Now;
        var ipValida = string.IsNullOrWhiteSpace(ip) ? "SIN_IP" : ip;
        var nombreArchivo = $"SCA-{ipValida}-{ahora:yyyyMMdd}.txt";
        var rutaArchivo = Path.Combine(_directorioLog, nombreArchivo);
        var linea = $"[{ahora:dd/MM/yyyy HH:mm:ss.fff}] [{ipValida}] - {mensaje}";

        // log de la consola
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"[{ahora:dd/MM/yyyy HH:mm:ss.fff}]");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($" [{ipValida}]");

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($" - {mensaje}");

        Console.ResetColor();

        // archivo: semáforo por archivo
        var semaphore = _semaphores.GetOrAdd(nombreArchivo, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync();

        try
        {
            await File.AppendAllTextAsync(rutaArchivo, linea + Environment.NewLine);
        }
        finally
        {
            semaphore.Release();
        }
    }
}
