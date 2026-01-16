using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.ViewModel;

namespace zad1.View
{
    internal class ShipView
    {
        private ShipViewModel _viewModel;

        public ShipView(ShipViewModel shipModel)
        {
            _viewModel = shipModel;
        }

        public void Display()
        {
            Console.WriteLine("Welcome\n User: " + _viewModel._name + "\n Age: " + _viewModel._type);
        }
    }
}
