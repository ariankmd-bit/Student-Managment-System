using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Student_Managment_System.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }
        public List<double> Grades { get; set; } = new List<double>();
        public StudentStatus Status { get; set; } = StudentStatus.Active;
        public Student(int id, string firstName, string lastName, int age, string major, StudentStatus status)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Major = major;
            Status = status;
        }
        public string GetFullName()
        {
            return  FirstName +" "+LastName;
        }
        public void AddGrade(double grade)
        {
            Grades.Add(grade);
        }
        public double GetAverageGrade() { 
            if (Grades.Count == 0) { return 0; }
            else
            {
                return Grades.Average();
            }
        }
    }
}
