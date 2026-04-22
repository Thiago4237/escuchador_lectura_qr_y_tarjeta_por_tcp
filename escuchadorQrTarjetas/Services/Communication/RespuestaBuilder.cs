using escuchadorQrTarjetas.Domain.Constants;
using escuchadorQrTarjetas.Domain.Enums;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services.Comunication;

public class RespuestaBuilder
{
    /// <summary>
    /// 
    /// Esta funcion se encarga de construir la trama que se ha de responder al 
    /// dispositivo para que muestre informacion acerca del proceso, se basa 
    /// en el valor calculado al realizar la validacion y con valores por 
    /// defecto segun el camino tomado en cada peticion
    /// 
    /// </summary>
    /// <param name="opcion"></param>
    /// <param name="datoCalculado"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public byte[] Construir(int opcion, byte? datoCalculado = null)
    {
        // saca copia de la trama
        var trama = TramasBase.TramaBase.ToArray();
        byte b2, b3;

        // si es accion por respuesta a validacion 
        if (opcion == (int)EnumRespuestaObjetivo.validacionAcceso)
        {
            if (datoCalculado is null)
            {
                throw new ArgumentException(ComunicacionConEquipos.DatoDeRespuestaNecesario);
            }

            b2 = 0x06;
            b3 = datoCalculado.Value;
        }
        // si es otro tipo de accion
        else
        {
            var cuerpo = TramasBase.ObtenerRespuestaDirecta(opcion);
            b2 = cuerpo[0];
            b3 = cuerpo[1];
        }

        // se organiza la trama con los valores
        trama[2] = b2;
        trama[3] = b3;

        // se retorna la trama organizada
        return trama;
    }

    
}
