using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.OPENCLOSED
{
    internal interface IDiscount
    {
        double GetDiscount(double amount);
    }
}
