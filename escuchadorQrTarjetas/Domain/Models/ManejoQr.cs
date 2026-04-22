using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Domain.Models;

public class ManejoQr
{
    public int MaximoMinutosVida { get; set; } = 5;
    public string UsoDeQrCufe { get; set; } = Acronimos.No;
    public string DocumentoPersonaCufe { get; set; } = "222222222222";

}
