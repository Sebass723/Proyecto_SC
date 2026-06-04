namespace Ejer7
//Escribe un programa para calcular la suma de los primeros N números naturales, donde N es unnúmero entero ingresado por el usuario.El programa deberá solicitar al usuario ingresar el valor de N yluego calcular la suma de los números desde 1 hasta N, ambos inclusive.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tope = 0;
            int sum = 0;

            Console.WriteLine("ingrese un numero de tope para q se sumen los numeros naturales hasta el numero que ingrese usted");
            tope = int.Parse(Console.ReadLine());
            for (int i = 0; i <= tope; i++)
            {
                sum += i;
            }
            Console.WriteLine("la suma de los numeros del 1 hasta " + tope + " es " + sum);
        }
    }
}
