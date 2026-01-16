using zad1.Model;
using zad1.View;
using zad1.ViewModel;
using Microsoft.Extensions.Logging;

using SeaportExtended.Others;
using SeaportExtended.Loggers;

namespace SeaportExtended
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                User user = new User();

                user.Username = "sami";
                user.Password = "admin1234";
                user.role = Welcome.Others.UserRolesEnum.ADMIN;


                UserViewModel vmode = new UserViewModel(user);
                UserView uv = new UserView(vmode);
                uv.Display();

                uv.DisplayError();

            }
            catch (Exception e)
            {
                var log = new ActionOnError(Delegates.Log);
                log(e.Message);
                

            }
            finally
            {
                Console.WriteLine("Executed in any case");
            }

        }
    }
}