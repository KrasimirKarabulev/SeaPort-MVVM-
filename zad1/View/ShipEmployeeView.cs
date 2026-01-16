using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.ViewModel;

namespace zad1.View
{
    internal class ShipEmployeeView
    {
        private ShipEmployeeViewModel _viewModel;

        public ShipEmployeeView(ShipEmployeeViewModel shipEmployeeModel)
        {
            _viewModel = shipEmployeeModel;
        }

        public void Display()
        {
            Console.WriteLine("Welcome\n User: " + _viewModel._f_name + " " + _viewModel._l_name + "\n Age: " + _viewModel._age);
        }
    }
}
