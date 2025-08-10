using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]

public class Ej10Controller : ControllerBase
{
    [HttpGet("{start}/{end}")]

    public IActionResult getOddsEvens([FromRoute] int start, [FromRoute] int end)
    {
        List<int> numbersOdd = new List<int>();
        List<int> numbersEven = new List<int>();

        for (int i = start; i <= end; i++)
        {
            if (i % 2 == 0)
            {
                numbersEven.Add(i);
            }
            else
            {
                numbersOdd.Add(i);
        }
        }
        return Ok(new
        {
            evens = numbersEven,
            odds = numbersOdd
        });
    }

}