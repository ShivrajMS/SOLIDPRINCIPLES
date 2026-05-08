using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.LISKOVRP
{
    internal class Bicycle: Vehicle
    {
        public override void Move()
        {
            Console.WriteLine("Bycycle Can also move as it has Pedals");
        }
    }
}
