namespace Ejer3
    //Realice un  programa que permita ingresarel códeigo del producto y la cantidad de bolsas a comprar y que solo determine el importe total a pagar.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Cod = 0;
            int cant = 0;
            double total = 0;
            Console.WriteLine("codigo 1 :Dogui x21 kg $38.000");
            Console.WriteLine("codigo 2 :Tiernitos x21 kg $31.000");
            Console.WriteLine("codigo 3 :Dogpro x21 kg $46.000");
            Console.WriteLine("ingrese el codigo del Producto:");
            Cod = int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de bolsas a comprar");
            cant = int.Parse(Console.ReadLine());
            if (Cod == 1)
            {
                if (cant < 5)
                {
                    total = (cant * 38000);
                    Console.WriteLine("total a pagar: " + total);
                }
                else
                {
                    if (cant >= 5 && cant <= 10)
                    {
                        total = (cant * 36000);
                        Console.WriteLine("total a pagar con descuento: " + total);
                    }
                    else
                    {
                        if (cant >= 11)
                        {
                            total = (cant * 34000);
                            Console.WriteLine("total a pagar con descuento: " + total);
                        }

                    }
                }
            }
            else
            {
                if (Cod == 2)
                {
                    if (cant < 5)
                    {
                        total = (cant * 31000);
                        Console.WriteLine("total a pagar: " + total);
                    }
                    else
                    {
                        if (cant >= 5 && cant <= 10)
                        {
                            total = (cant * 29000);
                            Console.WriteLine("total a pagar con descuento: " + total);
                        }
                        else
                        {
                            if (cant >= 11)
                            {
                                total = (cant * 27000);
                                Console.WriteLine("total a pagar con descuento: " + total);
                            }

                        }
                    }
                }
                else
                {
                    if (Cod == 3)
                    {
                        if (cant < 5)
                        {
                            total = (cant * 46000);
                            Console.WriteLine("total a pagar: " + total);
                        }
                        else
                        {
                            if (cant >= 5 && cant <= 10)
                            {
                                total = (cant * 44000);
                                Console.WriteLine("total a pagar con descuento: " + total);
                            }
                            else
                            {
                                if (cant >= 11)
                                {
                                    total = (cant * 42000);
                                    Console.WriteLine("total a pagar con descuento: " + total);
                                }

                            }
                        }
                    }
                }
            }
        }
    }
}
