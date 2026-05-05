using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej8.Problema_3
{
    public class Product
    {
        public long Code { get; set; }
        public string Description { get; private set; }
        public decimal Price { get; set; }

        public Product(long code, string description, decimal price)
        {
            Code = code;
            Description = description;
            Price = price;
        }

        public void CambiarDescripcion(string nuevaDescripcion)
        {
            Description = nuevaDescripcion;
        }
    }
}
