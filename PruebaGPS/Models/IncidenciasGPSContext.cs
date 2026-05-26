using Microsoft.EntityFrameworkCore;

namespace PruebaGPS.Models
{
    //Se aplica herencia para que IncidenciasGPSContext tenga de DbContext
    //la capacidad de abrir conexiones, rastrear cambios y mapear 
    //nuestras clases hacia las tablas de la base de datos sin tener que programar esa logica desde cero
    public class IncidenciasGPSContext : DbContext
    {
        //Constructor que recibe la configuracion del ConnectString de Program.cs con usuario, contraseña y la IP del servidor 
        public IncidenciasGPSContext(DbContextOptions<IncidenciasGPSContext>options)
            : base(options) //Manda la informacion a la clase padre de Microsoft para que pueda conectarse
        {
        }
        //DbSet Representa una tabla fisica en SQL Server y que cada renglon tenga la estructura del molde IncidenciaGPS
        public DbSet<IncidenciaGPS> HistoricoIncidencias { get; set; } //Cuando tengamos que buscar o guardar informacion, lo haremos interactuando aqui directamente

        protected override void OnModelCreating(ModelBuilder modelBuilder) //Sobre escribe antes de construir la tabla
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IncidenciaGPS>()
                .Property(p => p.Latitud)
                .HasColumnType("decimal(18,6)");//Cuando se crean las columnas se configuran para que soporten hasta 18 digitos, de los cuales 6 digitos seran puramente decimales...

            modelBuilder.Entity<IncidenciaGPS>()
                .Property(p => p.Longitud)
                .HasColumnType("decimal(18,6)");//... garantiza que el almacenamiento de la ubicacion en el servidor mantenga la exactitud del GPS externo
        }
    }
}
