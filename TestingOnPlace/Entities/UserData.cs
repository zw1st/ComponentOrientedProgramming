using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingOnPlace.Entities;

public class UserData
{
    public string login;
    public string password;

    public UserData(string login, string password)
    {
        this.login = login;
        this.password = password;
    }
}
