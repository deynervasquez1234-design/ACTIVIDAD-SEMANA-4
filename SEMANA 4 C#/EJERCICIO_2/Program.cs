using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Menú de opciones — switch (C#) 
            Console.WriteLine("=== MENU DE OPERACIONES==");
            Console.WriteLine("1.Calcular el area de un circulo");
            Console.WriteLine("2.Calcular el area de un cuadrado");
            Console.WriteLine("3.Calcular el area de un triangulo");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Selecciona una opcion (1_4)");
            int opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    Console.WriteLine("Area del circulo = p*r^2");
                    break;
                case 2:
                    Console.WriteLine("Area del cuadrado = lado^2");
                    break;
                case 3:
                    Console.WriteLine("Area del triangulo = (base * altura)/2");
                    break;
                case 4:
                    Console.WriteLine("saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Ingresa un numero del 1 al 4");
                    break;

            }


        


        }
    }
}
