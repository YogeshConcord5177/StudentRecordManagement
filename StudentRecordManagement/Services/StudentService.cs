using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using StudentRecordManagement.Models;
using System.Globalization;

namespace StudentRecordManagement.Services
{
    public class StudentService
    {
        private static List<Student> studentList = new List<Student>();

        public static void AddStudent(Student student)
        {
            studentList.Add(student);
        }
        public static List<Student> GetAllStudents()
        {
            return studentList;
        }

        public static List<Student> SearchStudent(int id)
        {
            return studentList.Where(student => student.StudentId == id).ToList();
        }

        public static void DeleteStudent(int id) {
            Student student = studentList.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                studentList.Remove(student);
            }
        }

        public static bool IdValid(int id)
        {
            return studentList.Any(student => student.StudentId == id);

        }

        public static void UpdateStudentName(int id,string NewName)
        {
            Student student = studentList.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.StudentName = NewName;
            }

        }
        public static void UpdateStudentAge(int id,int NewAge)
        {
            Student student = studentList.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.Age = NewAge;
            }
        }
        public static void UpdateStudentCourse(int id, String NewCourse)
        {
            Student student = studentList.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.Course = NewCourse;
            }
        }
        public static void UpdateStudentPhone(int id,string NewPhone)
        {
            Student student = studentList.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.Phone = NewPhone;
            }
        }
        public static void UpdateStudentEmail(int id, string NewEmail)
        {
            Student student = studentList.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.StudentEmail = NewEmail;
            }
        }
        
    }
}
