using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_6._1___Inheritance
{
    public class CollegeStudent : Student
    {
        public string UniversityName { get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("University Name: " + UniversityName);

        }
    }
}
