namespace Ejer6
//Escriba un programa que permita ingresaer numeros hasta que el usuario ingrese 0. El programa debe mostrar cual fue el numero mayor ingresado.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            int mayor = 0;

            Console.WriteLine("Ingrese un numero (ingrese el 0 para finalizar)");
            num = int.Parse(Console.ReadLine());

            while (num != 0)
            {
                Console.WriteLine("Ingrese otro numero");
                num = int.Parse(Console.ReadLine());
                if (num > mayor)
                {
                    mayor = num;
                }
            }
            Console.WriteLine("el numero mayor ingresado es: " + mayor);

        }
    }
}
