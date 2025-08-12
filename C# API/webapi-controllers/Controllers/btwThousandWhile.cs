using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controller;


[ApiController]
[Route("[controller]")]

public class Ej8Controller : ControllerBase
{

    [HttpGet("{start}")]
    public IActionResult btwThousandWhile([FromRoute] int start, [FromQuery] int end)
    {
        if (Math.Abs(end - start) > 1000)
        {
            return BadRequest("Diferencia mayor a 1000");
        }

        List<int> numeros1 = new List<int>();

        while (start <= end)
        {
            numeros1.Add(start);
            start++;
        }
        return Ok(numeros1);
    }

}
