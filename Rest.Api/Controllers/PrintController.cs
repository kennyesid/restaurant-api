using Microsoft.AspNetCore.Mvc;
using Rest.Api.Model;
using Rest.Api.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Rest.Api.Controllers
{
    [ApiController]
    // Es preferible usar "api/[controller]" en minúsculas por convención URL
    [Route("api/[controller]")]
    public class PrintController : ControllerBase // 1. Corregido: Usar ControllerBase para APIs puras
    {
        private readonly PrinterService _printer;
        private readonly ILogger<PrintController> _logger;
        // 2. Corregido: Si quieres que la URL sea "api/print/print-action", usa [HttpGet("print-action")]
        // Si usas Name = "print", solo estás dándole un apodo interno a la ruta para redirecciones.
        public PrintController(PrinterService printer, ILogger<PrintController> logger) {
            _printer = printer;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            _logger.LogInformation("=== INICIO PrintRestaurant ===");
            _logger.LogInformation("Datos recibidos: {@request}");
            var result = await _printer.PrintSampleAsync();
            return Ok("asdas");
        }

        [HttpPost]
        [Route("PrintRestaurant")]
        public async Task<IActionResult> PrintRestaurant([FromBody] OrderPrintRequest PrintTicketRequest)
        {
            _logger.LogInformation("=== INICIO PrintRestaurant ===");
            _logger.LogInformation("Datos recibidos: {@PrintTicketRequest}", PrintTicketRequest);
            return Ok(await _printer.PrintTicketAsync(PrintTicketRequest));
        }

        [HttpPost]
        [Route("PrintRestaurant_v2")]
        public async Task<IActionResult> PrintRestaurantV2([FromBody] OrderPrintRequest PrintTicketRequest)
        {
            // Validar que el objeto no sea null
            if (PrintTicketRequest == null)
            {
                return BadRequest(new { message = "El objeto de solicitud no puede ser nulo." });
            }

            // Validar que Detail no sea null
            if (PrintTicketRequest.Detail == null || !PrintTicketRequest.Detail.Any())
            {
                return BadRequest(new { message = "El detalle del pedido no puede estar vacío." });
            }

            // Validar campos requeridos (ajusta según tus necesidades)
            if (PrintTicketRequest.UserId <= 0)
            {
                return BadRequest(new { message = "El UserId es requerido y debe ser mayor a 0." });
            }

            if (string.IsNullOrWhiteSpace(PrintTicketRequest.UserName))
            {
                return BadRequest(new { message = "El nombre de usuario es requerido." });
            }

            if (string.IsNullOrWhiteSpace(PrintTicketRequest.PaymentType))
            {
                return BadRequest(new { message = "El tipo de pago es requerido." });
            }

            if (PrintTicketRequest.Total <= 0)
            {
                return BadRequest(new { message = "El total debe ser mayor a 0." });
            }

            if (PrintTicketRequest.TenantId <= 0)
            {
                return BadRequest(new { message = "El TenantId es requerido y debe ser mayor a 0." });
            }

            // Si todas las validaciones pasan, retornar OK
            return Ok(new
            {
                message = "Solicitud válida.",
                data = PrintTicketRequest
            });
        }
    }

}
