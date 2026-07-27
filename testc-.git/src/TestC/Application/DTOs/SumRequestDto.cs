using System.ComponentModel.DataAnnotations;

namespace TestC.Application.DTOs
{
    /// <summary>
    /// DTO para la solicitud de suma de dos números.
    /// </summary>
    public class SumRequestDto
    {
        /// <summary>
        /// Primer valor numérico a sumar.
        /// </summary>
        [Required(ErrorMessage = "Value1 is required.")]
        public double Value1 { get; set; }

        /// <summary>
        /// Segundo valor numérico a sumar.
        /// </summary>
        [Required(ErrorMessage = "Value2 is required.")]
        public double Value2 { get; set; }
    }
}