using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]

public class Ej1ControllerAPI : ControllerBase
{
    [HttpGet("{nombre1}/{nombre2}")]

    public IActionResult GetNombre([FromRoute] string nombre1, [FromRoute] string nombre2, [FromQuery] string nombre3)
    {
        List<string> ListaNombres = new List<string>()
        {
            new Persona(nombre1).GetSaludo(),
            new Persona(nombre2).GetSaludo(),
            new Persona(nombre3).GetSaludo()
        };   


        return Ok(ListaNombres);
    }
}