using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.OPENCLOSED
{
    internal class FestivalDiscount: IDiscount
    {
        public double GetDiscount(double amount)
        {
            return amount * 0.8;
        }

    }
}
