

using DataLayer.DataBase;
using DataLayer.Model;
using zad1.Model;

using (var context = new DatabaseContext())
{
    context.Database.EnsureCreated();
    context.Add<DataBaseUser>(new DataBaseUser()
    {
        Username = "Pesho",
        Password = "chushka12345",
        Expires = DateTime.Now,
        role = Welcome.Others.UserRolesEnum.DEFAULT_USER
    });
    context.SaveChanges();
    var users = context.Users.ToList();
    Console.ReadKey();
}