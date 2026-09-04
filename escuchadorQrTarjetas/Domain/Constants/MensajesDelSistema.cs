namespace escuchadorQrTarjetas.Domain.Constants;

/// <summary>
/// 
/// clase estatica con la cual se puede manejar 
/// todo lo relacionado a los mensajes del sistema 
/// 
/// <author>cristhian loaiza</author>
/// 
/// </summary>
public static class MensajesDelSistema
{
    /// <summary>
    /// mensajes de informacion general del sistema 
    /// </summary>
    public static class InformacionGeneral
    {
        public const string IncioDelSistema = "Se inicializa el sistema de control de acceso SCA";
        public const string CierreDelSistema = "Se finaliza el sistema de control de acceso SCA";

        public const string CargaDeParametrosIniciales = "Inicio de la carga de los parametros inicales";
        public const string CargaDeParametrosInicialesCorrecta = "Carga de configuracion basica correcta";
        public const string ErrorAlObtenerSeccionDeParametros = "La seccion indicada para la carga de parametrizacion basica no esta presente";

        public const string FalloDeCargaDeInformacion = "Error al cargar la configuracion a utilizar";
        public const string ErrorAlCargarParametrosIniciales = "No se pudo cargar la informacion de los parametros iniciales";

        public const string IncializacionServidorTcp = "Se inicializa el servidor TCP";
        public const string ServidorTcpActivo = "Servidor TCP activo";
        public const string ServidorTcpComandosActivo = "Servidor TCP para comandos activo";
        public const string DetencionManualServidorTcp = "Se detiene el servidor TCP por indicacion del usuario con comando manual";
        public const string ErrorEnServidorTcp = "Error critico en el servidor";
        public const string DetencionServidorTcp = "Se detiene el servidor TCP";

        public const string InicioRegistroDeServicios = "Se inicia el registro de servicios a usar";
        public const string RegistroDeServiciosCorrecto = "Servicios registrados correctamente";

        public const string SenialDeFinalizacionServicio = "Se recibe la señal de finalizacion del servicio";

        public const string DireccionIp = "Direccion Ip del equipo: ";
        public const string DireccionIpServidorNoValida = "La IP de servidor configurada no es valida";
        public const string ServidorActivoEN = "El servidor esta corriendo en:";
        public const string ServidorComandosActivoEN = "El servidor para comandos remotos esta corriendo en:";

        public const string TipoHardware = "El tipo de hardware es: ";
        public const string TipoDatos = "Tipo de dato es: ";
        public const string RespuestaProcesoAcceso = "La respuesta de la operacion es: ";
        public const string ErrorGeneral = "Mensaje generico. Ocurrio un error en el sistema durante el proceso";
    }

    /// <summary>
    /// mensajes asociados a la base de datos
    /// </summary>
    public static class BaseDatos
    {
        public const string ErrorDeParametrizacionBase = "Hace falta la configuracion de la cadena de conexion.";

        public const string ObtencionPuertoBase = "Se realiza consulta del puerto base usado para configuracion TCP";
        public const string ErrorObtencionPuertoBase = "No se logro obtener la informacion del puerto TCP base configurado";
        public const string PuertoBase = "El puerto registrado para configuracion TCP es:";

        public const string ErrorEstadoLector = "Error al obtener el estado del lector desde la base de datos";
        public const string ErrorEstadoForzadoCierre = "Error al obtener el estado del forzado de cierre desde la base de datos";
        public const string ErrorComprobacionValidacion = "Error al comprobar validacion de acceso";

        public const string RetornoDePlNoValido = "La respuesta del PL no es valida para la operacion";
        public const string RetornoDePlVacia = "La respuesta del PL fue sin informacion";

        public const string Conectado = "Conexion a base de datos activa";
        public const string NoConectado = "No se puede conectar a la base de datos";
        public const string CierreDeConexion = "Conexion a base de datos finalizada";
        public const string ErrorDeCierreDeConexion = "No se pudo cerrar la conexion a base de datos";
        public const string EnvioActividad = "Se envia la actividad a la BD";
        public const string RegistroActividad = "Actividad registrada";
    }

    /// <summary>
    /// mensajes de la comunicacion con los equipos
    /// </summary>
    public static class ComunicacionConEquipos
    {

        public const string ConexionAceptada = "Conexion de comunicacion Aceptada";

        public const string CierreDeConexion = "Conexion de comunicacion finalizada";
        public const string CierreDeConexionPorCliente = "Se finaliza la conexion por peticion del cliente";
        public const string CierreDeConexionPorTimeOut = "Conexion de comunicacion finalizada por tiempo excedido";

        public const string ActivandoLector = "Se esta activando el lector";
        public const string InactivandoLector = "El lector esta siendo inactivado";
        public const string LectorInactivo = "El lector esta inactivado";

        public const string EstadoLector = "Estado del lector: ";
        public const string RecepcionComandoAck = "Se recibio comando ACK";
        public const string EnvioComandoAck = "Se envio comando ACK al lector";

        public const string CerradoAutomatico = "Proceso de cerrado automatico iniciado";
        public const string ErrorEnCerradoAutomatico = "No se pudo realizar el cerrado automatico";
        public const string CerradoAutomaticoFueraDeHorario = "El cerrado automaticoesta fuera de rango horario";

        public const string DatoDeRespuestaNecesario = "Es necesario indicar el objetivo de respuesta";

        public const string ErrorProcesandoCliente = "Error al procesar la peticion del cliente";

        public const string ComandoRemotoProcesado = "La apertura remota fue activada correctamente, puede continuar con el ingreso.";
    }

    /// <summary>
    /// mensajes asociados a la lectura de la informacion 
    /// </summary>
    public static class LecturaDeDatos
    {
        public const string TramaNoValida = "la trama recibida no tiene la estructura requerida";
        public const string ErrorDeProcesamiento = "No se pudo realizar el proceso de manipulacion de trama";

        public const string FormatoUtf8 = "Informacion obtenida en formato UTF8";
        public const string TramaIncorrecta = "La trama recibida no esta formada de forma correcta para este sistema";

        public const string InformacionLeida = "Informacion leida";
        public const string FinalInformacionLeida = "Finalizacion de la informacion recibida";
        public const string InformacionLeidaNoValida = "La informacion leida no es valida para el sistema";
        public const string FalloEnLaValidacionDeAcceso = "Error en el procesamiento de la validacion";

        public const string ErrorEnFormatoDeFechaQr = "El formato de la fecha en el QR no es valido, debe ser: dd/mm/aaaa";
        public const string ErrorEnFormatoDeHoraQr = "El formato de la hora en el QR no es valido, debe ser: hh:mm:ss";

        public const string QrNoValido = "La informacion del QR leido no es valida para el sistema";
        public const string QrExpirado = "El Qr leido esta expirado";
        public const string QrActivo = "El Qr leido esta activo";
        public const string TramaQrNoValida = "La trama de qr leida no es valida";
        public const string CedulaQrValida = "La cedula contenida en la trama del qr leida es valida";
        public const string CedulaQrNoValida = "La cedula contenida en la trama del qr leida no es valida";
        public const string FechaQrNoValida = "La fecha contenida en la trama del qr leida no es valida";

        public const string ProcesoDeValidacion = "Se realiza proceso de validacion para el serial o documento";
        public const string RespuestaAGenerar = "Luego de procesar se organiza la respuesta con el siguiente valor";

        public const string TarjetaNoValida = "La tarjeta presentada no es valida para el sistema";
        public const string TarjetaLeida = "La tarjeta leida es: ";

        public const string CedulaLeida = "La cedula leida es: ";
        public const string TarjetaCedulaErronea = "La tarjeta o cedula leida presentan un error en el sistema";

        public const string LecturaNoValidaOQRVencido = "La lecura no ha sido valida, si usa qr posiblemente este este expirado o no tenga la trama correcta";

    }

    /// <summary>
    /// mensajes asociados a la lectura de cufe de la DIAN
    /// </summary>
    public static class LecturaCufeDian
    {
        public const string InformacionCufe = "El cufe ha sido leido";
        public const string DocumentoDianNoValido = "El documento de persona DIAN configurado no es valido";
    }

    /// <summary>
    /// acronimos usados para identificar acciones o demas 
    /// </summary>
    public static class Acronimos
    {
        public const string NoAplica = "NA";
        public const string Si = "S";
        public const string No = "N";
        public const string Cufe = "CUFE";
        public const string IndicativoCedula = "C";
        public const string IndicativoTarjeta = "T";
        public const string IndicativoRamaAcceso = "0";
        public const string IndicativoRamaEntrega = "1";

    }
}
