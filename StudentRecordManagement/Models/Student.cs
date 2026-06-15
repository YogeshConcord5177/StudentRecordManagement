using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRecordManagement.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public int Age {  get; set; }
        public string Course {  get; set; }
        public string Phone {  get; set; }


        public Student()
        {

        }

        public Student(int studentId, string studentName, string studentEmail, int age, string course, string phone)
        {
            StudentId = studentId;
            StudentName = studentName;
            StudentEmail = studentEmail;
            Age = age;
            Course = course;
            Phone = phone;
        }
    }
}
