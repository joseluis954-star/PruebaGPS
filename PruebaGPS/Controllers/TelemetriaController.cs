using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using PruebaGPS.Models;
using PruebaGPS.Servicios; 
using Microsoft.EntityFrameworkCore;

namespace PruebaGPS.Controllers
{
    [ApiController]
    [Route("api/[controller]")] //La ruta en el navegador sera: api/telemetria
    public class TelemetriaController : ControllerBase
    {   //Declaramos la propiedad interna
        private readonly ITelemetriaService _telemetriaService;
        private readonly IncidenciasGPSContext _contexto; // <- Agregamos esta variable interna
        //El constructor: Recibe el servicio y lo ASIGNA a la variable de arriba
        public TelemetriaController(ITelemetriaService telemetriaService, IncidenciasGPSContext contexto) 
        {
            _telemetriaService = telemetriaService;
            _contexto = contexto;
        }
        //Definimos una ruta tipo GET para consultar las posiciones
        [HttpGet("posiciones")]
        public async Task<IActionResult> GetPosiciones()
        {
            try
            {
                // Líneas para leer los 20 camiones de la base de datos       
                var listaCamiones = await _contexto.HistoricoIncidencias.ToListAsync();
                return Ok(listaCamiones);
                
            }
            catch (System.Exception ex)
            {
                //Si falla (por API Key incorrecta o red caida), respondemos con un error 500
                return StatusCode(500, $"Error al procesar datos: {ex.Message}");
            }
        }

        [HttpPost("notificar")]
        public IActionResult NotificarIncidencia([FromBody] NotificacionRequest peticion)
        {
            try
            {
                // Configuración profesional para entornos de prueba (Pickup Directory)
                // En lugar de exigir contraseñas de correos reales, guarda el e-mail físico (.eml) en la PC
                using (var clienteSmtp = new System.Net.Mail.SmtpClient())
                {
                    clienteSmtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.SpecifiedPickupDirectory;
                    clienteSmtp.PickupDirectoryLocation = System.IO.Path.GetTempPath(); // Lo manda a la carpeta temporal de Windows

                    var correo = new System.Net.Mail.MailMessage();
                    correo.From = new System.Net.Mail.MailAddress("alertas@xpressinternacional.com");
                    correo.To.Add("lazaror@xpressinternacional.com"); // Destinatario obligatorio de la prueba
                    correo.Subject = $"ALERTA CRÍTICA: Unidad {peticion.Economico}";

                    correo.Body = $@"
                        <h3>Módulo de Integración GPS - Reporte de Alerta</h3>
                        <p><strong>Unidad Seleccionada:</strong> {peticion.Economico}</p>
                        <p><strong>Incidencia Detectada:</strong> {peticion.Incidencia}</p>
                        <p><strong>Fecha de Notificación:</strong> {System.DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                        <br>
                        <p><i>Este correo fue generado por el sistema de forma automática.</i></p>";

                    correo.IsBodyHtml = true;

                    // Comando de envío exigido por el requerimiento 4
                    clienteSmtp.Send(correo);
                }
                return Ok(new { mensaje = "La notificación fue procesada y guardada de forma exitosa por el servidor SMTP." });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Error en el servicio SMTP: {ex.Message}");
            }
        }
    } 
    // Clase auxiliar para mapear los datos que vienen del botón HTML
    public class NotificacionRequest
    {
        public string Economico { get; set; } = string.Empty;
        public string Incidencia { get; set; } = string.Empty;
    }
}

