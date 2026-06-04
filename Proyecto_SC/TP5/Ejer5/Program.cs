namespace Ejer5
//El programa debe permitir ingresar numeros enteros hasta que el usuario ingrese 0, al finalizar mostrar la cantida de numeros positivos ingresados. Utilizar una estructura while.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;

            Console.WriteLine("Ingrese un numero (ingrese el 0 para finalizar)");
            num = int.Parse(Console.ReadLine());

            while (num != 0)
            {
                Console.WriteLine("Ingrese otro numero");
                num = int.Parse(Console.ReadLine());
            }
        }
    }
}