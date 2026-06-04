namespace Ejer3
//Escribe un programa que solucite una cantidad en pesos argentinos y el tipo de cambio actual para convertirlo en dolares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ingrese el monto de pesos argentinos");
            Decimal pesos = decimal.Parse(Console.ReadLine());
            Console.WriteLine("el dolar esta $1395");
            decimal cambio = (pesos / 1395);
            Console.WriteLine("la cantidad en dolares que tendria usted es de :" + cambio);
        }
    }
}
