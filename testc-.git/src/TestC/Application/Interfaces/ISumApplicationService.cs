using System.Threading.Tasks;
using TestC.Application.DTOs;

namespace TestC.Application.Interfaces
{
    /// <summary>
    /// Interfaz para el servicio de aplicación de suma.
    /// </summary>
    public interface ISumApplicationService
    {
        /// <summary>
        /// Realiza la suma de dos valores numéricos.
        /// </summary>
        /// <param name="request">DTO con los valores a sumar.</param>
        /// <returns>DTO con el resultado de la suma.</returns>
        Task<SumResponseDto> Add(SumRequestDto request);
    }
}