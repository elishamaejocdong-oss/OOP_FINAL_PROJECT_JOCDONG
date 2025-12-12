using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public abstract class User // name_staff or name_admin
    {
        protected string username;
        protected string password;

        public string Username
        {
            get { return username; }
            protected set { username = value; }
        }

        public string Password
        {
            get { return password; }
        }

        public abstract void ShowUser();
    }

}
