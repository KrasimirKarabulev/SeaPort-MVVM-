using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Welcome.Others;
using zad1.Model;
namespace zad1.ViewModel
{
    internal class ShipViewModel
    {

        public Ship _ship { get; set; }

        public string _name
        {
            get { return _ship.name; }
            set { _ship.name = value; }
        }
        public ShipEmployee[] _employees 
        {
            get { return _ship.employees; }
            set { _ship.employees = value; }
        }
        public double _weight
        {
            get { return _ship.weight; }
            set { _ship.weight = value; }
        }
        public double _min_sea_level
        {
            get { return _ship.min_sea_level; }
            set { _ship.min_sea_level = value; }
        }
        public ShipType _type
        {
            get { return _ship.type; }
            set { _ship.type = value; }
        }
    }
}
