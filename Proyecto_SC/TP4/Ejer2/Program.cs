namespace Ejer2
//desarolle un programa que pida al usuario ingresar numeros enteros positivos. el programa debe sumar todos los dijitos ingresados y mostrar los resultados. la ejecucion terminara cuando se ingrese el numero 0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            int sum = 0;
            Console.WriteLine("ingrese un numero");
            num = int.Parse(Console.ReadLine());

            while (num != 0)
            {
                if (num > 0)
                {
                    sum += num;
                    Console.WriteLine("suma=" + sum);
                    Console.WriteLine("siga ingresando numeros");
                    num = int.Parse(Console.ReadLine());
                }


                Console.ReadKey();

            }



        }
    }
}
