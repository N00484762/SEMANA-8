using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_2_C__SEM8
{
    internal class Program
    {
        static double notaMinima = 11;

        static void Main(string[] args)
        {
            Console.Write("Ingrese nota 1: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese nota 2: ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese nota 3: ");
            double n3 = double.Parse(Console.ReadLine());

            double promedio = CalcularPromedio(n1, n2, n3);
            string estado = ClasificarEstudiante(promedio);

            MostrarReporte(promedio, estado);
        }
        static double CalcularPromedio(double n1, double n2, double n3)
        {
            return (n1 + n2 + n3) / 3;
        }

        static string ClasificarEstudiante(double promedio)
        {
            if (promedio >= notaMinima)
            {
                return "Aprobado";
            }
            else
            {
                return "Desaprobado";
            }
        }

        static void MostrarReporte(double promedio, string estado)
        {
            Console.WriteLine("\n=== REPORTE FINAL ===");
            Console.WriteLine($"Promedio: {promedio:F2}");
            Console.WriteLine($"Estado: {estado}");
        }
    }
}
