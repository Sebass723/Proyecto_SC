namespace Ejer6
//Crea un programa que solicite al usuario ingresar 12 números enteros. Al finalizar el ingreso, elprograma debe informar cuántos de los números ingresados eran pares y cuántos eran impares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int pares = 0;
            int impares = 0;
            int num = 0;
            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine("ingresar 1 numero hasta q sean 12");
                num = int.Parse(Console.ReadLine());
                if (num % 2 == 0)
                {
                    pares++;
                }
                else
                {
                    impares++;
                }

            }
            Console.WriteLine("la cantidad de vocales es de : " + pares);
            Console.WriteLine("la cantidad de caracteres q no son vocales es de : " + impares);
        }
    }

}
