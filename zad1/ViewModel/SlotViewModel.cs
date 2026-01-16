using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;

namespace zad1.ViewModel
{
    internal class SlotViewModel
    {
   
        public Slot _slot { get; set; }

        public string _name
        {
            get { return _slot.name; }
            set { _slot.name = value; }
        }
        public double _depth
        {
            get { return _slot.depth; }
            set { _slot.depth = value; }
        }
        /*public Ship _ship
        {
            get { return _slot.ship; }
            set { _slot.ship = value; }
        }*/
        public bool _free
        {
            get { return _slot.free; }
            set { _slot.free = value; }
        }
        public string _location
        {
            get { return _slot.location; }
            set { _slot.location = value; }
        }

    }
}
