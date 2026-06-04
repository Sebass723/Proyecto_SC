namespace Ejer1
// escribe un programa que solicite al usuario ingresar su edad y valide que este en el rango de 1 a 120 años .Si la edad no es valida ,el programa continuara pidiendola hasta que ingrese un valor correcto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad;
            Console.WriteLine("ingrese su edad ");
            edad = int.Parse(Console.ReadLine());
            while (edad < 0 || edad > 120)
            {
                Console.WriteLine("ingrese una edad valida");

                edad = int.Parse(Console.ReadLine());
            }

            Console.WriteLine(" edad valida : " + edad);
        }
    }
}