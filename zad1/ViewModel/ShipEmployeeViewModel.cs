using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Welcome.Others;
using zad1.Model;
namespace zad1.ViewModel
{
    internal class ShipEmployeeViewModel
    {
        public ShipEmployee _ship_employee {  get; set; }

        public string _f_name
        {
            get { return _ship_employee.f_name; }
            set { _ship_employee.f_name = value; }
        }
        public string _l_name
        {
            get { return _ship_employee.l_name; }
            set { _ship_employee.l_name = value; }
        }
        public int _age
        {
            get { return _ship_employee.age; }
            set { _ship_employee.age = value; }
        }
        public double _salary
        {
            get { return _ship_employee.salary; }
            set { _ship_employee.salary = value; }
        }
        public double _vacation_days
        {
            get { return _ship_employee.vacation_days; }
            set { _ship_employee.vacation_days = value; }
        }
        public string _EGN
        {
            get { return _ship_employee.EGN; }
            set { _ship_employee.EGN = value; }
        }
        public string _bank_iban
        {
            get { return _ship_employee.bank_iban; }
            set { _ship_employee.bank_iban = value; }
        }
        public string _date_of_employment
        {
            get { return _ship_employee.date_of_employment; }
            set { _ship_employee.date_of_employment = value; }
        }
        public string _position
        {
            get { return _ship_employee.position; }
            set { _ship_employee.position = value; }
        }
        public EmployeeType _type
        {
            get { return _ship_employee.type; }
            set { _ship_employee.type = value; }
        }



    }
}
