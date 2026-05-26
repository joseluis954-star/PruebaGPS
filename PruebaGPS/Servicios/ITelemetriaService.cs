using System.Threading.Tasks;

namespace PruebaGPS.Servicios
{
    public interface ITelemetriaService
    {   //Un metodo asincrono que promete devolver el JSON a las posiciones como un texto (string)
        Task<string> ProcesarYGuardarPosicionesAsync();
    }
}
