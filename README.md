# 🦉 Escuchador de Lectura QR y Tarjeta por TCP

> Servidor TCP en C# para recibir y procesar tramas desde lectores de códigos QR y tarjetas RFID/NFC,
> con validación de acceso contra PostgreSQL y respuesta en tiempo real al dispositivo lector.

![C#](https://img.shields.io/badge/C%23-100%25-239120?style=flat-square&logo=csharp)
![.NET](https://img.shields.io/badge/.NET-8.0%2B-512BD4?style=flat-square&logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-requerido-4169E1?style=flat-square&logo=postgresql)
![License](https://img.shields.io/github/license/Thiago4237/escuchador_lectura_qr_y_tarjeta_por_tcp?style=flat-square)

---

## 📖 ¿Qué hace?

Servicio de escucha TCP que actúa como puente entre lectores físicos y una base de datos de control de acceso:

- Levanta un servidor TCP que acepta múltiples conexiones simultáneas de lectores físicos
- Parsea las tramas recibidas (QR, tarjeta, cédula, comandos de estado)
- Consulta PostgreSQL mediante funciones PL para validar acceso en tiempo real
- Construye y retorna la trama de respuesta adecuada según el tipo de hardware (`CPCA` o `MINI2440`)
- Registra logs en consola con color por sección y en archivos `.txt` por IP y por día

---

## 🚀 Características

- [x] Servidor TCP con soporte para múltiples clientes simultáneos
- [x] Procesamiento completamente asíncrono (`async/await`)
- [x] Scope de DI por conexión — aislamiento total entre clientes
- [x] Logs en consola con colores y en archivo simultáneamente
- [x] Apagado limpio con `Ctrl+C` sin cortar conexiones abruptamente
- [x] Puerto TCP configurable desde base de datos al arranque
- [x] Soporte para dos tipos de hardware con tramas distintas

---

## 🛠️ Tecnologías

| Tecnología | Propósito |
|------------|-----------|
| C# 12 / .NET 8 | Lenguaje y framework principal |
| `System.Net.Sockets` | Comunicación TCP |
| Dapper | Acceso a base de datos |
| PostgreSQL | Base de datos y funciones PL |
| `Microsoft.Extensions.DependencyInjection` | Inyección de dependencias |
| `async/await` | Programación asíncrona |

---

## 📦 Instalación

### Requisitos previos

- [.NET 8+](https://dotnet.microsoft.com/download)
- PostgreSQL con las funciones PL requeridas (`FN_SCA__ACTIVIDAD`, `FN_ADM__OBTENER_PARAMETRO`, etc.)
- Puerto de firewall habilitado para el puerto configurado en BD
- Acceso de red entre el servidor y los lectores físicos

### Clonar y compilar

```bash
git clone https://github.com/Thiago4237/escuchador_lectura_qr_y_tarjeta_por_tcp.git
cd escuchador_lectura_qr_y_tarjeta_por_tcp
dotnet restore
dotnet build
```

---

## ⚙️ Configuración

Copia `appsettingsDevelop.json` y renómbralo como `appsettings.json`:

```bash
cp appsettingsDevelop.json appsettings.json
```

Edita las secciones necesarias:

```json
{
  "Tcp": {
    "IpServidor": "0.0.0.0",
    "Puerto": 0,
    "TimeoutMs": 5000
  },
  "Aes": {
    "Key": "",
    "Iv": ""
  },
  "Logger": {
    "DirectorioLog": "C:/logs",     
    "IpServidor": "127.0.0.1"
  },
  "ManejoQr": {
    "UsoDeQrCufe": "S"
  },
  "ConnectionStrings": {
    "Default": "Host=...;Database=...;Username=...;Password=..."
  }
}
```

> ⚠️ `appsettings.json` está en `.gitignore` y **nunca se sube al repositorio** — contiene credenciales sensibles.

> 💡 El puerto TCP se obtiene automáticamente desde la base de datos al arrancar mediante `FN_ADM__OBTENER_PARAMETRO`. El valor `"Puerto": 0` en el JSON es ignorado.

---

## ▶️ Ejecución

```bash
# Desarrollo
dotnet run --project escuchadorQrTarjetas

# Producción
dotnet publish -c Release -o ./publish
./publish/escuchadorQrTarjetas
```

Para detener el servidor limpiamente: `Ctrl + C`

---

## 🗂️ Estructura del proyecto

```
escuchadorQrTarjetas/
├── Domain/
│   ├── Constants/       # Constantes del sistema (tipos de actividad, acrónimos, mensajes)
│   ├── Enums/           # Enumeraciones (estado lector, respuestas hardware, tipo hardware...)
│   └── Models/          # Modelos de configuración y datos (TcpSettings, RespuestaPlActividad...)
├── Interfaces/          # Contratos de servicios (IDatabaseService, ILoggerService...)
├── Services/
│   ├── Communication/   # Servidor TCP y handler por cliente (ServidorTcp, TcpClientHandler)
│   ├── Logger/          # Logs en consola y archivo (FileLogger)
│   ├── Persistence/     # Acceso a base de datos con Dapper (DatabaseOperations)
│   ├── Security/        # Cifrado AES (Encryption)
│   └── UseCases/        # Lógica de negocio principal (ProcesarAccesoUseCase)
└── Program.cs           # Arranque, DI y configuración
```

---

## 📡 Tipos de trama soportados

| Objetivo | Descripción | Estado |
|----------|-------------|--------|
| `ESTADO_LECTOR` | Verifica si el lector está activo en el sistema | ✅ Activo |
| `CEDULA_O_TARJETA` | Valida acceso por documento o tarjeta | ✅ Activo |
| `COMANDO_ACK` | Comando de confirmación del lector | ⚠️ Obsoleto |
| `CIERRE_AUTOMATICO` | Cierre automático de salones en horario configurado | ⚠️ Obsoleto |
| `REGISTRO_ACTIVIDAD` | Registro de actividad sin validación de acceso | ⚠️ Obsoleto |

---

## 📝 Logs

Los logs se generan en la ruta configurada en `Logger.DirectorioLog`, un archivo por IP por día:

```
SCA-{ip}-{yyyyMMdd}.txt
```
Ejemplo de línea:
```
[21/04/2026 14:32:10.123] [192.168.1.10] - CONEXION ACEPTADA
```

En consola, cada sección se muestra en color distinto para facilitar la lectura:
```
[21/04/2026 14:32:10.123]  [192.168.1.10]  CONEXION ACEPTADA
↑ gris                  ↑ cyan           ↑ blanco
```

---

## 🤝 Contribuciones

¡Las contribuciones son bienvenidas!

```bash
# 1. Fork el proyecto
# 2. Crea tu rama
git checkout -b feature/NuevaFuncionalidad

# 3. Commit con conventional commits
git commit -m 'feat: añade nueva funcionalidad'

# 4. Push y abre un Pull Request
git push origin feature/NuevaFuncionalidad
```

---

## 👤 Autor

**Thiago4237**

[![GitHub](https://img.shields.io/badge/GitHub-Thiago4237-181717?style=flat-square&logo=github)](https://github.com/Thiago4237)
[![GitLab](https://img.shields.io/badge/GitLab-santi42370-FC6D26?style=flat-square&logo=gitlab)](https://gitlab.com/santi42370)

---

💡 *¿Te fue útil este proyecto? ¡Déjale una ⭐ al repositorio!*