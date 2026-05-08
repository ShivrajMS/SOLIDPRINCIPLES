using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.InterfaceSegretion
{
    internal class Human : Iworkable, IEatable
    {
        public void Work()
        {
            Console.WriteLine("Humans Can Work");
        }

        public void Eat()
        {
            Console.WriteLine("Humans Can Eat");
        }
    }
}
