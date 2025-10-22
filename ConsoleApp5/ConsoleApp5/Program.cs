using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static decimal totalAcumulado = 0, descuento = 0, totalConDescuento = 0;
        static decimal tipoCambio = 3.50m;
        static string productoMasVendido = "", productoMasCaro = "";
        static int mayorCantidad = 0;
        static decimal mayorPrecio = 0;
        static void Main(string[] args)
        {
            Console.WriteLine("Registro y cálculo de compras");
            RegistrarProductos();
            CalcularDescuento();
            MostrarResumen();
        }
        // Ingreso de datos
        static void RegistrarProductos()
        {
            string continuar;
            do
            {
                Console.Write("\nIngrese el nombre del producto: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese la cantidad: ");
                int cantidad = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el precio unitario (S/): ");
                decimal precioUnitario = decimal.Parse(Console.ReadLine());

                decimal subtotal = cantidad * precioUnitario;
                totalAcumulado += subtotal;

                if (cantidad > mayorCantidad)
                {
                    mayorCantidad = cantidad;
                    productoMasVendido = nombre;
                }
 
                if (precioUnitario > mayorPrecio)
                {
                    mayorPrecio = precioUnitario;
                    productoMasCaro = nombre;
                }

                Console.Write("¿Desea ingresar otro producto? (S/N): ");
                continuar = Console.ReadLine().ToUpper();

            } while (continuar == "S");
        }
        static void CalcularDescuento()
        {
            if (totalAcumulado >= 500)
            {
                descuento = 0.10m;
            }
            else if (totalAcumulado >= 200)
            {
                descuento = 0.05m;
            }
            else
            {
                descuento = 0.00m;
            }

            totalConDescuento = totalAcumulado - (totalAcumulado * descuento);
        }
        // Salida
        static void MostrarResumen()
        {
            decimal totalDolares = totalConDescuento / tipoCambio;

            Console.WriteLine("\nResumen de Compra");
            Console.WriteLine($"Total antes del descuento: S/ {totalAcumulado:F2}");
            Console.WriteLine($"Descuento aplicado: {(descuento * 100)}%");
            Console.WriteLine($"Total con descuento: S/ {totalConDescuento:F2}");
            Console.WriteLine($"Total en dólares: $ {totalDolares:F2}");
            Console.WriteLine($"Producto más vendido: {productoMasVendido}");
            Console.WriteLine($"Producto más caro: {productoMasCaro}");
        }
    }
}
    

