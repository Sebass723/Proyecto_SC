namespace Ejer5
// el programa genera un numero aleatorio entre el 1 y 50. El usuario debe adivinarlo, pero ahora: el programa dapistas ("frio", "ti"o "caliente") según cúan searca esté el intento del numero secreto, limita a 5 intentos máximo. Muestra si perdio al acabarse los intentos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            int intentos = 0;
            Random generador = new Random();
            int numeroAleatorio = generador.Next(1, 50);
            int diferencia = 0;

            Console.WriteLine("Adivine el numero aleatorio (del 1 al 50)");
            do
            {
                num = int.Parse(Console.ReadLine());
                if (num == numeroAleatorio)
                {
                    Console.WriteLine("!Acertaste¡");
                }
                if (num > numeroAleatorio)
                {
                    diferencia = num - numeroAleatorio;
                }
                else
                {
                    diferencia = numeroAleatorio - num;
                }
                if (diferencia >= 10)
                {
                    Console.WriteLine("Frio");

                }
                else
                {
                    if (diferencia >= 5)
                    {
                        Console.WriteLine("Tibio");

                    }
                    else
                    {
                        if (diferencia >= 1)
                        {
                            Console.WriteLine("Caliente");

                        }
                    }

                }

                intentos++;

            }
            while (intentos < 5);
            if (intentos == 5 && num != numeroAleatorio)
            {
                Console.WriteLine("perdiste todos los intentos el numero era: " + numeroAleatorio);
            }
        }
    }
}

