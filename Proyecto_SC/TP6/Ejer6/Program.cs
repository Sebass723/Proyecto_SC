namespace Ejer6
// crear un procedimiento ConvertirAMorse que reciba una cadena y muestre su equivalente en codigo morse .Ejemplo: texto: SOS , su equivalente en codigo morse es "...---..."
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string palabra;
            string morse;


            Console.WriteLine("ingrese la palabra que desea pasar a codigo morse : ");
            palabra = (Console.ReadLine()).ToUpper();
            ConvertirAMorse(palabra);
            Console.WriteLine("la palabra " + palabra + " en codigo morse es: ");
        }
        public static void ConvertirAMorse(string palabra)
        {
            char letras = ' ';
            for (int i = 0; i < palabra.Length; i++)
            {
                letras = palabra[i];
                switch (letras)
                {
                    case ' ':
                        Console.Write("/ ");
                        break;

                    case 'A':

                        Console.Write(".- ");
                        break;

                    case 'B':

                        Console.Write("-... ");
                        break;

                    case 'C':

                        Console.Write("-.-. ");
                        break;

                    case 'D':

                        Console.Write("-.. ");
                        break;

                    case 'E':

                        Console.Write(". ");
                        break;

                    case 'F':

                        Console.Write("..-. ");
                        break;

                    case 'G':

                        Console.Write("--. ");
                        break;

                    case 'H':

                        Console.Write(".... ");
                        break;

                    case 'I':

                        Console.Write(".. ");
                        break;

                    case 'J':

                        Console.Write(".--- ");
                        break;

                    case 'K':

                        Console.Write("-.- ");
                        break;

                    case 'L':

                        Console.Write(".-.. ");
                        break;

                    case 'M':

                        Console.Write("-- ");
                        break;

                    case 'N':

                        Console.Write("-. ");
                        break;

                    case 'O':

                        Console.Write("--- ");
                        break;

                    case 'P':

                        Console.Write(".--. ");
                        break;

                    case 'Q':

                        Console.Write("--.- ");
                        break;

                    case 'R':

                        Console.Write("-.- ");
                        break;

                    case 'S':

                        Console.Write("... ");
                        break;

                    case 'T':

                        Console.Write("- ");
                        break;

                    case 'U':

                        Console.Write("..- ");
                        break;

                    case 'V':

                        Console.Write("...- ");
                        break;

                    case 'W':

                        Console.Write(".-- ");
                        break;

                    case 'X':

                        Console.Write("-..- ");
                        break;

                    case 'Y':

                        Console.Write("-.-- ");
                        break;

                    case 'Z':

                        Console.Write("--.. ");
                        break;


                }
            }
        }
    }
}
