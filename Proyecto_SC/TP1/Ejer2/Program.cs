namespace Ejer2
//escribir un promaga que solicite el largo ,el ancho y el largo de una caja rectangular para calcular su volumen (v=largo*ancho*alto)
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ingrese el largo de la caja ");
            int largo = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el ancho de la caja ");
            int ancho = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el alto de la caja ");
            int alto = int.Parse(Console.ReadLine());
            int v = (largo * alto * ancho);
            Console.WriteLine("el volumen de la caja es : " + v);
        }
    }
}
