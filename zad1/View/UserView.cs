using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.ViewModel;

namespace zad1.View
{
    public class UserView
    {
        private UserViewModel _viewModel;

        public UserView(UserViewModel userView)
        {
            _viewModel = userView;
        }

        public void Display()
        {
            Console.WriteLine("Welcome\n User: " + _viewModel._user.Username + "\n Role: " + _viewModel._user.role);
        }

        public void DisplayError()
        {
            throw new Exception("Error xD");
        }
    }
}
