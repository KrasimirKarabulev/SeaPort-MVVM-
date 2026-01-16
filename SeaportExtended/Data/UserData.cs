using System;
using System.Security.Cryptography.X509Certificates;
using Welcome.Others;
using zad1.Model;

public class UserData
{
    List<User> _users;
    int _nextid;
    public UserData()
	{   
		_nextid = 0;
        _users = new List<User>();
	}

    public void AddUser(User user)
    {
        user.Id = _nextid++;
        _users.Add(user);
    }

    public void DeleteUser(User user)
    {
        foreach (User us in _users)
        {
            if (us.Id == user.Id)
            {
                _users.Remove(us);
            }
        }
    }

    public bool ValidateUser(string name, string password)
    {
        foreach (var user in _users)
        {
            if (user.Username == name && user.Password == password)
            {
                return true;
            }
        }
        return false;

    }
    public bool ValidateUserLambda(string name, string password)
    {
        return _users.Where(x => x.Username == name && x.Password == password).FirstOrDefault() != null ? true : false; ;
    }
    public bool ValidateUserLinq(string name, string password)
    {
        var ret = from user in _users
                  where user.Username == name && user.Password == password
                  select user.Id;
        return ret!=null?true: false;

    }

    public User getUser(string name, string password) 
    {
        var user = from us in _users
                    where us.Username == name && us.Password == password
                    select us;
        return (User)user;
                    
    }
    public void SetActive(string name, DateTime date)
    {
        var user = from us in _users
                   where us.Username == name
                   select us;
        User poe = (User)user;
        poe.Expires = date;

    }

    public void AssignUserRole(string name, UserRolesEnum role)
    {
        var user = from us in _users
                   where us.Username == name
                   select us;
        User poe = (User)user;
        poe.role = role;

    }
}
