using escuchadorQrTarjetas.Domain.Constants;
using escuchadorQrTarjetas.Domain.Enums;
using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using escuchadorQrTarjetas.Services.Comunication;
using System.Text;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services.UseCases;

/// <summary>
/// Orquesta la lógica de negocio completa para cada trama recibida.
/// </summary>
public class ProcesarAccesoUseCase : ICasoUsoAcceso
{
    // ventana horaria para cierre automático
    private static readonly TimeOnly HoraCierreInicio = new(23, 0, 0);
    private static readonly TimeOnly HoraCierreFin = new(23, 50, 0);

    private readonly IDatabaseService _db;
    private readonly RespuestaBuilder _respuesta;
    private readonly ILoggerService _logger;


    /// <summary>
    /// constructor de la clse recibe todo por injeccion de dependencias
    /// </summary>
    /// <param name="db"></param>
    /// <param name="respuesta"></param>
    /// <param name="logger"></param>
    public ProcesarAccesoUseCase(
        IDatabaseService db,
        RespuestaBuilder respuesta,
        ILoggerService logger
    ) {
        _db = db;
        _respuesta = respuesta;
        _logger = logger;
    }

    /// <summary>
    /// funcionalidad central que recibe la informacion de la lectura y define cual es la funcionalidad 
    /// especifica/objetivo que se debe procesar
    /// </summary>
    /// <param name="lectura"></param>
    /// <returns></returns>
    public async Task<byte[]?> EjecutarAsync(LecturaDispositivo lectura)
    {

        var ip = lectura.IpLector;

        // registra un log de lo recibido 
        await _logger.EscribirAsync($"Objetivo de la solicitud = {lectura.EstadoTrama} | metodo presentado = {lectura.MetodoAcceso}", ip);

        try
        {
            // lectura inválida — respuesta inmediata sin consultar BD
            if (!lectura.LecturaValida)
            {
                var objetivo = lectura.MetodoAcceso == EnumMetodoAcceso.QR
                    ? EnumRespuestaObjetivo.qrPropioVencido
                    : EnumRespuestaObjetivo.noValido
                ;

                await _logger.EscribirAsync(LecturaDeDatos.LecturaNoValidaOQRVencido, ip);
                return _respuesta.Construir((int)objetivo);
            }

            // segun el estado de la trama se ejecuta una funcionalidad especifica
            return lectura.EstadoTrama switch
            {
                // pregunta si el lector esta activo o no
                EnumObjetivoTrama.ESTADO_LECTOR         => await ProcesarEstadoLectorAsync(ip),
                // procesa la solicitud de validacion para definir si "pasa" o no
                EnumObjetivoTrama.CEDULA_O_TARJETA      => await ProcesarValidacionAsync(lectura),
                // procesa comadno ACK
                EnumObjetivoTrama.COMANDO_ACK           => await ProcesarAckAsync(ip),
                // cierre automatico de salones PBD 
                EnumObjetivoTrama.CIERRE_AUTOMATICO     => await ProcesarCierreAutomaticoAsync(ip),
                // registro de actividad
                EnumObjetivoTrama.REGISTRO_ACTIVIDAD    => await ProcesarRegistroActividadAsync(lectura),
                // valor por defecto en caso de que no coincida con una funcionalidad real
                _ => await ProcesarDefectoAsync(lectura)
            };
            
        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{LecturaDeDatos.ErrorDeProcesamiento} -- {ex.Message}", ip);
            return _respuesta.Construir((int)EnumRespuestaObjetivo.noValido);
        }

        
    }


    #region Procesamientos

    /// <summary>
    /// esta funcion se encarga de validar el estado actual del equipo 
    /// esta funcion retorna los bytes de respuesta para esta validacion
    /// </summary>
    /// <param name="ip"></param>
    /// <returns></returns>
    private async Task<byte[]> ProcesarEstadoLectorAsync(string ip)
    {
        // consulta estasdo en la bd
        var estado = await _db.ObtenerEstadoLectorAsync(ip);

        // respuesta de lector activo
        if (estado == EnumEstadoLector.ACTIVO)
        {
            await _logger.EscribirAsync(ComunicacionConEquipos.ActivandoLector, ip);
            return _respuesta.Construir((int)EnumRespuestaObjetivo.activarLector);
        }

        // respuesta de lector no activo
        await _logger.EscribirAsync(ComunicacionConEquipos.InactivandoLector, ip);
        return _respuesta.Construir((int)EnumRespuestaObjetivo.inactivarLector);
    }

    /// <summary>
    /// esta funcion se encarga de realizar el manejo de la informacion  
    /// para dar respuesta para las actividades de acceso por medio de 
    /// qr propio o de tarjeta
    /// </summary>
    /// <param name="lectura"></param>
    /// <returns></returns>
    private async Task<byte[]?> ProcesarValidacionAsync(LecturaDispositivo lectura)
    {

        var ip = lectura.IpLector;

        try
        {
            // log de indicar que uso (cedula o tarjeta)
            await _logger.EscribirAsync($"METODO USADO: {(lectura.TramaUtf8.ToUpper().StartsWith(Acronimos.IndicativoCedula) ? "DOCUMENTO" : "TARJETA")}", ip);

            // en caso de ser tarjeta se valida la informacion 
            if (lectura.TramaUtf8.ToUpper().StartsWith(Acronimos.IndicativoTarjeta))
            {
                // valida si es una trama valida
                if (!long.TryParse(lectura.TramaUtf8.ToUpper().Replace(Acronimos.IndicativoTarjeta, ""), out var _))
                {
                    await _logger.EscribirAsync($"{LecturaDeDatos.TarjetaNoValida} -- {lectura.TramaUtf8}", ip);
                    return  _respuesta.Construir((int)EnumRespuestaObjetivo.tarjetaNoValida);
                }
            }

            // log de cual es el documento o tarjeta que va a validar acceso
            await _logger.EscribirAsync($"{LecturaDeDatos.ProcesoDeValidacion} -- {lectura.TramaUtf8}", ip);

            // hace el llamado a la base de datos para validar
            var resultado = await _db.ValidarAccesoTarjetaAsync(TiposActividadLector.ACCESO, ip, lectura.TramaUtf8, lectura.Cufe);

            // si el lector esta inactivo no vale la pena seguir procesando
            if(resultado.CodigoRespuesta == EnumRespuestasSolicitud.LECTOR_INACTIVO)
            {
                // respuesta de lector no activo
                await _logger.EscribirAsync(ComunicacionConEquipos.LectorInactivo, ip);
                return _respuesta.Construir((int)EnumRespuestaObjetivo.noValido);
            }

            // segun la respuesta obtenida del pl se carga el codigo a retornar en la respuesta
            var codigoRespuesta = OrganizarRespuestaHardware(resultado.CodigoRespuesta);

            await _logger.EscribirAsync($"{LecturaDeDatos.RespuestaAGenerar} -- {codigoRespuesta}", ip);

            await _db.ValidarAccesoTarjetaAsync(TiposActividadLector.LOGS, ip, lectura.TramaUtf8, lectura.Cufe);
            await _logger.EscribirAsync(BaseDatos.RegistroActividad, ip);

            // cuando es no actividad de prestamo se retorna diferente a null ya que prestamo genera una respuesta de dos tramas
            if (codigoRespuesta != EnumRespuestasHardware.REGISTRO_AUTORIZADO || resultado.ValorDefecto1.Equals(Acronimos.IndicativoRamaAcceso))
            {
                return _respuesta.Construir((int)EnumRespuestaObjetivo.validacionAcceso, (byte)codigoRespuesta);
            }

            // respuesta extendida según tipo de hardware
            return resultado.CodigoHardware switch
            {
                EnumTipoHardware.CPCA => ConstruirTramaCpca(resultado, ip),
                EnumTipoHardware.MINI2440 => ConstruirTramaMini2440(resultado, codigoRespuesta),
                _ => null
            };

        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{LecturaDeDatos.FalloEnLaValidacionDeAcceso} {ex.Message}", ip);
            return _respuesta.Construir((int)EnumRespuestaObjetivo.noValido);
        }
    }

    /// <summary>
    /// esta funcion se encarga de organizar la respuesta cuando se trata de
    /// una configuracion de trama que no es valida o no esta registrada en el sistema
    /// </summary>
    /// <param name="lectura"></param>
    /// <returns></returns>
    private async Task<byte[]?> ProcesarDefectoAsync(LecturaDispositivo lectura)
    {
        await _logger.EscribirAsync($"{LecturaDeDatos.TramaNoValida} -- {lectura.TramaUtf8}", lectura.IpLector);
        return _respuesta.Construir((int)EnumRespuestaObjetivo.noValido);
    }

    #endregion


    #region Construcción de Tramas

    /// <summary>
    /// Trama para hardware CPCA — header fijo + nombre + apellidos + footer.
    /// </summary>
    private byte[] ConstruirTramaCpca(RespuestaPlActividad resultado, string ip)
    {
        var header = new byte[] { 0x3C, 0x80, 0x06, 0x2A };
        var texto = $"{EscapeAndUpperCase(resultado.Nombre)}%{EscapeAndUpperCase(resultado.PrimerApellido)} {EscapeAndUpperCase(resultado.SegundoApellido)}@";
        var footer = new byte[] { 0xEE, 0x3E };

        var trama = header
            .Concat(Encoding.ASCII.GetBytes(texto))
            .Concat(footer)
            .ToArray()
        ;

        return trama;

    }

    /// <summary>
    /// Trama para hardware MINI2440 — header con código dinámico + datos extendidos + footer.
    /// </summary>
    private static byte[] ConstruirTramaMini2440(RespuestaPlActividad resultado, EnumRespuestasHardware codigoRespuesta)
    {
        var header = new byte[] { 0x3C, 0x80, 0x06, (byte)codigoRespuesta };
        var texto = $",{EscapeAndUpperCase(resultado.Identificacion)}" +
                     $",{EscapeAndUpperCase(resultado.ValorVacio2)}" +
                     $",{EscapeAndUpperCase(resultado.Nombre)}" +
                     $",{EscapeAndUpperCase(resultado.PrimerApellido)} {EscapeAndUpperCase(resultado.SegundoApellido)}" +
                     $",{EscapeAndUpperCase(resultado.valorDefecto2)}" +
                     $",{EscapeAndUpperCase(resultado.ValorVacio2)}" +
                     $",{EscapeAndUpperCase(resultado.ValorVacio3)},"
        ;
        var footer = new byte[] { 0xEE, 0x3E };

        return header
            .Concat(Encoding.ASCII.GetBytes(texto))
            .Concat(footer)
            .ToArray()
        ;
    }

    #endregion


    #region Funciones Auxiliares

    /// <summary>
    /// esta es una funcion auxiliar que se encarga de realizar la seleccion del codigo con el 
    /// que se ha de armar la trama para la respuesta al sistema 
    /// </summary>
    /// <param name="respuesta"></param>
    /// <returns></returns>
    private EnumRespuestasHardware OrganizarRespuestaHardware(EnumRespuestasSolicitud respuesta)
    {
        var codigo = respuesta switch
        {
            EnumRespuestasSolicitud.SALIDA_NO_AUTORIZADA => EnumRespuestasHardware.SALIDA_NO_AUTORIZADA,  // "21"
            EnumRespuestasSolicitud.DOBLE_SALIDA => EnumRespuestasHardware.SALIDA_NO_AUTORIZADA,  // "21"
            EnumRespuestasSolicitud.PRESTAMO_DE_MATERIAL_AUTORIZADO => EnumRespuestasHardware.REGISTRO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.ENTREGA_DE_MATERIAL_AUTORIZADO => EnumRespuestasHardware.REGISTRO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.PRESTAMO_DE_MATERIAL_NO_AUTORIZADO => EnumRespuestasHardware.REGISTRO_NO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.ENTREGA_DE_MATERIAL_NO_AUTORIZADO => EnumRespuestasHardware.REGISTRO_NO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.ACCESO_CONCEDIDO => EnumRespuestasHardware.INGRESO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.SALIDA_AUTORIZADA => EnumRespuestasHardware.SALIDA_AUTORIZADA,  // "21"
            EnumRespuestasSolicitud.ACCESO_AUTORIZADO => EnumRespuestasHardware.ACCESO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.ACCESO_NO_AUTORIZADO => EnumRespuestasHardware.ACCESO_NO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.PUERTA_ABIERTA => EnumRespuestasHardware.PUERTA_ABIERTA,  // "21"
            EnumRespuestasSolicitud.PUERTA_CERRADA => EnumRespuestasHardware.PUERTA_CERRADA,  // "21"
            EnumRespuestasSolicitud.PARQUEADERO_SIN_CUPO => EnumRespuestasHardware.PARQUEADERO_SIN_CUPO,  // "21"
            EnumRespuestasSolicitud.CONSUMO_AUTORIZADO => EnumRespuestasHardware.CONSUMO_AUTORIZADO,  // "21"
            EnumRespuestasSolicitud.CONSUMO_NO_AUTORIZADO => EnumRespuestasHardware.CONSUMO_NO_AUTORIZADO,  // "21"

            _ => EnumRespuestasHardware.INGRESO_DENEGADO   // defecto: ingreso no autorizado
        };

        return codigo;
    }

    /// <summary>
    /// limpia la cadena obtenida de caracteres especiales
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private static string EscapeAndUpperCase(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        return input.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt").ToUpper();
    }

    #endregion


    #region Funciones Obsoletas (no usadas al parecer)

    /// <summary>
    /// recibe una peticion de comando ack
    /// actualmente solo registra log y ya, no genera respuesta
    /// </summary>
    /// <param name="ip"></param>
    /// <returns></returns>
    [Obsolete]
    private async Task<byte[]?> ProcesarAckAsync(string ip)
    {
        await _logger.EscribirAsync(ComunicacionConEquipos.RecepcionComandoAck, ip);
        //return _respuesta.Construir((int)EnumRespuestaObjetivo.comandoAck);
        return null;
    }

    /// <summary>
    /// procesa la solicitud del comando de cierre automatico
    /// </summary>
    /// <param name="ip"></param>
    /// <returns></returns>
    [Obsolete]
    private async Task<byte[]?> ProcesarCierreAutomaticoAsync(string ip)
    {
        // hora actual
        var ahora = TimeOnly.FromDateTime(DateTime.Now);

        // valida si el cierre automatico esta fuera de horario
        if (ahora < HoraCierreInicio || ahora > HoraCierreFin)
        {
            await _logger.EscribirAsync($"{ComunicacionConEquipos.CerradoAutomaticoFueraDeHorario} -- ({ahora}) - ({HoraCierreInicio} a {HoraCierreFin})", ip);
            return null;
        }

        // proceso de cierre automatico
        await _logger.EscribirAsync(ComunicacionConEquipos.CerradoAutomatico, ip);

        var forzado = await _db.ObtenerEstadoForzadoAsync(ip);

        if (forzado == EnumForzadoPuerta.FORZADO_PUERTA_CERRADA)
        {
            return _respuesta.Construir((int)EnumRespuestaObjetivo.forzarCierrePuerta);
        }

        // forzado abierta no responde nada
        //return _respuesta.Construir((int)EnumRespuestaObjetivo.forzarAperturaPuerta);
        return null;
    }

    /// <summary>
    /// metodo usado para registrar la actividad como tal
    /// </summary>
    /// <param name="lectura"></param>
    /// <returns></returns>
    [Obsolete]
    private async Task<byte[]?> ProcesarRegistroActividadAsync(LecturaDispositivo lectura)
    {

        var ip = lectura.IpLector;

        // log de indicar que uso (cedula o tarjeta)
        await _logger.EscribirAsync($"METODO USADO: {(lectura.TramaUtf8.ToUpper().StartsWith(Acronimos.IndicativoCedula) ? "DOCUMENTO" : "TARJETA")}", ip);

        // en caso de ser tarjeta se valida la informacion 
        if (lectura.TramaUtf8.ToUpper().StartsWith(Acronimos.IndicativoTarjeta))
        {
            // valida si es una trama valida
            if (!long.TryParse(lectura.TramaUtf8.ToUpper().Replace(Acronimos.IndicativoTarjeta, ""), out var _))
            {
                await _logger.EscribirAsync($"{LecturaDeDatos.TarjetaNoValida} {lectura.TramaUtf8}", ip);
                return _respuesta.Construir((int)EnumRespuestaObjetivo.tarjetaNoValida);
            }
        }

        // log de cual es el documento o tarjeta que va a validar acceso
        await _logger.EscribirAsync($"{BaseDatos.EnvioActividad} serial={lectura.TramaUtf8}", ip);

        await _db.ValidarAccesoTarjetaAsync(TiposActividadLector.LOGS, ip, lectura.TramaUtf8, lectura.Cufe);
        await _logger.EscribirAsync(BaseDatos.RegistroActividad, ip);

        return null;
    }


    #endregion
    
}