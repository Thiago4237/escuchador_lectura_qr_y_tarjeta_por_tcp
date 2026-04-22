using escuchadorQrTarjetas.Domain.Enums;

namespace escuchadorQrTarjetas.Domain.Models;

public class RespuestaPlActividad
{
    public EnumRespuestasSolicitud CodigoRespuesta { get; set; } = EnumRespuestasSolicitud.ACCESO_NO_AUTORIZADO;
    public string ValorDefecto1 { get; set; } = "1";
    public string Identificacion { get; set; } = "";
    public string CodigoTipoIdentificacion { get; set; } = "";
    public string TipoIdentificacion { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string PrimerApellido { get; set; } = "";
    public string SegundoApellido { get; set; } = "";
    public string CodigoSubclase { get; set; } = "";
    public string NombreSubclase { get; set; } = "";
    public string valorVacio1 { get; set; } = "";
    public string valorDefecto2 { get; set; } = "0";
    public string ValorVacio2 { get; set; } = "";
    public string ValorVacio3 { get; set; } = "";
    public EnumTipoHardware CodigoHardware { get; set; } = EnumTipoHardware.CPCA;
    public string InfoCompra { get; set; } = "";
    public string CodigoDiaParaPermiso { get; set; } = "";
}
