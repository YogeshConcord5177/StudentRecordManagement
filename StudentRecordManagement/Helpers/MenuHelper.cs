using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using StudentRecordManagement.Models;
using StudentRecordManagement.Services;

namespace StudentRecordManagement.Helpers
{
    public class MenuHelper
    {
        public void showMenu()
        {
            int val = 0;
            while (val != 6)
            {
                Console.WriteLine("===== Student Record Management =====");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2.View All Student");
                Console.WriteLine("3.Search Student");
                Console.WriteLine("4.Update Student Info");
                Console.WriteLine("5.Delete Student Info");
                Console.WriteLine("6.Exit");
                Console.WriteLine();
                Console.WriteLine("Enter your choice:");
                val = int.Parse(Console.ReadLine());
                switch (val)
                {
                    case 1: // Add Student
                        Console.WriteLine("== Enter Student Information ==");
                        Student student = new Student();
                        Random random = new Random();
                        student.StudentId = random.Next(1000, 10000);
                        Console.WriteLine("Enter the Student Name:");
                        student.StudentName = Console.ReadLine();
                        Console.WriteLine("Enter the Student Email:");
                        student.StudentEmail = Console.ReadLine();
                        Console.WriteLine("Enter Student Age:");
                        student.Age = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter enrolled course:");
                        student.Course = Console.ReadLine();
                        Console.WriteLine("Enter Student Mobile Number:");
                        student.Phone = Console.ReadLine();
                        StudentService.AddStudent(student);
                        Console.WriteLine("Student Enrolled Successfully");
                        break;
                    case 2: //view all student
                        Console.WriteLine(":Loading Student List......");
                        List<Student> students = StudentService.GetAllStudents();
                        if (students.Count > 0)
                        {
                            Console.WriteLine("Id\tName\t\tEmail\t\t\tAge\tCourse\t\tPhone");
                            foreach (Student stu in students)
                            {
                                Console.WriteLine($"{stu.StudentId}\t{stu.StudentName}\t\t{stu.StudentEmail}\t{stu.Age}\t{stu.Course}\t\t{stu.Phone}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No Student Data Found");
                        }
                        break;
                    case 3: //Search Student
                        Console.WriteLine("Enter the Student Id:");
                        int id = int.Parse(Console.ReadLine());
                        List<Student> searchStudent = StudentService.SearchStudent(id);
                        //searchStudent.Add("one");
                        if (searchStudent.Count > 0)
                        {
                            Console.WriteLine("Id\tName\t\tEmail\t\t\tAge\tCourse\t\tPhone");
                            foreach (Student stu in searchStudent)
                            {
                                Console.WriteLine($"{stu.StudentId}\t{stu.StudentName}\t\t{stu.StudentEmail}\t{stu.Age}\t{stu.Course}\t\t{stu.Phone}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No Student exists with this Id");
                        }
                        break;
                    case 4: //update student info
                        Console.WriteLine("Enter the StudentId:");
                        int idForUpdate = int.Parse(Console.ReadLine());
                        bool idValid = StudentService.IdValid(idForUpdate);
                        if (idValid)
                        {
                            bool continueUpdate = true;
                            while (continueUpdate)
                            {
                                Console.WriteLine("What do you want to update:");
                                Console.WriteLine("1.Student Name");
                                Console.WriteLine("2.Student Age");
                                Console.WriteLine("3.Enrolled Course");
                                Console.WriteLine("4.Student Email");
                                Console.WriteLine("5.StudentPhone");
                                Console.WriteLine("6.Exit");
                                int updateChoice = int.Parse(Console.ReadLine());

                                switch (updateChoice)
                                {
                                    case 1://update Name
                                        Console.WriteLine("Enter the Student Name:");
                                        string NewName = Console.ReadLine();
                                        StudentService.UpdateStudentName(idForUpdate, NewName);
                                        break;
                                    case 2://update Age
                                        Console.WriteLine("Enter the Student Age:");
                                        int NewAge = int.Parse(Console.ReadLine());
                                        StudentService.UpdateStudentAge(idForUpdate, NewAge);
                                        break;
                                    case 3://Update Course
                                        Console.WriteLine("Enter the New Course :");
                                        string NewCourse = Console.ReadLine();
                                        StudentService.UpdateStudentCourse(idForUpdate, NewCourse);
                                        break;
                                    case 4://update email
                                        Console.WriteLine("Enter the Student Email:");
                                        string NewEmail = Console.ReadLine();
                                        StudentService.UpdateStudentEmail(idForUpdate, NewEmail);
                                        break;
                                    case 5://Update Student Phone
                                        Console.WriteLine("Enter the Student Phone:");
                                        string NewPhone = Console.ReadLine();
                                        StudentService.UpdateStudentPhone(idForUpdate, NewPhone);
                                        break;
                                    case 6:
                                        continueUpdate = false;
                                        break;
                                    default:
                                        Console.WriteLine("Invalid Choice");
                                        break;
                                }
                            }
                            Console.WriteLine("Student Updated Successfully");
                        }
                        else
                        {
                            Console.WriteLine("No Student link with this Id:" + idForUpdate);
                        }
                        break;
                    case 5://Delete Student Info
                        Console.WriteLine("Enter the Id of Student: ");
                        int DeleteId = int.Parse(Console.ReadLine());
                        bool idValidForDeletion = StudentService.IdValid(DeleteId);
                        if (idValidForDeletion)
                        {
                            StudentService.DeleteStudent(DeleteId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Id or Data Not found");
                        }
                        break;
                    case 6:
                        break;
                }
            }
        }
    }
}
