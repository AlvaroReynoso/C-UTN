using ControladoresEjercicios;
using Microsoft.AspNetCore.Mvc;

namespace EjerciciosWebApi.Controllers
{
    /// 
    /// Controlador para gestionar personas.
    /// Permite operaciones CRUD completas y actualización parcial (PATCH).
    /// 
    [Route("api/[controller]")]
    [ApiController]
    public class ContactoController : ControllerBase
    {
        private static List<Persona> personas = new List<Persona>
        {
            new Persona {Id = 1, Nombre = "Juan", Apellido = "Perez", Direccion = "San juan 1200", Edad = 32, Documento = "49917200"},
            new Persona {Id = 2, Nombre = "Roberto", Apellido = "Aguirre", Direccion = "Cordoba 1200", Edad = 45, Documento = "412322"},
            new Persona {Id = 3, Nombre = "Jesus", Apellido = "Villa", Direccion = "Oroño 1200", Edad = 21, Documento = "410941"}
        };

        /// 
        /// Obtiene la lista de todas las personas.
        /// 
        /// <returns>Lista de personas.</returns>
        [HttpGet]
        public IActionResult Contactos()
        {
            return Ok(personas);
        }

        /// 
        /// Obtiene una persona por su ID.
        /// 
        /// <param name="id">ID de la persona.</param>
        /// <returns>La persona encontrada o 404 si no existe.</returns>
        [HttpGet("{id}")]
        public IActionResult ContactoPorId([FromRoute] int id)
        {
            var contacto = personas.FirstOrDefault(c => c.Id == id);

            if (contacto == null)
            {
                return NotFound($"No se encontró a la persona con el id: {id}");
            }
            return Ok(contacto);
        }

        /// 
        /// Crea una nueva persona.
        /// 
        /// <param name="persona">Datos de la persona a crear.</param>
        /// <returns>La persona creada y la ubicación del recurso.</returns>
        /// <response code="201">Persona creada correctamente.</response>
        /// <response code="400">Datos inválidos.</response>
        [HttpPost]
        public IActionResult CrearContacto([FromBody] Persona persona)
        {
            if (persona == null)
                return BadRequest("Debe enviar los datos de la persona");

            if (persona.Id <= 0)
                return BadRequest("El ID de la persona ingresado es inválido");

            if (string.IsNullOrWhiteSpace(persona.Documento))
                return BadRequest("El número de documento es obligatorio");

            if (personas.Any(p => p.Id == persona.Id))
                return BadRequest("El número de ID ingresado ya existe");

            if (persona.Edad < 0 || persona.Edad >= 120)
                return BadRequest("La edad de la persona no es correcta");

            if (personas.Any(p => p.Documento == persona.Documento))
                return BadRequest("Ya existe una persona con ese documento");

            personas.Add(persona);
            return CreatedAtAction(nameof(ContactoPorId), new { id = persona.Id }, persona);
        }

        /// <summary>
        /// Actualiza completamente una persona existente.
        /// 
        /// <param name="id">ID de la persona a actualizar.</param>
        /// <param name="personaActualizada">Datos actualizados de la persona.</param>
        /// <returns>La persona actualizada o error si no existe.</returns>
        [HttpPut("{id}")]
        public IActionResult ActualizarContacto([FromRoute] int id, [FromBody] Persona personaActualizada)
        {
            if (personaActualizada == null)
                return BadRequest("Debe enviar los datos de la persona");

            var personaExistente = personas.FirstOrDefault(p => p.Id == id);
            if (personaExistente == null)
                return NotFound("Persona no encontrada");

            if (string.IsNullOrWhiteSpace(personaActualizada.Nombre))
                return BadRequest("El nombre del contacto es obligatorio");

            if (string.IsNullOrWhiteSpace(personaActualizada.Documento))
                return BadRequest("El número de documento es obligatorio");

            if (personas.Any(p => p.Documento == personaActualizada.Documento && p.Id != id))
                return BadRequest("Ya existe una persona con ese documento");

            if (personaActualizada.Edad < 0 || personaActualizada.Edad >= 120)
                return BadRequest("La edad de la persona no es correcta");

            personaExistente.Nombre = personaActualizada.Nombre;
            personaExistente.Apellido = personaActualizada.Apellido;
            personaExistente.Direccion = personaActualizada.Direccion;
            personaExistente.Edad = personaActualizada.Edad;
            personaExistente.Documento = personaActualizada.Documento;

            return Ok(new
            {
                Mensaje = "Persona actualizada",
                PersonaActualizada = personaExistente
            });
        }

        /// <summary>
        /// Actualiza parcialmente una persona (solo los campos enviados).
        /// </summary>
        /// <param name="id">ID de la persona a actualizar.</param>
        /// <param name="cambios">Objeto con los campos a modificar.</param>
        /// <returns>La persona actualizada parcialmente o error si no existe.</returns>
        [HttpPatch("{id}")]
        public IActionResult ActualizarParcialContacto([FromRoute] int id, [FromBody] Persona cambios)
        {
            var persona = personas.FirstOrDefault(p => p.Id == id);
            if (persona == null)
                return NotFound("Persona no encontrada");

            if (!string.IsNullOrWhiteSpace(cambios.Nombre))
                persona.Nombre = cambios.Nombre;

            if (!string.IsNullOrWhiteSpace(cambios.Apellido))
                persona.Apellido = cambios.Apellido;

            if (!string.IsNullOrWhiteSpace(cambios.Direccion))
                persona.Direccion = cambios.Direccion;

            if (!string.IsNullOrWhiteSpace(cambios.Documento))
            {
                if (personas.Any(p => p.Documento == cambios.Documento && p.Id != id))
                    return BadRequest("Ya existe una persona con ese documento");
                persona.Documento = cambios.Documento;
            }

            if (cambios.Edad > 0 && cambios.Edad < 120)
                persona.Edad = cambios.Edad;
            else if (cambios.Edad != 0)
                return BadRequest("La edad de la persona no es correcta");

            return Ok(new
            {
                Mensaje = "Persona actualizada parcialmente",
                Persona = persona
            });
        }

        /// <summary>
        /// Elimina una persona por su ID.
        /// </summary>
        /// <param name="id">ID de la persona a eliminar.</param>
        /// <returns>La persona eliminada o error si no existe.</returns>
        [HttpDelete("{id}")]
        public IActionResult EliminarContacto([FromRoute] int id)
        {
            var persona = personas.FirstOrDefault(p => p.Id == id);

            if (persona == null)
                return NotFound("Persona no encontrada");

            personas.Remove(persona);
            return Ok(new
            {
                Mensaje = "Contacto eliminado con éxito",
                ContactoEliminado = persona,
                TotalContactos = personas.Count
            });
        }
    }
}
