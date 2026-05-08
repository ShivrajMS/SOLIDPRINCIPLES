using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.SRP
{
    internal class UserService
    {
        private UserRepository repo = new UserRepository();
        private EmailService email = new EmailService();    

        public void CreateUser()
        {
            repo.SaveUser();
            email.SendEmail();
        }
    }
}
