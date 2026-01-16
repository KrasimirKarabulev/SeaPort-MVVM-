using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;

namespace SeaportExtended.Data
{
    public class SlotData
    {
        private List<Slot> _slots;
        private int _nextId;

        public SlotData()
        {
            _slots = new List<Slot>();
            _nextId = 0;
        }

        public void AddSlot(Slot slot)
        {
            _slots.Add(slot);
        }

        public void DeleteSlot(Slot slot)
        {
            _slots.Remove(slot);
        }

        public Slot GetSlot(string name)
        {
            return _slots.FirstOrDefault(slot => slot.name == name);
        }

        public void AssignShipToSlot(string slotName, int shipID) // promenih ship ship na int shipid
        {
            var slot = GetSlot(slotName);
            if (slot != null && slot.free)
            {
                slot.ShipId = shipID;
                slot.free = false;
            }
        }

        public void FreeSlot(string slotName) // i tuk e promeneno
        {
            var slot = GetSlot(slotName);
            if (slot != null)
            {
                slot.ShipId = -1;
                slot.free = true;
            }
        }
    }
}
