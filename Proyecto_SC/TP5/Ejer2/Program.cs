namespace Ejer2
//Escriban un programa que solicite al usuario un numero N y calcule la suma de los numeros desde el 1 hasta N.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N;
            int suma = 0;
            int num = 0;

            Console.WriteLine("Ingrese un numero N de fin");
            N = int.Parse(Console.ReadLine());

            while (num < N)
            {
                num++;

                suma += num;

            }
            Console.WriteLine("la suma de los numeros hasta " + N + " es: " + suma);


        }
    }
}