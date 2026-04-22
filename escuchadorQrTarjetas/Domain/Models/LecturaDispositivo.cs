using escuchadorQrTarjetas.Domain.Enums;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Domain.Models;

/// <summary>
/// 
/// esta entidad se encarga de obtener la informacion de la lectura
/// mediante los dispositivos 
/// 
/// <author>cristhian loaiza</author>
/// </summary>
public class LecturaDispositivo
{
    // datos genericos
    public DateTime Fecha { get; init; }

    // datos dispositivo
    public string IpLector { get; init; } = string.Empty;


    // Información de la trama leída
    public byte[] Trama { get; init; } = Array.Empty<byte>();
    public string TramaUtf8 { get; init; } = string.Empty;
    public int LongitudTrama { get; init; }


    // Clasificación de la trama
    public bool EsTramaQrPropio { get; init; }
    public bool EsTramaQrDian { get; init; }
    public bool EsTramaBase { get; init; }


    // Datos extraídos
    public EnumMetodoAcceso? MetodoAcceso { get; init; }
    public EnumObjetivoTrama EstadoTrama { get; init; }
    public string Cufe { get; init; } = Acronimos.NoAplica;

    // lectura valida
    public bool LecturaValida { get; init; } = false;

    // string de mensaje de apoyo
    public string MensajeApoyo { get; init; } = "";

}
