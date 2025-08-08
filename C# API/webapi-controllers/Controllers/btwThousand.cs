//  7) Reciba un número entero de inicio y un número entero de fin.(medio a elección)
// Debe verificar que la diferencia entre inicio y fin sea menor a 1000.
// Debe retornar una lista de números que inicie en el valor de inicio y termine en el valor de
// fin.
// Usar un bucle for. 

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej7Controller : ControllerBase
{
    [HttpGet("{start}")]
    public IActionResult Get([FromRoute] int start, [FromQuery] int end)
    {
        if (Math.Abs(end - start) >= 1000)
        {
            return BadRequest("La diferencia tiene que ser menor a 1000");
        }
        List<int> numeros = new List<int>();

        for (int i = start; i <= end; i++)
        {
            numeros.Add(i);
        }
        return Ok(numeros);
    }   
}

