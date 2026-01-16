using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace zad1.Model
{
    public class Slot
    {
        int _id;
        string _name;
        double _depth;
        Ship _ship;
        bool _free;
        string _location;
        int _shipID;
        public string name { get; set; }
        public double depth { get; set; }

        //public Ship ship { get; set; }
        public int ShipId { get; set; } // или int? ако трябва

        public bool free { get; set; }
        public string location { get; set; }

        virtual public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
    }
}
