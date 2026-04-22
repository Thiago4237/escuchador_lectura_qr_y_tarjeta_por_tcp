namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// modelo para mapear los datos para uso de AES
/// </summary>
public class AesConfig
{
    public string IV { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;
}
