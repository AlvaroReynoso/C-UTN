using System;

namespace OrientadoAObjetos
{
    // Clase derivada Auto - hereda de Vehiculo y agrega funcionalidades específicas
    public class Auto : Vehiculo
    {
        // Propiedades específicas de un auto
        public int NumeroDePuertas { get; set; }
        public decimal CapacidadTanque { get; set; }
        public string TipoCombustible { get; set; }
        public bool TieneAireAcondicionado { get; set; }
        public int CapacidadPasajeros { get; set; }

        // Constructor que llama al constructor de la clase base
        public Auto(string marca, string modelo, int año, decimal velocidadMaxima, string color,
                   int numeroDePuertas, decimal capacidadTanque, string tipoCombustible,
                   bool tieneAireAcondicionado, int capacidadPasajeros = 5)
            : base(marca, modelo, año, velocidadMaxima, 4, color) // Los autos tienen 4 ruedas
        {
            NumeroDePuertas = numeroDePuertas;
            CapacidadTanque = capacidadTanque;
            TipoCombustible = tipoCombustible;
            TieneAireAcondicionado = tieneAireAcondicionado;
            CapacidadPasajeros = capacidadPasajeros;
        }

        // Sobrescribimos el método Arrancar
        public override void Arrancar()
        {
            if (!EstaEncendido)
            {
                Console.WriteLine("Girando la llave...");
                Console.WriteLine("*Motor arrancando suavemente*");
                base.Arrancar(); // Llamamos al método de la clase base
                
                if (TieneAireAcondicionado)
                {
                    Console.WriteLine("Aire acondicionado activado automáticamente");
                }
            }
            else
            {
                Console.WriteLine("El auto ya está encendido");
            }
        }

        // Sobrescribimos el método Acelerar
        public override void Acelerar()
        {
            if (EstaEncendido)
            {
                Console.WriteLine($"El auto {Marca} {Modelo} acelera suavemente");
                Console.WriteLine($"Funcionando con {TipoCombustible}");
            }
            else
            {
                Console.WriteLine("Primero debes arrancar el auto");
            }
        }

        // Método específico del auto
        public void TocarBocina()
        {
            Console.WriteLine("¡HOOOONK (Bocina de auto)");
        }

        // Método para activar/desactivar aire acondicionado
        public void ControlarAireAcondicionado(bool activar)
        {
            if (TieneAireAcondicionado)
            {
                if (EstaEncendido)
                {
                    if (activar)
                    {
                        Console.WriteLine(" Aire acondicionado ACTIVADO - Refrescando el ambiente");
                    }
                    else
                    {
                        Console.WriteLine(" Aire acondicionado DESACTIVADO");
                    }
                }
                else
                {
                    Console.WriteLine("Debes encender el auto para usar el aire acondicionado");
                }
            }
            else
            {
                Console.WriteLine("Este auto no tiene aire acondicionado");
            }
        }

        // Método para abrir/cerrar puertas
        public void OperarPuertas(string accion)
        {
            if (accion.ToLower() == "abrir")
            {
                Console.WriteLine($"*CLIC* Abriendo las {NumeroDePuertas} puertas del auto");
            }
            else if (accion.ToLower() == "cerrar")
            {
                Console.WriteLine($"*CLUNK* Cerrando las {NumeroDePuertas} puertas del auto");
            }
            else
            {
                Console.WriteLine("Acción no válida. Usa 'abrir' o 'cerrar'");
            }
        }

        // Sobrescribimos MostrarInformacion
        public override void MostrarInformacion()
        {
            Console.WriteLine($"=== Información del Auto ===");
            // Llamamos al método de la clase base
            base.MostrarInformacion();
            
            // Agregamos información específica del auto
            Console.WriteLine($"Número de Puertas: {NumeroDePuertas}");
            Console.WriteLine($"Capacidad del Tanque: {CapacidadTanque} litros");
            Console.WriteLine($"Tipo de Combustible: {TipoCombustible}");
            Console.WriteLine($"Aire Acondicionado: {(TieneAireAcondicionado ? "Sí" : "No")}");
            Console.WriteLine($"Capacidad de Pasajeros: {CapacidadPasajeros} personas");
        }

        // Método específico para calcular el costo de llenar el tanque
        public void CalcularCostoTanqueLleno(decimal precioPorLitro)
        {
            decimal costo = CapacidadTanque * precioPorLitro;
            Console.WriteLine($"Llenar el tanque de {CapacidadTanque}L costará: ${costo:F2}");
        }
    }
}
