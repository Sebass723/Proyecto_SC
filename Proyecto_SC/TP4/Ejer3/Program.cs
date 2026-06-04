namespace Ejer3
//crea un progama que solicite al usuario dos numeros (inicio y fin) y muestre todos los numeros primos dentro de ese rango. valida que el numero de inicio sea menor al de fin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            int inicio;
            int fin;
            int num_prim = 0;
            Console.WriteLine("ingrese un numero inico ");
            inicio = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese un numero fin");
            fin = int.Parse(Console.ReadLine());

            while (inicio >= fin)
            {

                Console.WriteLine("Error inicio debe ser menor que fin");
                Console.WriteLine("Ingrese un numero inicio");
                inicio = int.Parse(Console.ReadLine());

                Console.WriteLine("Ingrese un numero fin");
                fin = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Los numeros primos son: ");
            for (int i = inicio; i <= fin; i++)
            {
                bool esPrimo = true;

                if (i <= 1)
                    esPrimo = false;
                else
                {
                    for (int j = 2; j < i; j++)
                    {
                        if (i % j == 0)
                        {
                            esPrimo = false;
                            break;
                        }
                    }
                }
                if (esPrimo)
                {
                    Console.WriteLine(i);

                }
            }


        }
    }
}
