namespace Ejer4
//Realizar un programa que permita ingresar la edad de una persona y determine si es niño (0 a 12), adolecente(13a 17) adulto(18 a 64) adulto mayor(mas de 64)
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad = 0;
            Console.WriteLine("ingrese su edad");
            edad = int.Parse(Console.ReadLine());
            if (edad <= 12)
            {
                Console.WriteLine("usted tiene " + edad + " años entonces es un niño");
            }
            else
            {
                if (edad >= 13 && edad <= 17)
                {
                    Console.WriteLine("usted tiene " + edad + " años entonces es un adolecente");
                }
                else
                {
                    if (edad >= 18 && edad <= 64)
                    {
                        Console.WriteLine("usted tiene " + edad + " años entonces es un adulto");
                    }
                    else
                    {
                        if (edad >= 64)
                        {
                            Console.WriteLine("usted tiene " + edad + " años entonces es un adulto mayor");
                        }

                    }
                }
            }

        }
    }
}
