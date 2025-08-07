

using System.Globalization;
using System.Text; // para stringBuilder

// char[] cadenaChar = { 'a', 'l', 'v' };

// string stringCadena = new(cadenaChar);

// Console.WriteLine(cadenaChar);


// Parse o Convert.To...

// Console.WriteLine("Ingrese su valor");

// int numero1 = Convert.ToInt32(Console.ReadLine());

// // Interpolacion 
// Console.WriteLine($"Su valor es {numero1}");

// funciones comunes en caracteres o strings
// string ejemplo1Str = "Hola a todos";
// Console.WriteLine("Hola gente".ToLower());
// Console.WriteLine("Hola gente".ToUpper());
// Console.WriteLine(ejemplo1Str.IndexOf("o")); // posicion de la letra a buscar

// StringBuilder , se usa para ahorrar espacio de memoria al concatenar strings
// StringBuilder sb = new StringBuilder();

// sb.Append("texto");

// Console.WriteLine(sb.ToString());


// TODOS: Arrays


// int[] valores = new int[5]; // tamaño para introducir
// valores[0] = 5; // ejemplo de agregacion a esa posicion
// int[] valores1 = { 1, 2, 6, 4 };

// TODOS: For
// for (int i = 0; i <= valores1.Length; i++)
// {
//     Console.WriteLine(valores1[i]);
// }

// foreach (valor in valores1){
// Console.WriteLine($ Los valores son {valor})
//}

// Arrays multi na


// TODOS: Listas (IMPORTANTE)

// Con las listas vamos a trabajar mucho y luego con LINQ para consultas

// List<string> ejemploLista = [];

// ejemploLista.Add("Rosario");
// ejemploLista.Add("El Trebol");
// ejemploLista.Add("San Jorge");
// ejemploLista.Add(Convert.ToString(22));

// Console.WriteLine(ejemploLista);

// buscar metodos para listas

// TODOS: LINQ 
// Lenguaje de consultas para bd mas que todo

// IEnumerable<string> ciudadesEncontradas = ejemploLista.Where(x => x.Contains("Ro",StringComparison.OrdinalIgnoreCase));

// foreach (var ciudad in ciudadesEncontradas)
// {
//     Console.WriteLine(ciudad);
// }

// Ejemplo de uso LINQ desarrollo web ASP.NET Core
// var usuarios = dbContext.Users
//     .Where(u => u.IsActive)
//     .OrderBy(u => u.Name)
//     .ToList();


// TODOS: Datetime

//  tipo    variable    asignacion  valores (año,mes,dia etc)
// DateTime testFecha = new(1989, 11, 2, 11, 15, 16);

// Esto lo imprime ordenado ya que es DateTime
// Console.WriteLine(testFecha);
// Console.WriteLine($"Dia: {testFecha.Day}");
// Console.WriteLine($"Mes: {testFecha.Month}");
// Console.WriteLine($"Año: {testFecha.Year}");
// Console.WriteLine($"Dia de la semana: {testFecha.DayOfWeek}");
// Console.WriteLine($"Dia del año: {testFecha.DayOfYear}");
// Console.WriteLine($"Tiempo: {testFecha.Date}");

// // recibo fecha por string... hago esto (agregar cultureInfo)
// CultureInfo cultureInfoUSA = new("en-US");
// DateTime fechaToDate = Convert.ToDateTime("3/21/2017 12:11:54", cultureInfoUSA);
// Console.WriteLine(fechaToDate);


// TODO: Ejercicios basicos
// #EJ 1

// string saludo = "Hola Alvaro";

// Console.WriteLine(saludo.StartsWith("Hola"));


// EJ 2

// Console.WriteLine("Ingrese la base de su rectangulo");
// int base1 = int.Parse(Console.ReadLine());
// Console.WriteLine("Ingrese la altura de su rectangulo");
// int altura = int.Parse(Console.ReadLine());


// Console.WriteLine($"El area de el cuadrado es: {base1 * altura}");

// EJ 3 

// Console.WriteLine("Que elemento tiene?");

// string elemento = Console.ReadLine();

// switch (elemento)
// {
//     case "Circulo":
//         Console.WriteLine("Ingrese radio de su circulo");
//         int medidaCirculo = int.Parse(Console.ReadLine());
//         double areaCirculo = Math.PI * Math.Pow(medidaCirculo, 2);
//         Console.WriteLine($"El area de su circulo es: {areaCirculo}");
//         break;
// }


//  TODO: FICHEROS

// GENERALMENTE NO SE MODIFICAN LOS FICHEROS ,SE ESCRIBEN 1 SOLA VEZ, pero puede haber excepciones

// Lectura de un archivo txt en un directorio
// using StreamReader reader = new(@"E:\ejemplosStreamCS\ejemploReader.txt");
// {
//     string? text;
//     while ((text = reader.ReadLine()) != null)
//     {
//         Console.WriteLine(text);
//     }
//  }

// Escritura de archivo en un directorio

// string[] ciudades = { "El Trebol", "Rosario", "San Jorge" };
string ciudadNueva = "Sastre";

// using StreamWriter writer = new(@"E:\ejemplosStreamCS\ejemploWriter.txt");
// {
//     foreach (string ciudad in ciudades)
//     {
//         writer.WriteLine(ciudad);
//     }
// }


// Si quiero agregar algo nuevo a un fichero ya creado, 1ro leo y desp 

File.AppendAllText(@"E:\ejemplosStreamCS\ejemploWriter.txt", ciudadNueva); // es un append basicamente
