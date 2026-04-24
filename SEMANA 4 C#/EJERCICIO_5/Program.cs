using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_5
{
    internal class Program
    {
        // Acceso a un servicio por edad (condicional doble)
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa tu edad:");
            int edad = int.Parse(Console.ReadLine());

            if (edad >= 18)
            {
                Console.WriteLine("Acceso permitido. Bienvenido.");
            }
            else
            {
                int falt = Math.Abs(18 - edad);
                Console.WriteLine("Acceso denegado.");
                Console.WriteLine("Te faltan " + falt + "años para registrarte.");




            }


        }




        
    }
}
