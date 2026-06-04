namespace Ejer3
//Escribe un programa en C# que simule una calculadora. El programa solicitará al usuario dos números yla operación a realizar(+, -, \*, /, %).Si el usuario ingresa una operación no válida, muestra un mensaje de error. Siintenta dividir por cero, también muestra un mensaje de error y evita la división.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char signo;
            int num_1 = 0;
            int num_2 = 0;
            double total = 0;
            Console.WriteLine("¿Que operacion desea realiza? ");
            Console.WriteLine("+ es suma ");
            Console.WriteLine("- es resta");
            Console.WriteLine("* es multiplicacion ");
            Console.WriteLine("% es division ");
            signo = char.Parse(Console.ReadLine());
            switch (signo)
            {
                case '+':
                    Console.WriteLine("ingrese un numero");
                    num_1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese el segundo numero");
                    num_2 = int.Parse(Console.ReadLine());
                    total = num_1 + num_2;
                    Console.WriteLine("La suma de los numeros es : " + total);
                    break;
                case '-':
                    Console.WriteLine("ingrese un numero");
                    num_1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese el segundo numero");
                    num_2 = int.Parse(Console.ReadLine());
                    total = num_1 - num_2;
                    Console.WriteLine("La resta de los numeros es : " + total);
                    break;
                case '*':
                    Console.WriteLine("ingrese un numero");
                    num_1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese el segundo numero");
                    num_2 = int.Parse(Console.ReadLine());
                    total = num_1 * num_2;
                    Console.WriteLine("La multiplicacion de los numeros es : " + total);
                    break;
                case '%':
                    Console.WriteLine("ingrese un numero");
                    num_1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese el segundo numero");
                    num_2 = int.Parse(Console.ReadLine());
                    if (num_1 == 0 || num_2 == 0)
                    {
                        Console.WriteLine("no se puede dividir por 0");
                    }
                    else
                    {
                        total = num_1 % num_2;
                        Console.WriteLine("La divicion de los numeros es : " + total);
                    }
                    break;
                default:
                    Console.WriteLine("ingreso un signo que no corresponde");
                    break;

            }

        }
    }
}
