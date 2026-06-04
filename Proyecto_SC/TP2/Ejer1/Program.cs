namespace Ejer1
    //Ingrese un numero y determine si es positivo o negativo usando una estructura condecional if/else y tambien resuelva el mismo problema utilizando un operador ternario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            int positivo = 0;
            int negativo = 0;
            Console.WriteLine("Ingrese un numero");
            num = int.Parse(Console.ReadLine());

            if (num >= 0)
            {   
                Console.WriteLine("El numero es positivo");
            }
            else 
            {
                Console.WriteLine("El numero es negativo");
            }
            
        }
    }
}
