using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week6.StudentManagementSystem
{
    public class Student
    {
        public int studentId { get; set; }
        public string studentName { get; set; }
        public int studentAge { get; set; }
        public string studentGrade { get; set; }
        public Student(int id, string name, int age, string grade)
        {
            studentId = id;
            studentName = name;
            studentAge = age;
            studentGrade = grade;
        }
    }
}
