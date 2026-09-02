namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// para dar respuesta a las peticiones desde comandos externos
/// </summary>
public class RespuestaComando
{
    public bool Success { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string Equipo { get; set; } = string.Empty;
    public string Clase { get; set; } = string.Empty;
}
