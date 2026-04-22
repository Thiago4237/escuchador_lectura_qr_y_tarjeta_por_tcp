namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// entidad para representacion del equipo con el cual se 
/// realiza la lectura de la informacion
/// </summary>
public class Dispositivo
{
    // datos basicos del equipo
    // (por defecto se toma como activo el lector hasta que lo cambie una validacion)
    public string Ip { get; private set; }
    public bool Activo { get; private set; }

    // constructor inicializacion
    public Dispositivo(string ip, bool activo = true)
    {
        Ip = ip;
        Activo = activo;
    }
}
