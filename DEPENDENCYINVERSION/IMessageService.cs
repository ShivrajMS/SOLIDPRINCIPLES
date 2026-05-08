using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.DEPENDENCYINVERSION
{
    internal interface IMessageService
    {
        public void SendMessage(string message);    
    }
}
