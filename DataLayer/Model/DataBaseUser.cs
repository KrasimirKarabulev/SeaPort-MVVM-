using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;
namespace DataLayer.Model
{
    public class DataBaseUser : User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        override public int Id{ get; set; }
    }
    public class DatabaseShip : Ship
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        override public int Id { get; set; }
    }
    public class DatabaseShipEmployee : ShipEmployee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //override public int Id { get; set; }
        public int Id { get; set; }

        public int ShipId { get; set; }  // Външен ключ
        public DatabaseShip Ship { get; set; }  // Навигационно свойство (по избор)
    }
    public class DatabaseSlot : Slot
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        override public int Id { get; set; }

        public int ShipId { get; set; }  // Външен ключ
        public DatabaseShip Ship { get; set; }  // Навигационно свойство (по избор)

    }
}
