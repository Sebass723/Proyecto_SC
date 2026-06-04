namespace Ejer2
//El programa debe solicitar una letra que represente el tipo de vehículo: M (Motocicleta), A (Auto), C(Camión) u O(Ómnibus). Según la letra ingresada, debe imprimir el costo del peaje correspondiente.Asegúrate de manejar tanto mayúsculas como minúsculas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char letra;
            Console.WriteLine("peaje :");
            Console.WriteLine("M : motocicletas");
            Console.WriteLine("A : autos");
            Console.WriteLine("C : camion");
            Console.WriteLine("O : omnibus");
            Console.WriteLine("ingrese la letra correspondiente a su vehiculo ");
            letra = char.ToUpper(char.Parse(Console.ReadLine()));
            switch (letra)
            {
                case 'M':
                    Console.WriteLine("El costo del peaje es de : $2500 ");
                    break;
                case 'A':
                    Console.WriteLine("El costo del peaje es de : $4000 ");
                    break;
                case 'C':
                    Console.WriteLine("El costo del peaje es de : $5500 ");
                    break;
                case 'O':
                    Console.WriteLine("El costo del peaje es de : $7000 ");
                    break;
                default:
                    Console.WriteLine("ingreso una letra que no esta registrada ");
                    break;

            }
        }
    }
}

