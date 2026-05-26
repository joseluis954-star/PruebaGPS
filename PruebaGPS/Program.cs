using Microsoft.EntityFrameworkCore;
using PruebaGPS.Models;
using PruebaGPS.Servicios;

var builder = WebApplication.CreateBuilder(args);
//Controladores: Registra las clases que van a recibir las peticiones HTTP (Las rutas del API)
builder.Services.AddControllers();
//Swagger: Herramientas para que podamos probar los Endpoints visualmente desde el navegador
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//Inyeccion del contexto
builder.Services.AddDbContext<IncidenciasGPSContext>(options =>
{   //Le indicamos a Entity Framework que use el motor de SQL Server y que extraiga la conexion del archivo appsettings.json
    options.UseSqlServer(builder.Configuration.GetConnectionString("conexion"));
});
//Registramos el servicio de telemetria y su cliente HTTP adjunto
builder.Services.AddHttpClient<ITelemetriaService, TelemetriaService>();
var app = builder.Build();

// === TRUCO DE EMERGENCIA: AUTOCREACIÓN DE BASE DE DATOS ===
// Usamos este bloque para obligar a .NET a crear la base de datos en LocalDB 
// al dar "Play", saltándonos los bloqueos de seguridad de la consola de migraciones.
using (var scope = app.Services.CreateScope())
{
    var servicios = scope.ServiceProvider;
    try
    {
        var contexto = servicios.GetRequiredService<IncidenciasGPSContext>();
        // Esta línea crea la base de datos y las tablas si no existen en tu PC
        contexto.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al auto-crear la base de datos: {ex.Message}");
    }
}

//El Pipeline: Configura que herramientas se configuran al momento de que la API ya esta corriendo
if (app.Environment.IsDevelopment())
{   //Activa la pantalla visual de Swagger para hacer pruebas de desarrollo
    app.UseSwagger();
    app.UseSwaggerUI();
}
//Permite que el sistema valide seguridad (Si se requiere en el futuro)
app.UseAuthorization();
app.UseDefaultFiles(); // Le dice a .NET que busque el archivo index.html automáticamente
app.UseStaticFiles();  // Le da permiso de abrir la carpeta wwwroot
//Mapea y activa las rutas de los controladores automaticos de .NET
app.MapControllers();

app.Run();
