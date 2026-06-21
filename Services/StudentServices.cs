using Student_Managment_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Managment_System.Services
{
    internal class StudentServices 
    {
        private List<Student> Students { get; set; } = new List<Student>();
        public void AddStudent(Student student)
        {
            Students.Add(student);
        }
        public List<Student> GetAllStudents()
        {
            return Students;
        }
        public Student? FindStudentById(int id)
        {
            return Students.FirstOrDefault(x => x.Id == id);
        }
        public bool DeleteStudentbyId(int id)
        {
            var stu = Students.FirstOrDefault(x => x.Id == id);
            if (stu == null)
            {
                return false;
            }
            else
            {
                Students.Remove(stu);
                return true;
            }
        }
        public bool AddGradeToStudent(int id, double grade)

        {
            var stu = Students.FirstOrDefault(x => x.Id == id);
            if (stu == null)
            {
                return false;
            }
            else
            {
                stu.AddGrade(grade);
                return true;
            }
        }
    }

    }

