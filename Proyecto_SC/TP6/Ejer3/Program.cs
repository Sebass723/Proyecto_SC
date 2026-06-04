namespace Ejer3
//crear una funcion llamada login , que reciba un nombre de usuario y contraseña.La funcion debe devolver true si el usuario es admin y la contraseña es 1234 y perimitir tres intentos  antes de bloquear el acceso. mostrar en el programa principal si el acceso fue concedido o denegado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string usuario;
            int contraseña;
            Console.WriteLine("ingrese el nombre del usuario");
            usuario = Console.ReadLine();
            Console.WriteLine("ingrese la contraseña");
            contraseña = int.Parse(Console.ReadLine());
            login(usuario, contraseña);
        }
        public static void login(string usuario, int contraseña, string v_u = "admin", int v_c = 1234, int intentos = 1)
        {
            if (usuario == v_u && contraseña == v_c)
            {
                Console.WriteLine("acceso concedido");
            }
            else
            {
                do
                {
                    if (usuario != v_u && contraseña != v_c)
                    {

                        Console.WriteLine(" usuario o Contraseña incorrecto .Acceso denegado");
                        Console.WriteLine("ingrese el nombre del usuario");
                        usuario = Console.ReadLine();
                        Console.WriteLine("ingrese la contraseña");
                        contraseña = int.Parse(Console.ReadLine());

                    }

                    intentos++;
                }
                while (intentos < 3);

                if (intentos == 3)
                {
                    Console.WriteLine("Se bloqueo el acceso");
                }
            }
        }

    }
}