using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej8.Problema_5
{
    public class RetailSale : Sale
    {
        public RetailSale(decimal amount) : base(amount)
        {
        }

        public override decimal CalculateTotal()
        {
            return Amount;
        }
    }
}
