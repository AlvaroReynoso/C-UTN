namespace ConsoleApp1
{
    public class Calculadora
    {
        public static bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        public static bool SonAmbosPares(int numero1, int numero2)
        {
            return EsPar(numero1) && EsPar(numero2);
        }

        public static bool SonAmbosImpares(int numero1, int numero2)
        {
            return !EsPar(numero1) && !EsPar(numero2);
        }

        public static string AnalizarParidad(int numero1, int numero2)
        {
            if (SonAmbosPares(numero1, numero2))
            {
                return $"{numero1} y {numero2} son ambos pares";
            }
            else if (SonAmbosImpares(numero1, numero2))
            {
                return $"{numero1} y {numero2} son ambos impares";
            }
            else
            {
                return $"{numero1} y {numero2} - uno es par y el otro impar";
            }
        }
    }
}
