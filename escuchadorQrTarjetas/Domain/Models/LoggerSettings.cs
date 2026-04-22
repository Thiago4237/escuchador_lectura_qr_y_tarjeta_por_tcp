namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// este modelo es para manejar o manipular la informacion
/// de configuracion para los logs del sistema
/// </summary>
public class LoggerSettings
{
    public string DirectorioLog { get; init; } = "./logs";
    public string IpServidor { get; init; } = "SIN_IP";
}
