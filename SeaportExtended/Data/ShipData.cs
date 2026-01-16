using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;
namespace SeaportExtended.Data
{
    public class ShipData
    {
        private List<Ship> _ships;
        private int _nextId;

        public ShipData()
        {
            _ships = new List<Ship>();
            _nextId = 0;
        }

        public void AddShip(Ship ship)
        {
            _ships.Add(ship);
        }

        public void DeleteShip(Ship ship)
        {
            _ships.Remove(ship);
        }

        public Ship GetShip(string name)
        {
            return _ships.FirstOrDefault(ship => ship.name == name);
        }

        public void AssignEmployeeToShip(string shipName, ShipEmployee employee)
        {
            var ship = GetShip(shipName);
            if (ship != null)
            {
                ship.add_employee(employee);
            }
        }

        public void RemoveEmployeeFromShip(string shipName, string EGN)
        {
            var ship = GetShip(shipName);
            if (ship != null)
            {
                ship.remove_employee(EGN);
            }
        }
    }
}
