using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_4
{
    internal class Program
    {
        //Sueldo final de un empleado 
        static void Main(string[] args)
        {  
            Console.WriteLine("CATEGORIA (A-B-C):");
            string cat = Console.ReadLine().ToUpper();//convierte mayusculas a minusculas
            Console.WriteLine("HORAS TRABABJADAS:");
            double horas = double.Parse(Console.ReadLine());
            Console.WriteLine("AÑOS DE TRABAJO:");
            int años = int.Parse(Console.ReadLine());

            double tarifa = 0;
            if (cat == "A") tarifa = 33.50;
            else if (cat == "B") tarifa = 29.80;
            else if (cat == "C") tarifa = 25.70;
            else
            {
                Console.WriteLine("CATEGORIA INVALIDA");
                return;
            }

            double bono = 0;
            if (años >= 1 && años <= 3) bono = 0.00;
            else if (años >= 4 && años <= 10) bono = 0.10;
            else if (años >= 11 && años <= 17) bono = 0.20;
            else bono = 0.30;

            double sueldo_f = tarifa * horas * (1 + bono);
            Console.WriteLine($"SUELDO: S/. {sueldo_f:F2}");





        }
    }
}
