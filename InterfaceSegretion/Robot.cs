using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.InterfaceSegretion
{
    internal class Robot : Iworkable
    {
        public void Work()
        {
            Console.WriteLine("Robots can Work");
        }
    }
}
