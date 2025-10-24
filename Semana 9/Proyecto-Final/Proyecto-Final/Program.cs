using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prototipo1;

namespace Proyecto_Final
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FuncionesTienda.MostrarBienvenida("MiTiendaOnline");

            List<double> precios = new List<double>();
            Console.WriteLine("Ingrese los precios de los productos (0 para terminar):");

            double precio;
            do
            {
                Console.Write("Precio: ");
                precio = double.Parse(Console.ReadLine());

                if (FuncionesTienda.ValidarPrecio(precio))
                    precios.Add(precio);

            } while (precio != 0);

            double subtotal = FuncionesTienda.CalcularTotal(precios);
            double totalConDescuento = FuncionesTienda.AplicarDescuento(subtotal, 10);
            double descuento = subtotal - totalConDescuento;

            FuncionesTienda.MostrarResumen(subtotal, descuento, totalConDescuento);
        }
    }
}
