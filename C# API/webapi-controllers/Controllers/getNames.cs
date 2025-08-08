// EJ 2 : Reciba el nombre de una persona y el nombre de una ciudad, ambos por ruta y retorne el siguiente mensaje: “Hola ” <nombre> ” bienvenido a ” <ciudad>”. Utilizar Interpolación.

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej2Controller : ControllerBase
{
    [HttpGet("{nombre}/{ciudad}")]
    public string getNames(string nombre, string ciudad)
    {
        return $"Hola {nombre} bienvenido a {ciudad}";
    }
}