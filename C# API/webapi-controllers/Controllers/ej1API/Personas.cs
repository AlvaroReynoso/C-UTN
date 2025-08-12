namespace webapi_controllers.Controllers;

class Persona
{

    public string Nombre { get; set; }

    public Persona(string nombre)
    {
        Nombre = nombre;
    }

    public string GetSaludo()
    {
        return $"Hola {Nombre}";
    }
}