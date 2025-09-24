using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap3
{
    internal class Student
    {
        public static 

        int studentID { get; set; }
        string firstName { get; set; }
        string lastName { get; set; }
        DateTime? dateOfBirth { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public Student()
        {
            studentID = 0;
            firstName = "John";
            lastName = "Doe";
            dateOfBirth = null;
        }

        public Student(int studentID, string firstName, string lastName, DateTime? dateOfBirth)
        {
            this.studentID = studentID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.dateOfBirth = dateOfBirth;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Student ID: {studentID}");
            Console.WriteLine($"Name: {firstName} {lastName}");
            Console.WriteLine($"Date of Birth: {(dateOfBirth.HasValue ? dateOfBirth.Value.ToShortDateString() : "N/A")}");
            Console.WriteLine($"Enrollment Date: {EnrollmentDate.ToShortDateString()}");
        }
    }
}
