using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;

namespace SeaportExtended.Data
{
    public class ShipEmployeeData
    {
        private List<ShipEmployee> _employees;
        private int _nextId;

        public ShipEmployeeData()
        {
            _employees = new List<ShipEmployee>();
            _nextId = 0;
        }

        public void AddEmployee(ShipEmployee employee)
        {
            _employees.Add(employee);
        }

        public void DeleteEmployee(string EGN)
        {
            _employees.RemoveAll(emp => emp.EGN == EGN);
        }

        public ShipEmployee GetEmployeeByEGN(string EGN)
        {
            return _employees.FirstOrDefault(emp => emp.EGN == EGN);
        }

        public void UpdateEmployeePosition(string EGN, string newPosition)
        {
            var employee = GetEmployeeByEGN(EGN);
            if (employee != null)
            {
                employee.position = newPosition;
            }
        }

        public void UpdateEmployeeSalary(string EGN, double newSalary)
        {
            var employee = GetEmployeeByEGN(EGN);
            if (employee != null)
            {
                employee.salary = newSalary;
            }
        }
    }
}
