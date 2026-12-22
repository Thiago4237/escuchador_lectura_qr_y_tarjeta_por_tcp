using escuchadorQrTarjetas.Domain.Models;
using escuchadorQrTarjetas.Interfaces;
using escuchadorQrTarjetas.Services;
using escuchadorQrTarjetas.Services.Communication;
using escuchadorQrTarjetas.Services.Logger;
using escuchadorQrTarjetas.Services.Persistence;
using escuchadorQrTarjetas.Services.Security;
using escuchadorQrTarjetas.Services.UseCases;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Sockets;
using static escuchadorQrTarjetas.Buho;
using static escuchadorQrTarjetas.Domain.Constants.MensajesDelSistema;

#region ARRANQUE

// buho de bienvenida
MostrarPantallaBienvenida();
Log(InformacionGeneral.IncioDelSistema);

// configuraciones basicas
var config = CargarConfiguracion();
var provider = RegistrarServicios(config);
var cts = ConfigurarCancelacion();

// obtencion del puerto desde base de datos
if (!await InicializarPuertoAsync(provider, config)) return;

// buho con mensaje de configuracion lista
Log(InformacionGeneral.IncializacionServidorTcp);
Thread.Sleep(1500);
MostrarPantallaConfigLista();

// activacion del servidor TCP
var servidor = provider.GetRequiredService<ServidorTcp>();
var servidorComandos = provider.GetRequiredService<ServidorTcpComandos>();

await Task.WhenAll(
    servidor.IniciarAsync(cts.Token),
    servidorComandos.IniciarAsync(cts.Token)
);

// cuando se finaliza el servidor
Log(InformacionGeneral.CierreDelSistema);
MostrarPantallaDespedida();

#endregion

#region CONFIGURACION BASICA

/// <summary>
/// esta funcion se encarga de cargar las configuraciones 
/// desde el archivo json usadas como parametrizacion basica 
/// del aplicativo
/// </summary>
/// <returns></returns>
static IConfiguration CargarConfiguracion()
{
    Log(InformacionGeneral.CargaDeParametrosIniciales);

    var config = new ConfigurationBuilder()
        .AddJsonFile(
            Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
            optional: false,
            reloadOnChange: false
        )
        .Build()
    ;

    Log(InformacionGeneral.CargaDeParametrosInicialesCorrecta);

    return config;
}

/// <summary>
/// esta funcion se encarga de realizar el registro de los 
/// servicios con los cuales el aplicativo se surte para trabajar de 
/// forma correcta
/// </summary>
/// <returns></returns>
static ServiceProvider RegistrarServicios(IConfiguration config)
{
    try
    {
        Log(InformacionGeneral.InicioRegistroDeServicios);

        var tcpSettings = ObtenerSeccion<TcpSettings>(config, "Tcp");
        var aesConfig = ObtenerSeccion<AesConfig>(config, "Aes");
        var loggerSettings = ObtenerSeccion<LoggerSettings>(config, "Logger");
        var qrSettings = ObtenerSeccion<ManejoQr>(config, "ManejoQr");
        var connString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException(BaseDatos.ErrorDeParametrizacionBase)
        ;

        var services = new ServiceCollection();

        // configuraciones
        services.AddSingleton(tcpSettings);
        services.AddSingleton(loggerSettings);
        services.AddSingleton(qrSettings);
        services.AddSingleton(Options.Create(aesConfig));

        // persistencia
        services.AddSingleton(new DbConnectionFactory(connString));
        services.AddScoped<IDatabaseService, DatabaseOperations>();

        // dominio
        services.AddSingleton<IEncrypterService, Encryption>();
        services.AddSingleton<IMapeoUsoEnum, MapeoUsoEnums>();
        services.AddSingleton<IProcesarTrama, ProcesarTrama>();
        services.AddSingleton<ILoggerService, FileLogger>();

        // comunicación — Scoped: una instancia por conexión TCP
        services.AddScoped<RespuestaBuilder>();
        services.AddScoped<ICasoUsoAcceso, ProcesarAccesoUseCase>();
        services.AddScoped<TcpClientHandler>();
        services.AddScoped<ProcesarComandoRemoto>();

        // servidor — Singleton: vive toda la vida de la app
        services.AddSingleton<ServidorTcp>();
        services.AddSingleton<ServidorTcpComandos>();
        services.AddSingleton<AdminConexionesActivas>();

        Log(InformacionGeneral.RegistroDeServiciosCorrecto);

        return services.BuildServiceProvider();

    }
    catch (Exception ex)
    {
        LogError(ex.Message);
        throw new Exception(ex.Message, ex);
    }
}

/// <summary>
/// esta funcion se encarga de confiugrar la funcionalidad de cancelacion
/// de ejecucion del aplicativo mediante comandos de teclado
/// </summary>
/// <returns></returns>
static CancellationTokenSource ConfigurarCancelacion()
{
    var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) =>
    {
        e.Cancel = true;
        Log(InformacionGeneral.SenialDeFinalizacionServicio);
        cts.Cancel();
    };
    return cts;
}

/// <summary>
/// esta funcion se encarga de realizar la consulta del puerto por 
/// el cual los dispositivos van a cominicar y este aplicativo va
/// a recibir la informacion
/// </summary>
/// <returns></returns>
static async Task<bool> InicializarPuertoAsync(ServiceProvider provider, IConfiguration config)
{
    Log(BaseDatos.ObtencionPuertoBase);

    try
    {
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IDatabaseService>();
        var puerto = await db.ObtenerPuertoSocketAsync();
        var puertoComandos = await db.ObtenerPuertoComandosAsync();

        var tcpSettings = provider.GetRequiredService<TcpSettings>();
        tcpSettings.Puerto = int.Parse(puerto);
        tcpSettings.PuertoComandoRemoto = int.Parse(puertoComandos);
        tcpSettings.IpServidor = "0.0.0.0";
        // no se usa la ip del equipo ya que los comandos remotos requeririan cambio en el codigo de envio
        //tcpSettings.IpServidor = ObtenerIpLocal() ?? "0.0.0.0"; 

        Log($"{BaseDatos.PuertoBase} {tcpSettings.Puerto}");
        return true;
    }
    catch (Exception ex)
    {
        LogError($"{BaseDatos.ErrorObtencionPuertoBase} -- {ex.Message}");
        return false;
    }
}

/// <summary>
/// esta funcion se encarga de obtener la ip del 
/// servidor donde corre el aplicativo
/// </summary>
/// <returns></returns>
static string ObtenerIpLocal()
{
    using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
    socket.Connect("8.8.8.8", 65530);
    var endPoint = socket.LocalEndPoint as IPEndPoint;
    return endPoint?.Address.ToString() ?? "0.0.0.0";
}

/// <summary>
/// esta funcion se encarga de obtener la seccion especificada del archivo 
/// json, es usada principalmente para configurar servicios base
/// </summary>
/// <returns></returns>
static T ObtenerSeccion<T>(IConfiguration config, string seccion) where T : class =>
    config.GetSection(seccion).Get<T>()
    ?? throw new InvalidOperationException($"{InformacionGeneral.ErrorAlObtenerSeccionDeParametros} -- {seccion} en appsettings.json")
;

/// <summary>
/// pone en pantalla el log normal
/// </summary>
/// <returns></returns>
static void Log(string mensaje) => Console.WriteLine($"[{DateTime.Now:dd/MM/yyyy HH:mm:ss.fff}] {mensaje}");

/// <summary>
/// pone en pantalla el log de error
/// </summary>
/// <returns></returns>
static void LogError(string mensaje) => Console.Error.WriteLine($"[{DateTime.Now:dd/MM/yyyy HH:mm:ss.fff}] [ERROR] {mensaje}");

#endregion