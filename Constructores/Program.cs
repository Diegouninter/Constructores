using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            bool log = Loggin();
            if (log)
            {
                while (true)
                {
                    switch (Menu())
                    {
                        case EnumMenu.ObtenerSaldo:
                            Saldo(acciones);
                            break;
                        case EnumMenu.Depositar:
                            Depositar(acciones);
                            break;
                        case EnumMenu.Retirar:
                            Retirar(acciones);
                            break;
                        case EnumMenu.Salir:
                            Salir();
                            break;
                        default:
                            Console.WriteLine("Opción no válida");
                            break;
                    }
                }
            }
        }
        public enum EnumMenu
        {
            ObtenerSaldo = 1, Depositar, Retirar, Salir
        }
        static EnumMenu Menu()
        {
            Console.WriteLine("---------------");
            Console.WriteLine("1)Consultar");
            Console.WriteLine("2)Depositar");
            Console.WriteLine("3)Retirar");
            Console.WriteLine("4)Salir");
            Console.WriteLine("---------------");
            EnumMenu opc = (EnumMenu)Convert.ToInt32(Console.ReadLine());
            return opc;
        }
        static bool Loggin()
        {
            Console.WriteLine("Dame Pin:");
            string pin = Console.ReadLine();
            if (pin == "123")
            {
                return true;
            }
            else
            {
                Console.WriteLine("Pin incorrecto");
                return false;
            }
        }
        static void Saldo(Acciones acciones)
        {
            Console.WriteLine($"Tu saldo actual es de: {acciones.Saldo()}");
        }
        static void Depositar(Acciones acciones)
        {
            Console.WriteLine("¿Cuánto deseas depositar?");
            double dep = Convert.ToDouble(Console.ReadLine());
            acciones.Depositar(dep);
            Console.WriteLine($"Tu nuevo saldo es: {acciones.Saldo()}");
        }
        static void Retirar(Acciones acciones)
        {
            Console.WriteLine("¿Cuánto deseas retirar?");
            double ret = Convert.ToDouble(Console.ReadLine());
            acciones.Retirar(ret);
            Console.WriteLine($"Tu nuevo saldo es: {acciones.Saldo()}");
        }
        static void Salir()
        {
            Console.WriteLine("Gracias por usar el sistema. ¡Hasta luego!");
            Environment.Exit(0);

        }
    }
}
