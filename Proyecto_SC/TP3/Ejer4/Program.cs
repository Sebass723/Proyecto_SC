namespace Ejer4
//Escribir un programa que calcule el cuadrado de los 9 primeros números naturales e imprima porpantalla el número seguido de su cuadrado.Ejemplo: “2 elevado al cuadrado es igual a 4”, y asísucesivamente.
{
    internal class Program
    {
        static void Main(string[] args)
        {

            for (int i = 1; i <= 9; i++)
            {
                int cuadrado = i * i;
                Console.WriteLine(i + " elevado al cuadrado es = " + cuadrado);
            }
        }
    }
}
