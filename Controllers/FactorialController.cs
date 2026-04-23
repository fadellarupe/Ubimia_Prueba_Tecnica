using Microsoft.AspNetCore.Mvc;

namespace Ubimia.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FactorialController : ControllerBase
{
    /// <summary>
    /// Codigo para la API que calcula el factorial de un número entero (0-20).
    /// GET /api/factorial?n=5
    /// </summary>
    [HttpGet]
    public IActionResult Get([FromQuery] int n)
    {
        try
        {
            long resultado = CalcularFactorial(n);
            return Ok(new { numero = n, factorial = resultado });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (OverflowException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Error inesperado: {ex.Message}" });
        }
    }

    private static long CalcularFactorial(int n)
    {
        /// Validaciones
        if (n < 0)
            throw new ArgumentOutOfRangeException("n",
                "El factorial no está definido para números negativos.");

        if (n > 20)
            throw new OverflowException(
                "El valor máximo soportado es 20 (20! excede la capacidad de Int64).");

        /// Fin Validaciones
        
        if (n == 0 || n == 1)
            return 1;

                /// Formula
        long resultado = 1;
        for (int i = 2; i <= n; i++)
            resultado *= i;

        return resultado;
    }
}
