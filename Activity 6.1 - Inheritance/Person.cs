using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_6._1___Inheritance
{
    public class Person
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public DateTime Birthday { get; set; }
        public void DisplayInfo()
        {

            Console.WriteLine($"Name: {FirstName} {MiddleName} {LastName}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Birthday: {Birthday.ToString()}");
        }

    }
}
