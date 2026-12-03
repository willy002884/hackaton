using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace PracticaRepaso2RicardoChavero.Pages
{
    // Evita que el navegador o un intermediario guarden en caché una página de error.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    // Permite mostrar esta página si el manejador de errores reejecuta una petición POST.
    [IgnoreAntiforgeryToken]
    public class ErrorModel : PageModel
    {
        // El identificador puede aparecer en los registros para localizar la petición que falló.
        public string? RequestId { get; set; }

        // La vista solo imprime el identificador si contiene un valor.
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public void OnGet()
        {
            // Prefiere el identificador de la actividad actual y usa el de HTTP como respaldo.
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        }
    }

}
