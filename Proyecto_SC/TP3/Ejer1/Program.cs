namespace Ejer1
//Crea un programa que permita al usuario elegir mediante un menú numérico (1-4) qué conversióndesea realizar:a.Centímetros a Pulgadas.b.Kilómetros a Millas.c.Kilogramos a Libras.d.Celsius a Fahrenheit.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            double conv = 0;
            double total = 0;
            Console.WriteLine("1_centrimetros a pulgadas ");
            Console.WriteLine("2_kilometros a millas ");
            Console.WriteLine("3_Kilogramos a Libras");
            Console.WriteLine("4_Celsius a Fahrenheit ");
            Console.WriteLine("elija del 1 al 4 que es lo que quiere convertir");
            num = int.Parse(Console.ReadLine());
            switch (num)
            {
                case 1:

                    Console.WriteLine("ingrese el numero a convertir");
                    conv = double.Parse(Console.ReadLine());
                    total = conv % 2.54;
                    Console.WriteLine(" de centrimetros a pulgadas seria: " + total);
                    break;
                case 2:
                    Console.WriteLine("ingrese el numero a convertir");
                    conv = double.Parse(Console.ReadLine());
                    total = conv * 0.621371;
                    Console.WriteLine(" de kilometros a millas seria: " + total);
                    break;
                case 3:
                    Console.WriteLine("ingrese el numero a convertir");
                    conv = double.Parse(Console.ReadLine());
                    total = conv * 2.2046;
                    Console.WriteLine(" de Kilogramos a Libras seria: " + total);
                    break;
                case 4:
                    Console.WriteLine("ingrese el numero a convertir");
                    conv = double.Parse(Console.ReadLine());
                    total = (conv * 1.8) + 32;
                    Console.WriteLine(" de Celsius a Fahrenheit   seria: " + total);
                    break;

                default:
                    Console.WriteLine("no se ingreso un numero q este autorizado");
                    break;

            }



        }
    }
}
