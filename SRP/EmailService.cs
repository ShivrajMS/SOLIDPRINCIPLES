using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.SRP
{
    internal class EmailService
    {
        //public void SaveUser()
        //{
        //    Console.WriteLine("User saved to database");
        //}
        //this method sshould be in another class because here in SP only one method is allowed in one class
        // so we made UserRepository class and will write this method into UserRepository

        public void SendEmail()
        {
            Console.WriteLine("Email sent to user");
        }
    }
}

