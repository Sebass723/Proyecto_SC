namespace Ejer3
//Esciba un programa que muestre los numeros del 100 al 0, pero un decremento de 5 en 5. Ademas el programa no debe mostra los numeros que sean multiplos de tres.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 100; i > 0; i -= 5)
            {
                if (i % 3 != 0)
                {

                    Console.WriteLine("los decrementados son: " + i);
                }

            }

        }
    }
}
