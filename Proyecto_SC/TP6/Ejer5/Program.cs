namespace Ejer5
// crea un programa que tenga una funcion llamada convertir que reciba dos valores , el primero es el valor a convertir y el segundo la unidad a la que quiere convertir .Laas opciones deben ser :(1) kilometros a millas , (2) Celsius a fahrenheit, (3) kilogramos a libras.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double valor = 0;
            char unidad;
            double resultado = 0;
            Console.WriteLine("ingrese el valor a convertir ");
            valor = double.Parse(Console.ReadLine());
            Console.WriteLine("ingresar a que unidad desea convertir : ");
            Console.WriteLine("k_(kilometros a millas)");
            Console.WriteLine("c_(Celsius a fahrenheit)");
            Console.WriteLine("g_(kilogramos a libras)");
            unidad = char.Parse(Console.ReadLine());
            convertir(resultado, unidad, valor);


        }
        public static void convertir(double resultado, char unidad, double valor)
        {
            switch (unidad)
            {
                case 'k':
                    {
                        resultado = valor * 0.621371;
                        Console.WriteLine("la conversion de kilometros a millas es de : " + resultado);
                        break;
                    }
                case 'c':
                    {
                        resultado = (valor * 1.8) + 32;
                        Console.WriteLine("la conversion de Celsius a fahrenheit es de : " + resultado);
                        break;
                    }
                case 'g':
                    {
                        resultado = valor * 2.20462;
                        Console.WriteLine("la conversion de kilogramos a libras es de : " + resultado);
                        break;

                    }

                default:
                    {
                        Console.WriteLine("ingreso un caracter que no esta disponible");
                        break;
                    }
            }
        }
    }
}