using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_5_C__SEM8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese nota final: ");
            double nota = double.Parse(Console.ReadLine());

            bool valida = ValidarNota(nota);

            if (valida)
            {
                string clasificacion = ClasificarNota(nota);
                MostrarReporte(nota, clasificacion);
            }
            else
            {
                Console.WriteLine("Error: la nota debe estar entre 0 y 20.");
            }
        }
        static bool ValidarNota(double nota)
        {
            return nota >= 0 && nota <= 20;
        }

        static string ClasificarNota(double nota)
        {
            if (nota >= 18)
            {
                return "Excelente";
            }
            else if (nota >= 14)
            {
                return "Bueno";
            }
            else if (nota >= 11)
            {
                return "Regular";
            }
            else
            {
                return "Desaprobado";
            }
        }

        static void MostrarReporte(double nota, string clasificacion)
        {
            Console.WriteLine("\n=== REPORTE ===");
            Console.WriteLine($"Nota ingresada: {nota:F2}");
            Console.WriteLine($"Clasificación: {clasificacion}");
        }
    }
}
