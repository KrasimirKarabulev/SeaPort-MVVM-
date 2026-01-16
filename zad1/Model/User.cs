using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Welcome.Others;

namespace zad1.Model
{
    public class User
    {
        string _username;
        string _password;
        int _id;
        DateTime expires;
        public UserRolesEnum role { get; set; }
        public string Username {
            get { return _username; }
            set { _username = value; }
        }
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }
        public DateTime Expires
        {
            get { return expires; }
            set { expires = value; }
        }

        virtual public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
    }
}
