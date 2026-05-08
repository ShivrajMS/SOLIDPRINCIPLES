using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.OPENCLOSED
{
    internal class NoDiscount : IDiscount
    {
        public double GetDiscount(double amount)
        {
            return amount;
        }
    }
}
