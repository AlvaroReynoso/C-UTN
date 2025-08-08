
using System;

namespace OrientadoAObjetos
{
    // Clase derivada Moto - hereda de Vehiculo y agrega funcionalidades específicas
    public class Moto : Vehiculo
    {
        // Propiedades específicas de una moto
        public int Cilindrada { get; set; }
        public decimal CapacidadTanque { get; set; }
        public string TipoMoto { get; set; } // Deportiva, Cruiser, Touring, etc.
        public bool TieneSidecar { get; set; }

        // Constructor que llama al constructor de la clase base usando 'base'
        public Moto(string marca, string modelo, int año, decimal velocidadMaxima, 
                   string color, int cilindrada, decimal capacidadTanque, string tipoMoto, 
                   bool tieneSidecar = false) 
            : base(marca, modelo, año, velocidadMaxima, 2, color) // Las motos tienen 2 ruedas por defecto
        {
            Cilindrada = cilindrada;
            CapacidadTanque = capacidadTanque;
            TipoMoto = tipoMoto;
            TieneSidecar = tieneSidecar;
            
            // Si tiene sidecar, cambiamos el número de ruedas
            if (tieneSidecar)
            {
                NumeroDeRuedas = 3;
            }
        }

        // Sobrescribimos el método Arrancar de la clase base
        public override void Arrancar()
        {
            if (!EstaEncendido)
            {
                Console.WriteLine("Pisando el pedal de arranque...");
                Console.WriteLine("¡VROOOOM! ");
                base.Arrancar(); // Llamamos al método de la clase base
                Console.WriteLine($"La moto {TipoMoto} {Marca} {Modelo} está lista para rodar");
            }
            else
            {
                Console.WriteLine("La moto ya está encendida y rugiendo");
            }
        }

        // Sobrescribimos el método Acelerar
        public override void Acelerar()
        {
            if (EstaEncendido)
            {
                Console.WriteLine($"¡VROOOOOOM! La moto {TipoMoto} acelera con sus {Cilindrada}cc");
                Console.WriteLine("¡El viento en la cara y la adrenalina al máximo!");
            }
            else
            {
                Console.WriteLine("Primero debes arrancar la moto");
            }
        }

        // Método específico de la moto - no existe en la clase base
        public void HacerWheely()
        {
            if (EstaEncendido)
            {
                if (TipoMoto.ToLower() == "deportiva")
                {
                    Console.WriteLine("¡Wheely... La rueda trasera se levanta del suelo");
                    Console.WriteLine("¡Cuidado con el equilibrio!");
                }
                else
                {
                    Console.WriteLine($"Una moto {TipoMoto} no es ideal para hacer wheelys, pero lo intentamos...");
                    Console.WriteLine("¡Wheely cauteloso realizado!");
                }
            }
            else
            {
                Console.WriteLine("No puedes hacer wheely con la moto apagada");
            }
        }

        // Método específico para cambiar de marcha
        public void CambiarMarcha(int marcha)
        {
            if (EstaEncendido)
            {
                if (marcha >= 1 && marcha <= 6)
                {
                    Console.WriteLine($"*CLIC* Cambiando a {marcha}ª marcha");
                }
                else
                {
                    Console.WriteLine("Marcha no válida (1-6)");
                }
            }
            else
            {
                Console.WriteLine("Primero debes arrancar la moto para cambiar marchas");
            }
        }

        // Método específico para tocar el claxon
        public void TocarClaxon()
        {
            Console.WriteLine("¡BEEP BEEP! (Claxon de moto)");
        }

        // Sobrescribimos MostrarInformacion para incluir datos específicos de la moto
        public override void MostrarInformacion()
        {
            Console.WriteLine($"=== Información de la Moto ===");
            // Llamamos al método de la clase base para mostrar información básica
            base.MostrarInformacion();
            
            // Agregamos información específica de la moto
            Console.WriteLine($"Tipo de Moto: {TipoMoto}");
            Console.WriteLine($"Cilindrada: {Cilindrada}cc");
            Console.WriteLine($"Capacidad del Tanque: {CapacidadTanque} litros");
            Console.WriteLine($"Tiene Sidecar: {(TieneSidecar ? "Sí" : "No")}");
        }

        // Método específico para calcular la autonomía
        public void CalcularAutonomia(decimal consumoPorLitro)
        {
            decimal autonomia = CapacidadTanque * consumoPorLitro;
            Console.WriteLine($"Con un tanque lleno de {CapacidadTanque}L, puedes recorrer aproximadamente {autonomia}km");
        }
    }
}