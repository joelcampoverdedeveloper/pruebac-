using Microsoft.AspNetCore.Mvc;
using TestC_.Models.Requests;
using TestC_.Models.Responses;
using TestC_.Services;

namespace TestC_.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Endpoint será api/calculator
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculatorService _calculatorService;

        /// <summary>
        /// Constructor del controlador de calculadora.
        /// </summary>
        /// <param name="calculatorService">Servicio de calculadora inyectado.</param>
        public CalculatorController(ICalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

        // TODO: Implementar el endpoint POST /api/calculator/add
    }
}