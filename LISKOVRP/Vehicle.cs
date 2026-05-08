using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.LISKOVRP
{
    internal class Vehicle
    {
        public virtual void Move()
        {
            Console.WriteLine("Vehicle can Move");
        }
    }
}
