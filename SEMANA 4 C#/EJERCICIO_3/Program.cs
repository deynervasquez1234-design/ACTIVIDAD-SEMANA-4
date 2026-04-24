using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_3
{
    internal class Program
    {
        //Clasificación de IMC (rangos + funciones matemáticas) 
        static void Main(string[] args)
        {
            Console.WriteLine("INGRESE SU PESO:");
            double peso = double.Parse(Console.ReadLine());
            Console.WriteLine("INGRESE SU ESTATURA:");
            double estatura = double.Parse(Console.ReadLine());
            double imc = peso / Math.Pow(estatura, 2);
            double imc_red = Math.Round(imc, 2);
            if (imc_red < 18.5)
            {
                Console.WriteLine("BAJO PESO");
            }
            else if (imc < 25)
            {
                Console.WriteLine("NORMAL");

            }
            else if (imc < 30)
            {
                Console.WriteLine("SOBREPESO");
            }
            else
            {
                Console.WriteLine("OBECIDAD");
            }
        

        }
    }
}
