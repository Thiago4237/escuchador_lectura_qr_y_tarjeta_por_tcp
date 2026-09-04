namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// modelo o dto con la configuracion base para el uso de la 
/// comunicacion con los dispositivos mediante tcp
/// </summary>
public class TcpSettings
{
    public string IpServidor { get; set; } = "0.0.0.0";
    public int Puerto { get; set; } = 5000;
    public int PuertoComandoRemoto { get; set; } = 5001;
    public int TimeoutMs { get; init; } = 200;
    public int BufferSize { get; init; } = 64;
}
