// Crea el configurador que lee appsettings.json y prepara los servicios.
var builder = WebApplication.CreateBuilder(args);

// Registra Razor Pages para ejecutar los métodos OnGet y OnPost de cada página.
builder.Services.AddRazorPages();

// Construye la aplicación con los servicios registrados arriba.
var app = builder.Build();

// Fuera del entorno de desarrollo, los errores sin manejar se muestran en /Error.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // En HTTPS, indica al navegador que use conexiones seguras en visitas posteriores.
    app.UseHsts();
}

// Redirige peticiones HTTP a HTTPS cuando hay un puerto HTTPS configurado.
app.UseHttpsRedirection();

// Identifica el destino de la petición según su URL.
app.UseRouting();

// Aplica las reglas de acceso de los destinos que las declaran.
app.UseAuthorization();

// Publica archivos como CSS y JavaScript.
app.MapStaticAssets();
// Conecta las URLs con las páginas de la carpeta Pages y sus archivos estáticos.
app.MapRazorPages()
   .WithStaticAssets();

// Inicia el servidor y espera peticiones del navegador.
app.Run();
