namespace Ejer4
//genera una funcion que calcule el iva de un producto .La funcion reside dos parametros uno el precio del´producto y el segundo parametro el tipo de iva (21%general, 10,5%reducida, 27%aumentada ). La funcion debera retornar el precio +iva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int precio = 0;
            string opcion;
            double total = 0;
            double porciento = 0;

            Console.WriteLine("ingrese el precio de un producto ");
            precio = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el tipo de iva a solicitar : ");
            Console.WriteLine("general=21%");
            Console.WriteLine("reducida= 10,5%");
            Console.WriteLine("aumentada= 27%");
            opcion = Console.ReadLine().ToLower();
            Console.WriteLine("el precio es : " + precio);
            iva(opcion, precio, total, porciento);


        }
        public static void iva(string opcion, int precio, double total, double porciento)
        {
            switch (opcion)
            {
                case "general":
                    {
                        porciento = precio * 0.21;
                        total = precio + porciento;

                        Console.WriteLine("el precio + el iva es :" + total);
                        break;
                    }
                case "reducida":
                    {
                        porciento = precio * 0.105;
                        total = precio + porciento;

                        Console.WriteLine("el precio + el iva es :" + total);
                        break;
                    }
                case "aumentada":
                    {
                        porciento = precio * 0.27;
                        total = precio + porciento;
                        Console.WriteLine("el precio + el iva es :" + total);
                        break;
                    }
            }

        }
    }
}