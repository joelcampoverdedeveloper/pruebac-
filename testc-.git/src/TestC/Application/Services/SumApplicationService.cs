using System.Threading.Tasks;
using TestC.Application.DTOs;
using TestC.Application.Interfaces;

namespace TestC.Application.Services
{
    /// <summary>
    /// Servicio de aplicación que encapsula la lógica de negocio para la suma de números.
    /// </summary>
    public class SumApplicationService : ISumApplicationService
    {
        /// <summary>
        /// Realiza la suma de dos valores numéricos.
        /// </summary>
        /// <param name="request">DTO con los valores a sumar.</param>
        /// <returns>DTO con el resultado de la suma.</returns>
        public Task<SumResponseDto> Add(SumRequestDto request)
        {
            // La lógica de suma es directa.
            double result = request.Value1 + request.Value2;
            return Task.FromResult(new SumResponseDto { Sum = result });
        }
    }
}