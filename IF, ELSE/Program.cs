using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IF__ELSE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su edad para ver si eres mayor:");
           int edad = Convert.ToInt32(Console.ReadLine());
            if ( edad >= 18)
            {
                Console.WriteLine("Es mayor");
            }
            else if (edad < 18)
            {
                Console.WriteLine("Es menor de edad");
            }
            else
            {
                Console.WriteLine("no ingreso su edad");
            }
        }
    }
}
