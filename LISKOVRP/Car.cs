using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.LISKOVRP
{
    internal class Car : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine("CAR can Move as it has engine");
        }

    }
}
