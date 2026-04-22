using escuchadorQrTarjetas.Domain.Models;

namespace escuchadorQrTarjetas.Interfaces;

public interface ICasoUsoAcceso
{
    Task<byte[]?> EjecutarAsync(LecturaDispositivo lectura);
}
