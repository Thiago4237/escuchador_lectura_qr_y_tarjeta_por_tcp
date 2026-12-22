using System.ComponentModel.DataAnnotations;

namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// Representa un comando enviado desde PHP al escuchador
/// para ser procesado y reenviado al dispositivo
/// </summary>
public class ComandoRemoto
{
    /// <summary>
    /// Identificador del equipo destino (IP o código)
    /// </summary>
    [Required(ErrorMessage = "El código del equipo es requerido")]
    public string EquCodigo { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de comando (APERTURA, CONSULTA, etc)
    /// </summary>
    [Required(ErrorMessage = "La clase del comando es requerida")]
    public string Clase { get; set; } = string.Empty;

    /// <summary>
    /// Datos del comando (trama hex o JSON serializado)
    /// </summary>
    [Required(ErrorMessage = "La trama del comando es requerida")]
    public string Datos { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp de cuando se recibió el comando
    /// </summary>
    public DateTime RecibidoEn { get; set; } = DateTime.Now;
}
