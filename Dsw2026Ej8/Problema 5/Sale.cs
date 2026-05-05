using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej8.Problema_5
{
    public class Sale
    {
        public decimal Amount { get; set; }

        public Sale(decimal amount)
        {
            Amount = amount;
        }

        public virtual decimal CalculateTotal()
        {
            return Amount;
        }
    }
}
