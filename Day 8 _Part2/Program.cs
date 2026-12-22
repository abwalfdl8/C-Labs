using System;

namespace Day_8__Part2
{
    interface ISchoolMember
    {
        string Name { get; set; }
        void DisplayInfo();
    }

    interface IPrintable
    {
        void PrintReport();
    }

    interface IAttendable
    {
        void MarkAttendance();
    }

    class Student : ISchoolMember, IPrintable, IAttendable
    {
        public string Name { get; set; } = "";
        public int Grade { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Student: {Name}, Grade: {Grade}");
        }

        public void PrintReport()
        {
            Console.WriteLine($"Report for student: {Name}");
        }

        public void MarkAttendance()
        {
            Console.WriteLine($"Attendance marked for student: {Name}");
        }
    }

    class Teacher : ISchoolMember, IPrintable, IAttendable
    {
        public string Name { get; set; } = "";
        public string Subject { get; set; } = "";

        public void DisplayInfo()
        {
            Console.WriteLine($"Teacher: {Name}, Subject: {Subject}");
        }

        public void PrintReport()
        {
            Console.WriteLine($"Report for teacher: {Name}");
        }

        public void MarkAttendance()
        {
            Console.WriteLine($"Attendance marked for teacher: {Name}");
        }
    }

    class Administrator : ISchoolMember
    {
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";

        public void DisplayInfo()
        {
            Console.WriteLine($"Administrator: {Name}, Department: {Department}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student
            {
                Name = "Ahmed",
                Grade = 10
            };

            Teacher teacher = new Teacher
            {
                Name = "Mona",
                Subject = "Math"
            };

            Administrator administrator = new Administrator
            {
                Name = "Ali",
                Department = "Office"
            };

            ISchoolMember[] members =
            {
                student,
                teacher,
                administrator
            };

            foreach (ISchoolMember member in members)
            {
                member.DisplayInfo();
            }

            student.PrintReport();
            student.MarkAttendance();

            teacher.PrintReport();
            teacher.MarkAttendance();
        }
    }
}