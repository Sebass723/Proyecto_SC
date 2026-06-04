namespace Ejer1
//area de un triangulo :escribe un programa q solicite la base y la altura de un triangulo y calcule su area utilizando la formula A=(base*altura)/2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ingrese la base del triangulo");
            int base_t = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la altura del triangulo");
            int altura_t = int.Parse(Console.ReadLine());
            double area = (base_t * altura_t) / 2;
            Console.WriteLine("el area del triangulo es: " + area);
        }
    }
}
