using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.OPENCLOSED
{
    internal class PriceCalculator
    {
        public double Calculator(double amount, IDiscount discount)
        {
            return discount.GetDiscount(amount);
        }
    }
}
