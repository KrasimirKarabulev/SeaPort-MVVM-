using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Welcome.Others;
namespace zad1.Model
{
    public class Ship
    {
        int _id;
        string _name;
        ShipEmployee[] _employees;
        double _weight;
        double _min_sea_level;
        ShipType _type;
        public Ship() { }

        public string name { get { return _name; } set { _name = value; } }
        public double weight { get { return _weight; } set { _weight = value; } }
        
        public ShipType type { get { return _type; } set { _type = value; } }

        public double min_sea_level { get { return _min_sea_level; } set { _min_sea_level = value; } }

        public void add_employee(ShipEmployee emp)
        {
            _employees.Append(emp);

        }

        public void remove_employee(string EGN)
        {

            _employees = _employees.Where(emp => emp.EGN != EGN).ToArray();
                
        }
        public ShipEmployee[] employees { get { return _employees; } set {  _employees = value; } }

        virtual public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

    }
}
