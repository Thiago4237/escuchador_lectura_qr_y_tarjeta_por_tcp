namespace escuchadorQrTarjetas.Interfaces;

/// <summary>
/// esta interfaz es el "contrato" para la manipulacion y registro de archivos
/// de logs en el sistema
/// </summary>
public interface ILoggerService
{
    Task EscribirAsync(string mensaje);
    Task EscribirAsync(string mensaje, string ip);
}
