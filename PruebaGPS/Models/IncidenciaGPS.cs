using System;
using System.ComponentModel.DataAnnotations;

namespace PruebaGPS.Models 
{
    public class IncidenciaGPS
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NumeroEconomico { get; set; } = string.Empty;

        [Required]
        public string NombreUnidad { get; set; } = string.Empty;

        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }

        public DateTime FechaHoraPosicion { get; set; }

        [Required]
        public string Incidencia { get; set; } = string.Empty;

        public DateTime FechaHoraIncidencia { get; set; }
    }
}
