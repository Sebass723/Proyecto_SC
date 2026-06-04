namespace Ejer1
//crear una funcion CalcularPotencia  que reciba dos numeros enteros (base y exponente) y devuelva el resultado de elevar la base al exponente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int basee = 0;
            int exponente = 0;

            Console.WriteLine("ingrese la base");
            basee = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el exponente");
            exponente = int.Parse(Console.ReadLine());
            int resultado = CalcularPotencia(basee, exponente);

            Console.WriteLine("El resultado es: " + resultado);
        }
        public static int CalcularPotencia(int basee = 0, int exponente = 0, double resultado = 1)
        {
            for (int i = 0; i < exponente; i++)
            {
                resultado = resultado * basee;
            }

            return (int)resultado;

        }


    }
}

