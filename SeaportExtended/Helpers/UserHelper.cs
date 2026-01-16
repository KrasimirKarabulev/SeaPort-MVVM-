using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;
namespace SeaportExtended.Helpers
{
    static class UserHelper
    {
        static void toString(this User user)
        {
            Console.WriteLine(user.Id + " " + user.Username + " with a role:" + user.role + "\n");
        }
        static void validateCreadentials(this User user, string name, string password)
        {
            if(name == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The Username cannot be empty");
            }
            if(password == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The password cannot be empty");

            }
        }
        static User getUser(this User user, string name, string password)
        {
            UserData userData = new UserData();
            return userData.getUser(name, password);

        }
    }
}
