using Dapper;
using escuchadorQrTarjetas.Domain.Constants;
using escuchadorQrTarjetas.Domain.Enums;
using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

namespace escuchadorQrTarjetas.Services.Persistence;

/// <summary>
/// Implementación de IDatabaseService.
/// Contiene todas las consultas a base de datos del sistema.
/// </summary>
public class DatabaseOperations : IDatabaseService
{

    private readonly DbConnectionFactory _factory;
    private readonly IMapeoUsoEnum _mapeo;
    private readonly ILoggerService _logger;

    /// <summary>
    /// constructor de la clase, recibe por medio de inyeccion la conexion
    /// a la bd y el mapeo usando las enumeraciones
    /// </summary>
    /// <param name="factory"></param>
    /// <param name="mapeo"></param>
    public DatabaseOperations(DbConnectionFactory factory, IMapeoUsoEnum mapeo, ILoggerService logger)
    {
        _factory = factory;
        _mapeo = mapeo;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el puerto de socket desde los parámetros del sistema.
    /// </summary>
    public async Task<string> ObtenerPuertoSocketAsync()
    {
        using var conexion = _factory.Crear();

        return await conexion.ExecuteScalarAsync<string>("SELECT \"ADM\".\"FN_ADM__OBTENER_PARAMETRO\"('puertoServicioUno')") ?? "0";
    }

    /// <summary>
    /// Obtiene el puerto por el cual se reciben los comandos TCP 
    /// se configura desde la base de datos
    /// </summary>
    public async Task<string> ObtenerPuertoComandosAsync()
    {
        using var conexion = _factory.Crear();

        return await conexion.ExecuteScalarAsync<string>("SELECT \"ADM\".\"FN_ADM__OBTENER_PARAMETRO\"('puertoComandosRemotos')") ?? "0";
    }


    /// <summary>
    /// Verifica si el lector está activo en el sistema usando la ip 
    /// recibida como identificador
    /// </summary>
    public async Task<EnumEstadoLector> ObtenerEstadoLectorAsync(string ip)
    {
        try
        {
            using var conexion = _factory.Crear();

            var resultado = await conexion.ExecuteScalarAsync<string>(
                "SELECT (\"SCA\".\"FN_SCA__ACTIVIDAD\"(@tipo, ARRAY[@ip]))[1]",
                new { tipo = TiposActividadLector.ESTADO, ip }
            );

            // resultado viene como "{0}" o "{1}"
            var valor = resultado?.Split(['{', ',', '}'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

            return _mapeo.ParsearEnumEstadoLector(valor);

        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{BaseDatos.ErrorEstadoLector} {ex.Message}", ip);
            return EnumEstadoLector.INACTIVO;
        }
    }

    /// <summary>
    /// Verifica el proceso de forzado de puerta.
    /// 1 = puerta abierta | 0 = puerta cerrada
    /// </summary>
    public async Task<EnumForzadoPuerta> ObtenerEstadoForzadoAsync(string ip)
    {
        try
        {
            // abre la conexion a la bd
            using var conexion = _factory.Crear();

            // ejecuta la consulta al pl requerido
            var resultado = await conexion.ExecuteScalarAsync<string>(
                "SELECT \"SCA\".\"FN_SCA__CIERRE_SALONES\"(@ip)",
                new { ip }
            ) ?? "0";

            // parsea la respuesta al tipo de dato de la enumeracion para facil uso
            return _mapeo.ParsearEnumForzadoPuerta(resultado);
        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{BaseDatos.ErrorEstadoForzadoCierre} {ex.Message}", ip);
            return EnumForzadoPuerta.FORZADO_PUERTA_CERRADA;
        }
    }

    /// <summary>
    /// esta funcion se encarga de recibir una respuesta rapida de lo que debe de realizar el 
    /// lector
    /// </summary>
    /// <param name="tipo"></param>
    /// <param name="ip"></param>
    /// <param name="serial"></param>
    /// <returns></returns>
    public async Task<RespuestaPlActividad> ValidarAccesoTarjetaAsync(string tipo, string ip, string serial, string cufe = Acronimos.NoAplica)
    {
        try
        {
            using var conexion = _factory.Crear();

            var raw = await conexion.ExecuteScalarAsync<object>(
                "SELECT \"SCA\".\"FN_SCA__ACTIVIDAD\"(@tipo, ARRAY[@ip, @serial, @cufe])",
                new { tipo, ip, serial, cufe }
            ) ?? throw new InvalidOperationException(BaseDatos.RetornoDePlVacia);

            // conversión segura
            var resultado = (raw as System.Collections.IEnumerable)?
                .Cast<object>()
                .Select(x => x?.ToString() ?? string.Empty)
                .ToArray()
                ?? throw new InvalidOperationException(BaseDatos.RetornoDePlNoValido)
            ;

            // helper para evitar errores por índices
            string Get(int index) => index < resultado.Length ? resultado[index] : string.Empty;

            // segun el codigo por defecto de ValorDefecto1 se mapean algunos datos

            return new RespuestaPlActividad
            {
                CodigoRespuesta = _mapeo.ParsearEnumRespuestaSolicitud(Get(0)),
                ValorDefecto1 = Get(1),
                Identificacion = Get(2),
                CodigoTipoIdentificacion = Get(3),
                TipoIdentificacion = Get(4),
                Nombre = Get(5),
                PrimerApellido = Get(6),
                SegundoApellido = Get(7),
                CodigoSubclase = Get(8),
                NombreSubclase = Get(9),
                valorVacio1 = Get(10),
                valorDefecto2 = Get(11),
                ValorVacio2 = Get(12),
                ValorVacio3 = Get(13),
                CodigoHardware = Get(14) == "0" ? EnumTipoHardware.CPCA : EnumTipoHardware.MINI2440,
                InfoCompra = Get(15),
                CodigoDiaParaPermiso = Get(16)
            };

        }
        catch (InvalidOperationException)
        {
            // re-lanza excepciones propias del PL sin envolver
            throw;
        }
        catch (Exception ex)
        {
            await _logger.EscribirAsync($"{BaseDatos.ErrorComprobacionValidacion} {ex.Message}", ip);
            throw new InvalidOperationException($"{BaseDatos.ErrorComprobacionValidacion} para '{serial}' desde IP '{ip}'.", ex);
        }
    }

}
