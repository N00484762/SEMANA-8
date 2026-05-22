using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_1_C__SEM8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad comprada: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el precio unitario: S/");
            double precioUnitario = double.Parse(Console.ReadLine());

            double subtotal = CalcularSubtotal(cantidad, precioUnitario);
            double igv = CalcularIGV(subtotal);
            double total = CalcularTotal(subtotal, igv);

            MostrarBoleta(cantidad, precioUnitario, subtotal, igv, total);
        }

        static double CalcularSubtotal(int cantidad, double precioUnitario)
        {
            return cantidad * precioUnitario;
        }

        static double CalcularIGV(double subtotal)
        {
            return subtotal * 0.18;
        }

        static double CalcularTotal(double subtotal, double igv)
        {
            return subtotal + igv;
        }

        static void MostrarBoleta(int cantidad, double precioUnitario,
                                  double subtotal, double igv, double total)
        {
            Console.WriteLine("\n=== BOLETA DE VENTA ===");
            Console.WriteLine($"Cantidad: {cantidad}");
            Console.WriteLine($"Precio unitario: S/{precioUnitario:F2}");
            Console.WriteLine($"Subtotal: S/{subtotal:F2}");
            Console.WriteLine($"IGV (18%): S/{igv:F2}");
            Console.WriteLine($"Total a pagar: S/{total:F2}");
        }
    }
    
}
