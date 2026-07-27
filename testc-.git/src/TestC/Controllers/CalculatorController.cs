using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TestC.Application.DTOs;
using TestC.Application.Interfaces;
using Microsoft.AspNetCore.Http; 

namespace TestC.Controllers
{
    /// <summary>
    /// Controlador para operaciones de calculadora.
    /// </summary>
    [ApiController]
    [Route("api/calculator")]
    public class CalculatorController : ControllerBase
    {
        private readonly ISumApplicationService _sumApplicationService;

        /// <summary>
        /// Constructor del controlador de calculadora.
        /// </summary>
        /// <param name="sumApplicationService">Servicio de aplicación para la suma.</param>
        public CalculatorController(ISumApplicationService sumApplicationService)
        {
            _sumApplicationService = sumApplicationService;
        }

        /// <summary>
        /// Realiza la suma de dos valores numéricos.
        /// </summary>
        /// <param name="request">Valores a sumar.</param>
        /// <returns>El resultado de la suma.</returns>
        [HttpPost("add")]
        [ProducesResponseType(typeof(SumResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add([FromBody] SumRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                // AC-003, AC-004: La validación del modelo captura campos faltantes o tipos incorrectos.
                // ASP.NET Core ya mapea errores de ModelState a ProblemDetails automáticamente con [ApiController].
                return BadRequest(ModelState);
            }

            SumResponseDto result = await _sumApplicationService.Add(request);
            return Ok(result);
        }
    }
}