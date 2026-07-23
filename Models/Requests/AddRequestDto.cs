using System.ComponentModel.DataAnnotations;

namespace TestC_.Models.Requests
{
    /// <summary>
    /// DTO para la solicitud de suma de dos números.
    /// </summary>
    public class AddRequestDto
    {
        /// <summary>
        /// Primer valor numérico a sumar.
        /// </summary>
        [Required(ErrorMessage = "El campo Value1 es requerido.")]
        public double Value1 { get; set; }

        /// <summary>
        /// Segundo valor numérico a sumar.
        /// </summary>
        [Required(ErrorMessage = "El campo Value2 es requerido.")]
        public double Value2 { get; set; }
    }
}