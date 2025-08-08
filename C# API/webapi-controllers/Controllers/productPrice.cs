// Reciba el precio de un producto (valor positivo), la cantidad a comprar y la forma de
// pagar (efectivo o tarjeta).
// Si la forma de pago es mediante tarjeta, debe recibir también el número de la
// misma(inventado), verificar que sean 16 dígitos y retornar el valor a pagar con un 10% de
// recargo.
// Si la forma de pago es mediante efectivo, retorna el valor a pagar.
// Si la forma de pago no es tarjeta ni efectivo, debe retornar un status code del grupo de los
// 400.
// Puede recibir los datos por donde mejor considere

using Microsoft.AspNetCore.Mvc;

namespace webapi_controllers.Controllers;

[ApiController]
[Route("[controller]")]

public class Ej6Controller : ControllerBase
{
    [HttpGet]
    public IActionResult productPrice(decimal precio, int cantidad, string formaPago, string? numeroTarjeta = null) // permito que venga nulo con string? se llama parametro opcional
    {
        if (precio <= 0)
            return BadRequest("El precio debe ser positivo");

        decimal total = precio * cantidad;

        if (formaPago.ToLower() == "tarjeta")
        {
            if (string.IsNullOrEmpty(numeroTarjeta) || numeroTarjeta.Length != 16 || !numeroTarjeta.All(char.IsDigit))
                return BadRequest("Número de tarjeta inválido. Debe tener 16 dígitos.");

            total *= 1.10m; // 10% de recargo
            return Ok(total);
        }
        else if (formaPago.ToLower() == "efectivo")
        {
            return Ok(total);
        }

        return BadRequest("Forma de pago inválida. Use 'tarjeta' o 'efectivo'");
    }
}