namespace Ejer5
//hacer un programa que solicite la csntidad de pasajes a comprar y el precio de cuanto le salio para implementar un descuento si es necesario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cant = 0;
            double precio = 0;
            double total = 0;
            Console.WriteLine("ingrese la cantidad de pasajes que compro ");
            cant = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el precio unitario de el boleto ");
            precio = double.Parse(Console.ReadLine());
            total = (cant * precio);
            if (cant >= 3 && total >= 250000 && total < 500000)
            {
                Console.WriteLine("su descuento es de: " + total * 0.11);
            }
            else
            {
                if (cant >= 3 && total >= 500000)
                {
                    Console.WriteLine("su descuento es de: " + total * 0.15);
                }
                else
                {
                    Console.WriteLine("no obtendra el descuento porque no compro la cantidad q se solicitaba de pasajes");
                }

            }

        }
    }
}
