using System;

namespace University_Registration_System.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentNo { get; set; }
        public string FullName { get; set; }

        // This is the property that was missing in image_f0121d.png
        // It allows the code to store "BSIT" or "BSCS" for each student.
        public string Course { get; set; }

        public int YearLevel { get; set; }
        public double GPA { get; set; }

        // Optional: Constructor to make creating students easier
        public Student() { }

        public Student(int id, string no, string name, string course, int year, double gpa)
        {
            StudentId = id;
            StudentNo = no;
            FullName = name;
            Course = course;
            YearLevel = year;
            GPA = gpa;
        }
    }
}