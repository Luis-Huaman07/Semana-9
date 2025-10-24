using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prototipo1
{
    public static class FuncionesTienda
    {
        public static void MostrarBienvenida(string nombreTienda)
        {
            Console.WriteLine($"Bienvenido a {nombreTienda} 🛍️");
            Console.WriteLine("Gracias por preferirnos.\n");
        }

        public static double CalcularTotal(List<double> precios)
        {
            double total = 0;
            foreach (double precio in precios)
                total += precio;
            return total;
        }

        public static double AplicarDescuento(double total, double porcentaje)
        {
            double descuento = total * (porcentaje / 100);
            return total - descuento;
        }

        public static void MostrarResumen(double subtotal, double descuento, double totalFinal)
        {
            Console.WriteLine("\n--- Resumen de compra ---");
            Console.WriteLine($"Subtotal: S/. {subtotal:F2}");
            Console.WriteLine($"Descuento aplicado: S/. {descuento:F2}");
            Console.WriteLine($"Total a pagar: S/. {totalFinal:F2}");
        }

        public static bool ValidarPrecio(double precio)
        {
            return precio > 0;
        }
    }
}
