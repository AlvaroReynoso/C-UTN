// EJ1: Reciba 3 valores numéricas por query y retorne la suma de las mismas.

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]

public class AddingNumbers : ControllerBase
{
    [HttpPost]
    // Cuando se hace un req GET no lleva Body
    public int Suma([FromBody] int num1, int num2, int num3)  // fromQuery es un decorador, tambien puede decir fromBody
    {
        return num1 + num2 + num3;
    }
}



