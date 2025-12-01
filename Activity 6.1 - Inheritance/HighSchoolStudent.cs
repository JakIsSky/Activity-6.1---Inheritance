using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_6._1___Inheritance
{
    public class HighSchoolStudent : Student
    {
        public string SchoolName { get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("School Name: " + SchoolName);
        }
    }
}
