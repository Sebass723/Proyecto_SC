namespace Ejer6
// programa segun el diagrama 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int limite = 0;
            Console.WriteLine("ingrese un valor limite (positivo)");
            limite = int.Parse(Console.ReadLine());
            int suma = 0;
            int numero = 0;
            while (suma < limite)
            {
                Console.WriteLine("ingrese un numero");
                numero = int.Parse(Console.ReadLine());
                suma = suma + numero;
            }
            Console.WriteLine("la suma es:" + suma);
        }
    }
}
