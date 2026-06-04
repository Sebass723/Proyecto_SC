namespace Ejer4
//Realice un  programa que recorra los numeros del 1 al 100, debe mostrar por pantalla solo aquellos numeros que sean pares y al mismo tiempo sean multiplos de 7.
{
    internal class Program
    {
        static void Main(string[] args)
        {

            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0 && i % 7 == 0)
                {
                    Console.WriteLine("los numeros pares y multiplos de 7 son: " + i);
                }

            }
        }
    }
}
