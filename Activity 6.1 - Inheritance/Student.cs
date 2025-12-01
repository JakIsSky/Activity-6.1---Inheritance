using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_6._1___Inheritance
{
    public class Student : Person
    {
        public string StudentId { get; set; }
        public string GradeLevel { get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Student ID: " + StudentId);
            Console.WriteLine("Grade Level: " + GradeLevel);
        }
    }
}

