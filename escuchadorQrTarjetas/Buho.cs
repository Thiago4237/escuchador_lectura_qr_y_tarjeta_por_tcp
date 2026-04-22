namespace escuchadorQrTarjetas;

public static class Buho
{
    /// <summary>
    /// esta funcion organiza las dos poses del buho de arranque 
    /// si se envia mensaje muestra cuadro de texto
    /// </summary>
    /// <returns></returns>
    public static string ConfigurarBuho(string? mensaje = null)
    {
        string buho = "";

        if (string.IsNullOrEmpty(mensaje))
        {
            buho = """

                          /\_/\
                         ( O,O ) 
                         (     )
                      ====="="===== 
                          \   /
                           )_( 

        """;
        }
        else
        {
            var caja = mensaje.Length + 4;
            var tope = $" _{new string('_', caja)}__";
            var fondo = $" |_{new string('_', caja)}_|";
            var contenido = $" |  {mensaje}    | ";

            buho = $"""

                          /\_/\         {tope}
                         ( O,O ) °°°°°°°{contenido}
                         (     )        {fondo}
                      ====="="=====      
                          \   /
                           )_( 

        """;
        }

        return buho;
    }

    /// <summary>
    /// esta funcion organiza el mensaje basico donde se ve la intro del sistema 
    /// ademas de la informacion de autor
    /// </summary>
    /// <returns></returns>
    public static void MostrarEstado(string? mensaje = null)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"""

        ╔══════════════════════════════════════════╗
        ║         ESCUCHADOR QR & TARJETAS         ║
        ╚══════════════════════════════════════════╝

        {ConfigurarBuho(mensaje)}

                        created by: 
        github.com/Thiago4237 - gitlab.com/santi42370
        _____________________________________________

        """);
        Console.ResetColor();
    }

    /// <summary>
    /// esta funcion se encarga de realizar el mostrado de los datos de inicio 
    /// como el indicativo del aplicativo y autor junto con el buho
    /// </summary>
    /// <returns></returns>
    public static void MostrarPantallaBienvenida()
    {

        MostrarEstado();
        Thread.Sleep(1500);

        MostrarEstado("Hola...");
        Thread.Sleep(2000);

        MostrarEstado();
        Thread.Sleep(1500);

        MostrarEstado("Iniciando sistema...");
        Thread.Sleep(2000);

        MostrarEstado();
        Thread.Sleep(800);

    }

    /// <summary>
    /// esta funcion se encarga de mostrar el mensaje de que todo inicializo 
    /// sin ningun problema
    /// </summary>
    /// <returns></returns>
    public static void MostrarPantallaConfigLista()
    {
        Console.Clear();

        MostrarEstado("configuraciones base listas...");
        Thread.Sleep(2000);

        MostrarEstado("El TCP tambien...");
        Thread.Sleep(2000);

        MostrarEstado();
        Thread.Sleep(1500);

        MostrarEstado("Nos vemos...");
        Thread.Sleep(1000);

        Console.Clear();
    }

    /// <summary>
    /// esta funcion se encarga de mostrar el mensaje del buho de despedida al 
    /// finalizar el sistema por medio de comando
    /// </summary>
    public static void MostrarPantallaDespedida()
    {
        Console.Clear();

        MostrarEstado("mmmm bueno...");
        Thread.Sleep(2000);

        MostrarEstado("hasta la proxima...");
        Thread.Sleep(2000);

        MostrarEstado();
        Thread.Sleep(1500);

        MostrarEstado("Adios...");
        Thread.Sleep(1000);

        Console.Clear();
    }


}
