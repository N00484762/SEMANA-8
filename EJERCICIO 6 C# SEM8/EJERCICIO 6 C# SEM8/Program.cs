using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_6_C__SEM8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese consumo en m³: ");
            double m3 = double.Parse(Console.ReadLine());

            double total = CalcularCosto(m3);

            MostrarRecibo(m3, total);
        }
        static double CalcularCosto(double m3)
        {
            if (m3 <= 20)
            {
                return m3 * 1.80;
            }
            else
            {
                return (20 * 1.80) + ((m3 - 20) * 2.50);
            }
        }

        static void MostrarRecibo(double m3, double total)
        {
            Console.WriteLine("\n=== RECIBO DE AGUA ===");
            Console.WriteLine($"Consumo: {m3} m³");
            Console.WriteLine($"Costo total: S/{total:F2}");
        }
    }
}
