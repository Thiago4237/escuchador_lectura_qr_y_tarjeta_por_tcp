using escuchadorQrTarjetas.Domain.Models;

namespace escuchadorQrTarjetas.Interfaces;

public interface IProcesarTrama
{
    /// <summary>
    /// recibe la trama de bytes y retorna un modelo con la informacion de forma utilizable
    /// </summary>
    /// <param name="trama"></param>
    /// <param name="ip"></param>
    /// <returns></returns>
    LecturaDispositivo Parsear(byte[] trama, string ip);
}
