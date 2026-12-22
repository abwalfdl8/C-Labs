using System;

namespace _17_Day10_Part2
{
    public enum enLayOffCause
    {
        VacationStockNegative,
        AgeAbove60
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Department department = new Department();
            Club club = new Club();

            Employee employee1 = new Employee
            {
                EmployeeID = 1,
                BirthDate = new DateTime(1995, 5, 10),
                VacationStock = 3
            };

            Employee employee2 = new Employee
            {
                EmployeeID = 2,
                BirthDate = DateTime.Today.AddYears(-61),
                VacationStock = 10
            };

            // Add both employees to the Department and the Club.
            department.AddStaff(employee1);
            department.AddStaff(employee2);

            club.AddMember(employee1);
            club.AddMember(employee2);

            // This request makes employee1's vacation balance negative.
            employee1.RequestVacation( DateTime.Today,DateTime.Today.AddDays(3));

            // This checks employee2's age at the end of the year.
            employee2.EndOfYearOperation();

            Console.WriteLine($"\nEmployees left in Department: {department.Staff.Count}");
               

            Console.WriteLine( $"Members left in Club: {club.Members.Count}");
              
        }
    }
}