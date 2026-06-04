namespace Ejer5
//Escribe un programa en C# que solicite al usuario ingresar 15 caracteres. Al terminar el ingreso decaracteres debe mostrar por pantalla la cantidad de vocales(a, e, i, o, u,) ingresadas y la cantidad decaracteres que no sean vocales.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int vocales = 0;
            int no_vocales = 0;
            char letras;
            for (int i = 1; i <= 15; i++)
            {
                Console.WriteLine("ingresar 1 caracter hasta q sean 15");
                letras = char.Parse(Console.ReadLine());
                if (letras == 'a' || letras == 'e' || letras == 'i' || letras == 'o' || letras == 'u')
                {
                    vocales++;
                }
                else
                {
                    no_vocales++;
                }

            }
            Console.WriteLine("la cantidad de vocales es de : " + vocales);
            Console.WriteLine("la cantidad de caracteres q no son vocales es de : " + no_vocales);
        }
    }
}