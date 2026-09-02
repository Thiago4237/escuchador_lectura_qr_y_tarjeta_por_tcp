using System.Net.Sockets;

namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// Representa una conexión abierta con un dispositivo
/// </summary>
public class ClienteActivo
{
    public string IdEquipo { get; set; } = string.Empty;
    public string Ip { get; set; } = string.Empty;
    public TcpClient Cliente { get; set; } = null!;
    public NetworkStream Stream { get; set; } = null!;
    public DateTime ConexionEn { get; set; }
}
