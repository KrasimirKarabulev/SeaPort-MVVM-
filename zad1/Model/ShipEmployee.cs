using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Welcome.Others;

namespace zad1.Model
{
    public class ShipEmployee
    {
        string _f_name;
        string _l_name;
        int _age;
        int _id;
        double _salary;
        double _vacation_days;
        string _EGN;
        string _bank_iban;
        string _date_of_employment;
        string _position;
        EmployeeType _type;
        Ship ship;
        public string f_name { get; set; }
        public string l_name { get; set; }
        public int age { get; set; }
        public double salary { get; set; }
        public double vacation_days { get; set; }
        public string EGN { get; set; }
        public string bank_iban { get; set; }
        public string date_of_employment { get; set; }
        public string position { get; set; }

        public EmployeeType type { get; set; }
       /* virtual public int Id
        {
            get { return _id; }
            set { _id = value; }
        }*/
    }
}
