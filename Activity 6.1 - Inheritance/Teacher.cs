using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_6._1___Inheritance
{
    public class Teacher : Person
    {
        public string EmployeeID { get; set; }
        public string Subject { get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Employee ID: " + EmployeeID);
            Console.WriteLine("Subject: " + Subject);
        }
    }
}
