using System;
using StudentManagement.ConsoleApp.Data;
using StudentManagement.ConsoleApp.Entities;

namespace StudentManagement.ConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            //AddStudent();
            //Read();
            //UpdateAge();
            //Remove();

            //FilterAge();

            SortingAndPaging();

        }

        private static void SortingAndPaging()
        {
            using (var context = new StudentContext())
            {
                int pageNumber = 2; //which page u want to see
                int pageSize = 5;
                var students = context.Students
                        .OrderBy(s => s.Name)
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Age: {student.Age}, Email: {student.Email} ");
                }
            }
        }

        private static void FilterAge()
        {
            //Filter students based on age
            StudentContext db = new StudentContext();
            var filter = (from p in db.Students
                          where p.Age > 20
                          select p).ToList();
            foreach (var item in filter)
            {
                Console.WriteLine(item.Name);
            }
        }

        private static void Remove()
        {
            //Remove the student
            StudentContext db = new StudentContext();
            var student = db.Students.FirstOrDefault(s => s.Name == "John snow");
            if (student != null)
            {
                db.Students.Remove(student);
                db.SaveChanges();
                Console.WriteLine("Student record deleted");

            }
        }

        private static void UpdateAge()
        {
            //Update the student age
            StudentContext db = new StudentContext();
            var student = db.Students.Find(1);
            student.Age = 21;
            db.SaveChanges();
            Console.WriteLine("Student age updated");
        }

        private static void AddStudent()
        {
            using (var context = new StudentContext())
            {
                var student = new Student
                {
                    Name = "test43" ,
                    Age = 24,
                    Email = "test4@gmail.com"
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student detail has been added");
                
            }
        }

        private static void Read()
        {
            //To read the student details
            StudentContext db = new StudentContext();
            var students = db.Students.ToList();

            foreach (var student in students)
            {
                System.Console.WriteLine($"ID: {student.Id} , Name:  {student.Name} , Age: {student.Age} , Email: {student.Email}");
            }
        }
    }
}
