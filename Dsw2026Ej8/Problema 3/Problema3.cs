using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej8.Problema_3
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copiaValor = originalValue;

            copiaValor++;

            Product copiaProducto = product;

            copiaProducto.CambiarDescripcion("Producto modificado");

            return $"{originalValue}-{copiaValor}-{product.Description}";
        }
    }
}
