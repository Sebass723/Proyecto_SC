namespace Ejer2
// crear una funcion EsPalidronomo que reciba una cadena y devuelva true si es palindromo ( se lee igual al derecho y al reves  , ignorando mayusculas y espacios ))
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string palabra;


            Console.WriteLine("ingrese una palabra que sea polidronoma");
            palabra = Console.ReadLine().ToLower();
            EsPolindronomo(palabra);
        }

        public static void EsPolindronomo(string palabra)
        {

            string invertida = "";
            for (int i = palabra.Length - 1; i >= 0; i--)
            {
                invertida += palabra[i];
            }

            if (palabra == invertida)
            {
                Console.WriteLine("Verdadero ,la palabra " + palabra + "es polindronoma");

            }
            else
            {
                Console.WriteLine("Falso ,la palabra " + palabra + " no es polindronoma");

            }


        }
    }
}
