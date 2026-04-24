using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_1
{
    internal class Program
    {
        //#Enunciado: Una tienda aplica un descuento del 10% sobre el monto de la compra 
        //únicamente si el cliente gasta S/ 100 o más.
        //Escribe un programa que lea el monto y muestre el total a pagar luego del posible descuento.

        //Análisis previo: 
        //Entrada: monto (decimal, en soles). 
        //Proceso: si monto ≥ 100, aplicar descuento = monto × 0.10; sino, descuento = 0. 
        //Salida: total = monto − descuento. 
        static void Main(string[] args)
        {
            Console.WriteLine("INGRESA MONTO DE COMPRA EN SOLES:");
            double monto = double.Parse(Console.ReadLine());

            double desc = 0;
            if (monto >= 100)
            {
                desc = monto * 0.10;
            }
          
            double total = monto - desc;
            Console.WriteLine("Descuento:" + desc );

            
        }
    }
}
