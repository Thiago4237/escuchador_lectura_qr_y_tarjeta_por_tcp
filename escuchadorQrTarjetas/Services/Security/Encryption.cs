using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace escuchadorQrTarjetas.Services.Security;

/// <summary>
/// esta clase es la encargada de implementar la encriptacion y decriptacion 
/// de la informacion
/// </summary>
public class Encryption : IEncrypterService
{

    private readonly byte[] _iv;
    private readonly byte[] _secretKey;

    public Encryption(IOptions<AesConfig> settings)
    {
        ArgumentNullException.ThrowIfNull(settings.Value.IV);
        ArgumentNullException.ThrowIfNull(settings.Value.SecretKey);

        _iv = Encoding.UTF8.GetBytes(settings.Value.IV);
        _secretKey = Encoding.UTF8.GetBytes(settings.Value.SecretKey);

        ValidarConfiguracion();
    }

    private void ValidarConfiguracion()
    {
        if (_iv.Length != 16)
            throw new ArgumentException("El IV debe tener 16 bytes");

        if (!(_secretKey.Length == 16 || _secretKey.Length == 24 || _secretKey.Length == 32))
            throw new ArgumentException("La clave debe ser de 16, 24 o 32 bytes");
    }

    /// <summary>
    /// configuracion inicial para la creacion del encriptador
    /// </summary>
    /// <returns></returns>
    private Aes CreateAes()
    {
        var aes = Aes.Create();

        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = _secretKey;
        aes.IV = _iv;

        return aes;
    }

    /// <summary>
    /// esta funcion se encarga de realizar la encriptacion de los
    /// datos
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public string Encrypt(string data)
    {
        ArgumentNullException.ThrowIfNull(data);

        using var aes = CreateAes();
        using var encryptor = aes.CreateEncryptor();

        var plainBytes = Encoding.UTF8.GetBytes(data);

        var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        return Convert.ToBase64String(encryptedBytes);
    }

    /// <summary>
    /// esta funcion se encarga de realizar la decriptacion de los 
    /// datos
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public string Decrypt(string encryptedData)
    {
        ArgumentNullException.ThrowIfNull(encryptedData);

        using var aes = CreateAes();
        using var decryptor = aes.CreateDecryptor();

        var cipherBytes = Convert.FromBase64String(encryptedData);

        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

        return Encoding.UTF8.GetString(plainBytes);
    }

}
