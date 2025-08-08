using System;

namespace OrientadoAObjetos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" === EJEMPLO DE HERENCIA EN C# ===");
            Console.WriteLine("Demostrando herencia con Vehiculo, Auto y Moto\n");

            // ========== EJEMPLO 1: CREANDO UN AUTO ==========
            Console.WriteLine(" === CREANDO UN AUTO ===");
            Auto miAuto = new Auto(
                marca: "Toyota",
                modelo: "Corolla",
                año: 2023,
                velocidadMaxima: 180,
                color: "Azul",
                numeroDePuertas: 4,
                capacidadTanque: 55,
                tipoCombustible: "Nafta",
                tieneAireAcondicionado: true,
                capacidadPasajeros: 5
            );

            miAuto.MostrarInformacion();
            Console.WriteLine();

            // Probando métodos heredados y sobrescritos
            miAuto.Arrancar();
            miAuto.Acelerar();
            miAuto.TocarBocina();
            miAuto.ControlarAireAcondicionado(true);
            miAuto.OperarPuertas("abrir");
            miAuto.CalcularCostoTanqueLleno(150.50m);
            miAuto.Detener();
            
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // ========== EJEMPLO 2: CREANDO UNA MOTO ==========
            Console.WriteLine(" === CREANDO UNA MOTO ===");
            Moto miMoto = new Moto(
                marca: "Yamaha",
                modelo: "R1",
                año: 2024,
                velocidadMaxima: 300,
                color: "Rojo",
                cilindrada: 1000,
                capacidadTanque: 17,
                tipoMoto: "Deportiva",
                tieneSidecar: false
            );

            miMoto.MostrarInformacion();
            Console.WriteLine();

            // Probando métodos de la moto
            miMoto.Arrancar();
            miMoto.Acelerar();
            miMoto.CambiarMarcha(3);
            miMoto.HacerWheely();
            miMoto.TocarClaxon();
            miMoto.CalcularAutonomia(20); // 20 km por litro
            miMoto.Detener();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // ========== EJEMPLO 3: POLIMORFISMO ==========
            Console.WriteLine(" === DEMOSTRANDO POLIMORFISMO ===");
            Console.WriteLine("Usando referencias de tipo Vehiculo para diferentes objetos:\n");

            // Array de vehículos - polimorfismo en acción
            Vehiculo[] vehiculos = {
                new Auto("Ford", "Fiesta", 2022, 160, "Blanco", 4, 45, "Nafta", false),
                new Moto("Honda", "CBR600", 2023, 250, "Negro", 600, 15, "Deportiva"),
                new Vehiculo("Genérico", "Base", 2020, 100, 4, "Gris")
            };

            foreach (Vehiculo vehiculo in vehiculos)
            {
                Console.WriteLine($"\n--- Probando: {vehiculo.Marca} {vehiculo.Modelo} ---");
                vehiculo.Arrancar();  // Se ejecuta el método correspondiente a cada clase
                vehiculo.Acelerar();  // Polimorfismo en acción
                vehiculo.Detener();
                
                // Verificando el tipo específico del objeto
                if (vehiculo is Moto moto)
                {
                    Console.WriteLine("¡Es una moto! Haciendo wheely...");
                    moto.HacerWheely();
                }
                else if (vehiculo is Auto auto)
                {
                    Console.WriteLine("¡Es un auto! Tocando bocina...");
                    auto.TocarBocina();
                }
            }

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // ========== CONCEPTOS CLAVE DEMOSTRADOS ==========
            Console.WriteLine("📚 === CONCEPTOS DE HERENCIA DEMOSTRADOS ===");
            Console.WriteLine("✅ Herencia: Auto y Moto heredan de Vehiculo");
            Console.WriteLine("✅ Sobrescritura: Arrancar() y Acelerar() personalizados");
            Console.WriteLine("✅ Polimorfismo: Array de Vehiculo con diferentes tipos");
            Console.WriteLine("✅ Encapsulación: Propiedades con get/set");
            Console.WriteLine("✅ Constructor base: Uso de 'base()' en constructores");
            Console.WriteLine("✅ Métodos virtuales: override en clases derivadas");
            Console.WriteLine("✅ Casting: Verificación con 'is' y conversión");

            Console.WriteLine("\n¡Presiona cualquier tecla para salir!");
            Console.ReadKey();
        }
    }
}