// ) Reciba dos números enteros diferentes y retorne el mayor.(uno por ruta y el otro por query) (ejemplo: https://[dominio:puerto]/[ruta...]/15?num=16)

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej4Controller : ControllerBase
{
    [HttpGet("{num2}")]
    public string getNumbersSum([FromQuery]int num1, [FromRoute] int num2)
    {
        return (num1 > num2 ? num1 : num2).ToString();
    }
}