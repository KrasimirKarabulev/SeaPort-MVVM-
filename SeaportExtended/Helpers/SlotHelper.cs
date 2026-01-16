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
    static public class SlotHelper
    {
        static void ToString(this Slot slot)
        {
            Console.WriteLine(slot.name + " located: " + slot.location + " has a sea level:" + slot.depth + " and is taken/free " + slot.free + "\n");
        }
        static void ValidateInput(this Slot slot, string name, string location)
        {
            if (name == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The Name of the slot cannot be empty");
            }
            if (location == "")
            {
                LoggerHelper.GetLogger("Error").LogError("The location cannot be empty");

            }
        }
        static Slot GetSlot(this Slot slot, string name)
        {
            SlotData slotData = new SlotData();
            return slotData.GetSlot(name);

        }
         
    }
}
