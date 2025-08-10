//  Idem ejercicio 7, pero retornando solo los números pares. Usar el bucle que le resulte
// más conveniente.

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]

public class Ej9Controller : ControllerBase
{
    [HttpGet("{end}")]

    public IActionResult getEvens([FromQuery] int start, [FromRoute] int end)
    {
        List<int> numeros = new List<int>();
        if (start % 2 == 0)
        {
            for (int i = start; i <= end; i += 2)
            {
                numeros.Add(i);
            }
        }
        else if (start! % 2 == 0){
        start++;
            for (int i = start; i <= end; i += 2)
            {
                numeros.Add(i);
            }
        }
        return Ok(numeros);
    }
}