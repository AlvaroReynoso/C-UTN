// Reciba el nombre del día (medio a elección) y retorne si es fin de semana o no. En
// caso de error, debe retornar un status code del grupo de los 400 si es error del cliente o
// un status code del grupo de los 500 si es un error interno.
// Se debe poder ingresar, por ejemplo, “Lunes” / “LUNES” / “lunes” / “lUnes” / “ lunes”
// y debería funcionar

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej5Controller : ControllerBase
{
    [HttpGet]
    public IActionResult IfWeekend([FromQuery]string dia) //si no pongo From ,es default FromQuery
    {
        // Normalizar el input: quitar espacios y convertir a minúsculas
        string diaNormalizado = dia?.Trim().ToLower();
        
        switch (diaNormalizado)
        {
            case "lunes":
            case "martes":
            case "miercoles":
            case "miércoles":
            case "jueves":
            case "viernes":
                return Ok("No es fin de semana");
            case "sabado":
            case "sábado":
            case "domingo":
                return Ok("Es fin de semana");
            default:
                return BadRequest("Día inválido");
        }
    }
}