using DataLayer.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zad1.Model;

namespace DataLayer.DataBase
{
    public class DatabaseContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string SolutionFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string databaseFile = "Welcome.db";
            string databasePath = Path.Combine(SolutionFolder, databaseFile);
            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataBaseUser>().Property(e => e.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<DatabaseShip>().Property(e => e.Id).ValueGeneratedNever();
            modelBuilder.Entity<DatabaseSlot>().Property(e => e.Id).ValueGeneratedNever();
            modelBuilder.Entity<DatabaseShipEmployee>().Property(e => e.Id).ValueGeneratedNever();


            modelBuilder.Ignore<ShipEmployee>(); // важно: игнорира базовия клас

            modelBuilder.Entity<DatabaseShip>().ToTable("DatabaseShip");
            modelBuilder.Entity<DatabaseSlot>().ToTable("DatabaseSlot");
            modelBuilder.Entity<DatabaseShipEmployee>().ToTable("DatabaseShipEmployee");

            var user = new DataBaseUser()
            {
                Id = 1,
                Username = "John Doe",
                Password = "1234",
                role = Welcome.Others.UserRolesEnum.ADMIN,
                Expires = DateTime.Now.AddYears(20),
            };

            var user_2 = new DataBaseUser()
            {
                Id = 2,
                Username = "Krasimir Karabulev",
                Password = "12354",
                role = Welcome.Others.UserRolesEnum.DEFAULT_USER,
                Expires = DateTime.Now.AddYears(30),
            };

            var user_3 = new DataBaseUser()
            {
                Id = 3,
                Username = "Rado Debeliq",
                Password = "1231234",
                role = Welcome.Others.UserRolesEnum.DEFAULT_USER,
                Expires = DateTime.Now.AddYears(10),
            };

            modelBuilder.Entity<DataBaseUser>().HasData(user);
            modelBuilder.Entity<DataBaseUser>().HasData(user_2);
            modelBuilder.Entity<DataBaseUser>().HasData(user_3);



            var ship1 = new DatabaseShip
            {
                Id = 1,
                name = "Titanic",
                weight = 46000,
                min_sea_level = 9.8,
                type = Welcome.Others.ShipType.CARGO

            };

            var employee1 = new DatabaseShipEmployee
            {
                Id = 1,
                EGN = "1234567890",
                f_name = "Ivan",
                l_name = "Petrov",
                age = 32,
                salary = 2200,
                vacation_days = 20,
                bank_iban = "BG00XXXX0000000000",
                date_of_employment = "2020-01-01",
                position = "Captain",
                type = Welcome.Others.EmployeeType.SHIP,
                ShipId = 1
            };
            var employee2 = new DatabaseShipEmployee
            {
                Id = 2,
                EGN = "0987654321",
                f_name = "Petur",
                l_name = "Ivanov",
                age = 23,
                salary = 1800,
                vacation_days = 15,
                bank_iban = "BG00XXXX0000000123",
                date_of_employment = "2020-03-05",
                position = "Deckhand",
                type = Welcome.Others.EmployeeType.SHIP,
                ShipId = 1
            };
            var slot1 = new DatabaseSlot
            {
                Id = 1,
                name = "SlotA",
                depth = 20.5,
                free = true,
                location = "Port Varna",
                ShipId = 1   // ДОБАВИ ТОВА

            };
            var slot2 = new DatabaseSlot
            {
                Id = 2,
                name = "SlotB",
                depth = 23.5,
                free = true,
                location = "Port Varna",
                ShipId = 1   // ДОБАВИ ТОВА

            };
            var slot3 = new DatabaseSlot
            {
                Id = 3,
                name = "SlotC",
                depth = 25.5,
                free = false,
                location = "Port Varna",
                ShipId = 1

            };

            modelBuilder.Entity<DatabaseShip>().HasData(ship1);
            modelBuilder.Entity<DatabaseShipEmployee>().HasData(employee1);

            modelBuilder.Entity<DatabaseShipEmployee>().HasData(employee2);
            modelBuilder.Entity<DatabaseSlot>().HasData(slot1);
            modelBuilder.Entity<DatabaseSlot>().HasData(slot2);
            modelBuilder.Entity<DatabaseSlot>().HasData(slot3);
            modelBuilder.Entity<DatabaseSlot>()
                .HasOne(slot => slot.Ship)
                .WithMany()
                .HasForeignKey(slot => slot.ShipId);

           /* modelBuilder.Entity<DatabaseShipEmployee>()
                .HasOne(employee => employee.Ship)
                .WithMany()
                .HasForeignKey(employee => employee.ShipId);
*/
        }

        public DbSet<DataBaseUser> Users { get; set; }
        public DbSet<DatabaseShip> Ships { get; set; }
        public DbSet<DatabaseSlot> Slots { get; set; }
        public DbSet<DatabaseShipEmployee> ShipEmployees { get; set; }
    }
}