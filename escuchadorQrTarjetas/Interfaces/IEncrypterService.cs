namespace escuchadorQrTarjetas.Interfaces;

/// <summary>
/// Esta interfaz es de modo contrato para las 
/// funcionalidades de encriptacion de datos 
/// con aes
/// </summary>
public interface IEncrypterService
{
    string Encrypt(string data);
    string Decrypt(string data);
}
