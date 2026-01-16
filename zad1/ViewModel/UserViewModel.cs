using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Welcome.Others;
using zad1.Model;

namespace zad1.ViewModel { 
    public class UserViewModel
    {
        public User _user { get; set; }
       
        public string _username {
            get { return _user.Username; }
            set { _user.Username = value; }
        }
        public string _password
        {
            get { return _user.Password; }
            set { _user.Password = value; }
        }
        public UserRolesEnum _roles
        {
            get { return _user.role; }
            set { _user.role = value; }
        }

        public UserViewModel(User user)
        {   
            _user = user;
        }
    }
}
