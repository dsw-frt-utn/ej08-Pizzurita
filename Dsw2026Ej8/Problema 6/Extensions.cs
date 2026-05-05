using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej8.Problema_6
{
    public static class Extensions
    {
        public static string ToProductCode(this string code)
        {
            if (code == null)
            {
                return "SIN-CODIGO";
            }

            string codigoNormalizado = code.Trim();

            codigoNormalizado = codigoNormalizado.ToUpper();

            codigoNormalizado = codigoNormalizado.Replace(" ", "-");

            return codigoNormalizado;
        }
    }
}
