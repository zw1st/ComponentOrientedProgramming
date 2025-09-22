using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingOnPlace;

public class Human
{
    public Human(string name, string surname, int age)
    {
        Name = name;
        Surname = surname;
        Age = age;
    }

    public Human()
    {
    }

    public string Name;
    public string Surname;
    public int Age;

}
