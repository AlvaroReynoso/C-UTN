// comentario de única línea

/*
    comentario
    multi
    línea
 */

//********************************

//declaración de variables y tipos de dato más comunes:

//dataType identifier = value;

string userName = "Juan"; //texto
char userGenre = 'M'; //caracter o símbolo

int userAge = 29; //entero
float userHeight = 1.85f; //punto flotante de precisión simple (7 dígitos)
double userWeight = 80.5; //punto flotante de precisión doble (15~16 dígitos)
decimal userMoney = 100.75m; //punto flotante de gran precisión (28~29 dígitos)

bool userIsGamer = true; //booleano false

//declaración de constantes:

const string USER_DNI = "28.455.227"; //se acostumba a nombrar con mayúsculas

//********************************

//métodos más comunes de la clase Console:

Console.WriteLine("Hello world!"); //muestra salida por consola y aplica salto de línea
Console.Write("Hello world!"); //muestra salida por consola sin salto de línea
Console.Clear(); //limpia la consola
Console.ReadKey(); //lee una tecla presionada en desde la consola
Console.ReadLine(); //lee un string ingresado desde la consola

//********************************

//Combinar variables en salidas por consola:

Console.WriteLine("Mi nombre es " + userName); //concatenación
Console.WriteLine("Mi nombre es {0} {1} {2}", userName); //formateo de cadenas
Console.WriteLine($"Mi nombre es {userName}"); //interpolación

//********************************

//operadores aritméticos:

double resultadoSuma = 5 + 6; //11
double resultadoResta = 5 - 6; //-1
double resultadoMultiplicacion = 5 * 6; //30
double resultadoDivision = 5 / 6; //0.833333
int restoDivision = 11 % 5; //1  

//otras operaciones matemáticas:

double resultadoExponenciacion = Math.Pow(5, 2); //25
double resultadoRaizCuadrada = Math.Sqrt(25); //5
double valorPI = Math.PI; //constante con valor de PI

//***********************************

//operadores de comparación:

bool opMayor = 2 > 1;
bool opMenor = 2 < 1;
bool opMayorOIgual = 2 >= 1;
bool opMenorOIgual = 2 >= 1;
bool opIgualdad = 2 == 1;
bool opDistinto = 2 != 1;

//operadores lógicos

bool opAnd = true && true;
bool opOr = true || false;
bool opNot = !true;

//operadores de incremento y decremento

int myNum = 1;
int opIncremento = myNum++;
int opDecremento = myNum--;

//condicionales

if (2 == 2)
{
    //instrucciones si se cumple la condición
}
//**************
if (2 == 2)
{
    //instrucciones si se cumple la condición
}
else
{
    //instrucciones si no se cumple la condición
}
//**************
if (3 < 10)
{
    //instrucciones si se cumple la primer condición
}
else if (3 > 10)
{
    //instrucciones si se cumple la segunda condición
}
else
{
    //instrucciones si no se cumple ninguna condición
}

//sentencia switch
switch (userName)
{
    case "Juan":
        //intrucciones a ejecutar...
        break;
    case "Felipe":
        //intrucciones a ejecutar...
        break;
    case "Lucia":
        //intrucciones a ejecutar...
        break;
    default:
        //intrucciones a ejecutar...
        break;
}

//***************************

//bucles
for (int i = 0; i < 10; i++)
{
    //instrucciones a ejecutar...
}
//**************************
while (myNum > 5)
{   
    //instrucciones a ejecutar...
    myNum++;
}
//**************************
do
{
    //instrucciones a ejecutar...
    myNum--;
} while (myNum < 0);

//*****************************

//funciones
void Saludar()
{
    Console.WriteLine("Hello");
}

string RetornarSaludo()
{
    return "Hello";
}

int FuncConParametros(int valueA, int valueB)
{
    return valueA + valueB;
}