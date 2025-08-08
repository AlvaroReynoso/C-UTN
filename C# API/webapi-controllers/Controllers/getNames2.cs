//  Reciba un nombre por query y un valor de edad por la ruta y retorne el siguiente mensaje: “Te llamas ” <nombre> ” y tienes ” <años> ” años” (ejemplo: https://[dominio:puerto]/[ruta...]/25?name=Juan)

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej3Controller : ControllerBase
{
    [HttpGet("{edad}")]
    public string getNames1(string nombre,[FromRoute] string edad)
    {
        return $"Hola {nombre} tienes {edad} años";
    }
}