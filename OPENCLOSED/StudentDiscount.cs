using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.OPENCLOSED
{
    internal class StudentDiscount: IDiscount
    {
        public double GetDiscount(double amount)
        {
            return amount * 0.9;
        }
    }
}
