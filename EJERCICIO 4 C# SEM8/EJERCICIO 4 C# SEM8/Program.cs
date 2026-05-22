using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_4_C__SEM8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese monto en soles: ");
            double soles = double.Parse(Console.ReadLine());

            double comision = CalcularComision(soles);
            double solesNetos = CalcularSolesNetos(soles, comision);
            double dolares = CalcularDolares(solesNetos);

            MostrarComprobante(comision, solesNetos, dolares);
        }
        static double CalcularComision(double soles)
        {
            return soles * 0.02;
        }

        static double CalcularSolesNetos(double soles, double comision)
        {
            return soles - comision;
        }

        static double CalcularDolares(double solesNetos)
        {
            return solesNetos / 3.75;
        }

        static void MostrarComprobante(double comision, double solesNetos, double dolares)
        {
            Console.WriteLine("\n=== CASA DE CAMBIO ===");
            Console.WriteLine($"Comisión: S/{comision:F2}");
            Console.WriteLine($"Soles netos: S/{solesNetos:F2}");
            Console.WriteLine($"Dólares recibidos: ${dolares:F2}");
        }
    }
}
