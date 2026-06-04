namespace Ejer2
    //Realizar un programa que permita introducir un valor (x) y determinar so el mismo es par o impar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            Console.WriteLine("Ingrese un valor");
            num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine($"El valor {num} es par");
            }
            else
            {
                Console.WriteLine($"El valor {num} es impar");
            }
        }
    }
}
