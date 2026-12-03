# Control de inventario

1. Extrae el ZIP y abre `hackaton.slnx` en Visual Studio.
2. Inicia el proyecto con F5. La aplicación usa la instancia local `.\SQLEXPRESS01` y la base `SupermercadoDB` mediante autenticación de Windows. En el equipo donde se corrigió el proyecto, esa base ya existe.
3. Para instalar la base en otra instancia, ejecuta `SupermercadoDB.sql` en SQL Server Management Studio conectado a esa instancia. Después, ajusta `Server` en `ConnectionStrings.Supermercado` de `appsettings.json`. En JSON, escribe la barra de la instancia como `\\`, por ejemplo `.\\SQLEXPRESS`.

El script crea y llena las tablas que faltan. Las tablas existentes conservan sus productos.

También puedes iniciar la aplicación con `dotnet run --project PracticaRepaso2RicardoChavero/hackaton.csproj --launch-profile http` desde esta carpeta. Abre `http://localhost:5095`. El proyecto requiere el SDK de .NET 10.

## Archivos de configuración

- La solución `hackaton.slnx` indica qué proyecto abre Visual Studio. El archivo `.csproj` define la versión de .NET y los paquetes requeridos.
- `appsettings.json` guarda `ConnectionStrings.Supermercado`, los niveles de registro y los nombres de host permitidos. `Integrated Security=True` usa la cuenta de Windows. `Encrypt=True` cifra la conexión y `TrustServerCertificate=True` permite usar el certificado de la instancia local sin validar su cadena de confianza. `Connect Timeout=5` limita la espera inicial a cinco segundos.
- `appsettings.Development.json` habilita detalles de Razor y establece niveles de registro para el entorno de desarrollo.
- `Properties/launchSettings.json` define los perfiles HTTP y HTTPS, sus puertos y el entorno de desarrollo. Visual Studio usa estos perfiles para iniciar el proyecto y abrir el navegador.
- `wwwroot/lib` contiene Bootstrap y jQuery con sus complementos. `wwwroot/favicon.ico` es el icono de la pestaña. `wwwroot/js/site.js` queda disponible para scripts propios.
