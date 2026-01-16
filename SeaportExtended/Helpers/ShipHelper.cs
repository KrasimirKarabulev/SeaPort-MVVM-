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
    static class ShipHelper
    {
        static void toString(this Ship ship)
        {
            Console.WriteLine(ship.name + " weighs: " + ship.weight + " has a minimum sea level:" + ship.min_sea_level + " and is a:" + ship.type + "\n");
        }
        static void validateInput(this Ship ship, string name, double weight)
        {
            if (name == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The Name of the ship cannot be empty");
            }
            if (weight <= 0)
            {
                LoggerHelper.GetLogger("Error").LogError("The weight cannot be negative");

            }
        }
        static Ship GetShip(this Ship ship, string name)
        {
            ShipData shipdata = new ShipData();
            return shipdata.GetShip(name);

        }
    }
}
