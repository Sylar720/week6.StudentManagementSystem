using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week6.StudentManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public new List<Student> Students = new List<Student>()
        {
            new Student(1, "Alice", 20, "A"),
            new Student(2, "Bob", 21, "B"),
            new Student(3, "Charlie", 22, "C")
        };
        private void viewAllBtn_Click(object sender, EventArgs e)
        {
            theScreen.Text = string.Empty;
            // Code to view all students
            foreach (var student in Students)
            {
                theScreen.Text += $"ID: {student.studentId}, Name: {student.studentName}, Age: {student.studentAge}, Grade: {student.studentGrade}";
                theScreen.Text += Environment.NewLine;
            }
        }
        private void searchBtn_Click(object sender, EventArgs e)
        {
            // Code to search for a student by ID
            theScreen.Text = string.Empty;
            theScreen.Text = "Enter the student's ID in the box below then click the button once more.";
            if (string.IsNullOrWhiteSpace(userInputBox.Text))
            {
                return;
            }
            else
            {
                int searchID = int.Parse(userInputBox.Text);
                var student = Students.FirstOrDefault(s => s.studentId == searchID);
                if (student != null)
                {
                    theScreen.Text = $"ID: {student.studentId}, Name: {student.studentName}, Age: {student.studentAge}, Grade: {student.studentGrade}";
                }
                else
                {
                    theScreen.Text = "Student not found.";
                }
                userInputBox.Text = string.Empty;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            theScreen.Text = "Please enter a Name, Age, and Grade. Then press the button again";
            if (string.IsNullOrWhiteSpace(userInputBox.Text))
            {
                return;
            }
            else
            {
                // Code to add a new student
                List<string> inputs = userInputBox.Text.Split(' ').Select(i => i.Trim()).ToList();
                string newName = inputs[0];
                int newAge = int.Parse(inputs[1]);
                string newGrade = inputs[2];
                int newId = Students.Max(s => s.studentId) + 1;
                Students.Add(new Student(newId, newName, newAge, newGrade));
                theScreen.Text = $"Added Student - ID: {newId}, Name: {newName}, Age: {newAge}, Grade: {newGrade}";
            }
        }

        private void removeBtn_Click(object sender, EventArgs e)
        {
            theScreen.Text = "Please enter the ID of the student you wish to remove. Then press the button again";
            if (string.IsNullOrWhiteSpace(userInputBox.Text))
            {
                return;
            }
            else
            {
                // Code to remove a student by ID
                int removeID = int.Parse(userInputBox.Text);
                var student = Students.FirstOrDefault(s => s.studentId == removeID);
                if (student != null)
                {
                    Students.Remove(student);
                    theScreen.Text = $"Removed Student - ID: {student.studentId}, Name: {student.studentName}, Age: {student.studentAge}, Grade: {student.studentGrade}";
                }
                else
                {
                    theScreen.Text = "Student not found.";
                }
                userInputBox.Text = string.Empty;
            }
        }
    }
}
