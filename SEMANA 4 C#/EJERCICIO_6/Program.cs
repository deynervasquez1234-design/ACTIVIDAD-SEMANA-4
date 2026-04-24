using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_6
{
    internal class Program
    {
        //Calificación cualitativa según promedio 
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa tu nota:");
            double nota = double.Parse(Console.ReadLine());
            // Validaciones
            if (nota >= 0 && nota <= 5)
            {
                Console.WriteLine("Deficiente");
            }
            else if (nota >= 6 && nota <= 10)
            {
                Console.WriteLine("Regular");
            }
            else if (nota >= 11 && nota <= 14)
            {
                Console.WriteLine("Bueno");
            }
            else if (nota >= 15 && nota <= 20)
            {
                Console.WriteLine("Exelente");
            }
            else
            {
                Console.WriteLine("Valor invalido");
            }
                    

            
           
                
            
            
                
            







        }
    }
}
