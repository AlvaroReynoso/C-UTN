namespace OrientadoAObjetos
{
    // Clase base Vehiculo - contiene propiedades y métodos comunes a todos los vehículos
    public class Vehiculo
    {
        // Propiedades básicas de un vehículo
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public decimal VelocidadMaxima { get; set; }
        public int NumeroDeRuedas { get; set; }
        public string Color { get; set; }
        public bool EstaEncendido { get; protected set; }

        // Constructor de la clase base
        public Vehiculo(string marca, string modelo, int año, decimal velocidadMaxima, int numeroDeRuedas, string color = "Blanco")
        {
            Marca = marca;
            Modelo = modelo;
            Año = año;
            VelocidadMaxima = velocidadMaxima;
            NumeroDeRuedas = numeroDeRuedas;
            Color = color;
            EstaEncendido = false;
        }

        // Método virtual que puede ser sobrescrito por las clases derivadas
        public virtual void Arrancar()
        {
            if (!EstaEncendido)
            {
                EstaEncendido = true;
                Console.WriteLine($"El vehículo {Marca} {Modelo} ha arrancado");
            }
            else
            {
                Console.WriteLine("El vehículo ya está encendido");
            }
        }

        // Método virtual que puede ser sobrescrito
        public virtual void Acelerar()
        {
            if (EstaEncendido)
            {
                Console.WriteLine($"El vehículo {Marca} {Modelo} está acelerando");
            }
            else
            {
                Console.WriteLine("Primero debes arrancar el vehículo");
            }
        }

        // Método virtual para detener el vehículo
        public virtual void Detener()
        {
            if (EstaEncendido)
            {
                EstaEncendido = false;
                Console.WriteLine($"El vehículo {Marca} {Modelo} se ha detenido");
            }
            else
            {
                Console.WriteLine("El vehículo ya está detenido");
            }
        }

        // Método para mostrar información del vehículo
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"=== Información del Vehículo ===");
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Año: {Año}");
            Console.WriteLine($"Color: {Color}");
            Console.WriteLine($"Velocidad Máxima: {VelocidadMaxima} km/h");
            Console.WriteLine($"Número de Ruedas: {NumeroDeRuedas}");
            Console.WriteLine($"Estado: {(EstaEncendido ? "Encendido" : "Apagado")}");
        }
    }
}