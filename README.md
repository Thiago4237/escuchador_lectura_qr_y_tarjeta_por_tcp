# 🦉 Escuchador de Lectura QR y Tarjeta por TCP

> Servidor TCP en C# con capacidades para recibir, procesar y responder a los equipos lectores conectados, con informacion acerca de si debe conceder paso o continuar con el bloqueo del acceso, esta basado en el uso de QR y RFID ademas de contar con validación en tiempo real (respuesta en menos de 2 segundos) del servidor al equipo cliente

![C#](https://img.shields.io/badge/C%23-100%25-239120?style=flat-square&logo=csharp)
![.NET](https://img.shields.io/badge/.NET-10.0%2B-512BD4?style=flat-square&logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-requerido-4169E1?style=flat-square&logo=postgresql)
![License](https://img.shields.io/github/license/Thiago4237/escuchador_lectura_qr_y_tarjeta_por_tcp?style=flat-square)

---

## 📖 ¿Qué hace?

Servicio de escucha TCP que actúa como puente entre lectores físicos y una base de datos de control de acceso:

- Levanta un servidor TCP que acepta múltiples conexiones simultáneas de lectores físicos
- Parsea las tramas recibidas (QR, tarjeta, cédula, comandos de estado)
- Consulta PostgreSQL mediante funciones PL para validar acceso en tiempo real
- Construye y retorna la trama de respuesta adecuada según el tipo de hardware 
- Registra logs en consola y en archivos `.txt` por IP y por día
- Puede hacer envio de tramas especificas haciendo comunicacion bidireccional con los equipos

---

## 🚀 Características

- Servidor TCP con soporte para múltiples clientes simultáneos
- Procesamiento completamente asíncrono (`async/await`)
- Scope de DI por conexión — aislamiento total entre clientes
- Logs en consola y en archivo simultáneamente
- Apagado limpio con `Ctrl+C` sin cortar conexiones abruptamente
- Puerto TCP configurable desde base de datos al arranque
- Soporte para tipos de hardware distintos
- Comunicacion para control remoto minimo de equipos

---

## 🛠️ Tecnologías

| Tecnología | Propósito |
|------------|-----------|
| C# / .NET | Lenguaje y framework principal |
| `System.Net.Sockets` | Comunicación TCP |
| Dapper | Acceso a base de datos |
| PostgreSQL | Base de datos y funciones PL |
| `Microsoft.Extensions.DependencyInjection` | Inyección de dependencias |
| `async/await` | Programación asíncrona |

---

## 📦 Instalación

### Requisitos previos

- [.NET](https://dotnet.microsoft.com/download)
- PostgreSQL con las funciones PL requeridas (`FN_SCA__ACTIVIDAD`, `FN_ADM__OBTENER_PARAMETRO`, etc.)
- Puerto de firewall habilitado para el puerto configurado en BD
- Acceso de red entre el servidor y los lectores físicos

---

## ⚙️ Configuración

Copia `appsettingsDevelop.json` y renómbralo como `appsettings.json`:


Edita las secciones necesarias:

```json
{
  "ConfiguracionGeneral": {
    "MaximoConexiones": 10,
    "MaximoEnIdle": 5,
    "MinimoEnIdle": 1,
    "TiempoEnIdle": 200
  },
  "Logger": {
    "IpServidor": "ip a usar",
    "DirectorioLog": "donde van a quedar los logs"
  },
  "ConnectionStrings": {
    "Default": "Host=.....;Port=....;Database=....;Username=....;Password=...."
  },
  "ManejoQr": {
    "MaximoMinutosVida": 99999,
    "UsoDeQrCufe": "N",
    "DocumentoPersonaCufe": "2222222222"
  },
  "Aes": {
    "IV": "codigo de 16 caracteres (es string pero lo ideal es que sean numeros en el string)",
    "SecretKey": "codigo de 16 caracteres (es string pero lo ideal es que sean numeros en el string)"
  },
  "Tcp": {
    "BufferSize": 1024,
    "TimeoutMs": 200
  }
}
```

> ⚠️ `appsettings.json` está en `.gitignore` y **nunca se sube al repositorio** — contiene credenciales sensibles.

> 💡 El puerto TCP se obtiene automáticamente desde la base de datos al arrancar mediante `FN_ADM__OBTENER_PARAMETRO`. El valor `"Puerto": 0` en el JSON es ignorado.


---

## 🗂️ Estructura del proyecto

```
escuchadorQrTarjetas/
├── Domain/
│   ├── Constants/       # Constantes del sistema 
│   ├── Enums/           # Enumeraciones 
│   └── Models/          # Modelos de configuración y datos
├── Interfaces/          # Contratos de servicios 
├── Services/
│   ├── Communication/   # Servidor TCP y handler por cliente
│   ├── Logger/          # Logs en consola y archivo
│   ├── Persistence/     # Acceso a base de datos con Dapper
│   ├── Security/        # Cifrado AES
│   └── UseCases/        # Lógica de negocio principal
├── Buho.cs              # Firma de arranque
└── Program.cs           # Arranque, DI y configuración
```

---

## 📡 Trama principales soportadas

| Objetivo | Descripción | Estado |
|----------|-------------|--------|
| `ESTADO_LECTOR` | Verifica si el lector está activo en el sistema | ✅ Activo |
| `CEDULA_O_TARJETA` | Valida acceso por documento o tarjeta | ✅ Activo |
| `APERTURA_REMOTA` | Comando de confirmación de paso libre para activacion del lector | ✅ Activo |

---

## 📝 Logs

Los logs se generan en la ruta configurada en el json, en esa ubicacion se genera un archivo por cada IP conectada cada día:

```
SCA-{ip}-{yyyyMMdd}.txt
```
Ejemplo de línea:
```
[21/04/2026 14:32:10.123] [192.168.1.10] - CONEXION ACEPTADA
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