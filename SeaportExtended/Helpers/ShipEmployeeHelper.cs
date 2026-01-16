using Microsoft.Extensions.Logging;
using SeaportExtended.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;

namespace SeaportExtended.Helpers
{
    static class ShipEmployeeHelper
    {
        static void toString(this ShipEmployee employee)
        {
            Console.WriteLine(employee.f_name + " " + employee.l_name + " age: " + employee.age + " date of empployment:" + employee.date_of_employment + " EGN: " + employee.EGN + "\n");
        }
        static void validateInput(this ShipEmployee employee, string f_name, string l_name, string EGN, int age)
        {
            if (f_name == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The first Name of the employee cannot be empty");
            }
            if (l_name == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The last Name of the employee cannot be empty");
            }
            if (EGN == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The EGN of the employee cannot be empty");

            }
            if (age <= 0)
            {
                LoggerHelper.GetLogger("Error").LogError("The age of the employee cannot be negative");

            }
        }
        static ShipEmployee getEmployee(this ShipEmployee employee, string EGN)
        {
            ShipEmployeeData employeeData = new ShipEmployeeData();
            return employeeData.GetEmployeeByEGN(EGN);

        }
    }
}
