using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.ViewModel;
namespace zad1.View
{
    internal class SlotView
    {
        public SlotViewModel _viewModel;

        public SlotView(SlotViewModel slotModel)
        {
            _viewModel = slotModel;
        }

        public void Display()
        {
            Console.WriteLine("Welcome\n User: " + _viewModel._name + "\n Depth: " + _viewModel._depth);
        }
    }
}
