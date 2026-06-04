namespace Ejer4
//desarrollar un programa para registrar productos en un inventario. el usuario ingresara: Nombre del Producto, Precio(validar que sea > 0), Cantidad (validar que sea >= 0), El programa debe mostrar el valor total(precio * cantidad) por producto y acumular el valor total del inventario. Finaliza cuando el nombre del producto este vacio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string producto;
            int cantidad = 0;
            int inventario = 0;
            double precio;
            double total = 0;


            do
            {
                Console.WriteLine("Ingrese el producto deseado");
                producto = Console.ReadLine();
                Console.WriteLine("Ingrese el precio del producto");
                precio = double.Parse(Console.ReadLine());

                if (precio > 0)
                {
                    Console.WriteLine("Ingrese la cantidad de productos");
                    cantidad = int.Parse(Console.ReadLine());

                    if (cantidad >= 0)
                    {
                        total = (precio * cantidad);
                        inventario = +cantidad;
                    }
                }
            }
            while (string.IsNullOrEmpty(producto));
            Console.WriteLine("El precio total es: " + total);
            Console.WriteLine("El inventario total es: " + inventario);




        }
    }
}

