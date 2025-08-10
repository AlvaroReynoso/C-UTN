using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]

public class Ej8Controller : ControllerBase
{
    [HttpGet]

    public IActionResult BtwThousandWhile([FromQuery] int start, [FromQuery] int end)
    {
        if (Math.Abs(end - start) > 1000)
        {
            return BadRequest("La diferencia entre numeros es mayor a 1000");
        }

        List<int> numeros = new List<int>();

        while (start <= end)
        {
            numeros.Add(start);
            start++;
        }
        return Ok(numeros);
    }
}