using Dsw2026Ej8.Problema_1;
using Dsw2026Ej8.Problema_2;
using Dsw2026Ej8.Problema_3;
using Dsw2026Ej8.Problema_4;
using Dsw2026Ej8.Problema_5;
using Dsw2026Ej8.Problema_6;
namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Console.WriteLine("Hello, World!");

            ProductHelper phelper = new ProductHelper();

            long codigoPrueba = 58966;
            string descripcionPrueba = "Notebook HP";
            decimal precioPrueba = 121200.50m; 

            string resultado = phelper.ObtenerEtiquetaProducto(codigoPrueba, descripcionPrueba, precioPrueba);

            Console.WriteLine("--- Resultado de la prueba ---");
            Console.WriteLine(resultado); 
            */
            /*
            Problema2 problema = new Problema2();   

            string resultado = problema.CrearResumenVenta(10, "Teclado", 2, 1500);
            Console.WriteLine(resultado);
            */

            /*
            Product p = new Product(1, "Mouse", 1000);

            Problema3 problema = new Problema3();

            string resultado = problema.CompararCopias(5, p);

            Console.WriteLine(resultado);
            */
            /*
            Problema4 problema = new Problema4();

            double resultado1 = problema.CalcularPromedio(8, 10, null);
            double resultado2 = problema.CalcularPromedio(8, -1, 10);
            Console.WriteLine("Prueba 1: " + resultado1);
            Console.WriteLine("Prueba 2: " + resultado2);
            */

            /*
            Problema5 problema = new Problema5();

            Sale ventaMinorista = new RetailSale(1000);
            Sale ventaMayorista = new WholesaleSale(1000);

            Console.WriteLine(problema.ObtenerImporteFinal(ventaMinorista));
            Console.WriteLine(problema.ObtenerImporteFinal(ventaMayorista));
            */
            Problema6 problema = new Problema6();

            string resultado = problema.NormalizarCodigoProducto(" ab 123 x ");
        }
    }
}
