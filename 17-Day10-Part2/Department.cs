using System;
using System.Collections.Generic;

namespace _17_Day10_Part2
{
    public class Department
    {
        public List<Employee> Staff { get; } = new List<Employee>();

        public void AddStaff(Employee employee)
        {
            Staff.Add(employee);

            // The Department listens for this employee's layoff event.
            employee.EmployeeLayOff += OnEmployeeLayOff;
        }

        private void OnEmployeeLayOff( object? sender,EmployeeLayOffEventArgs e)     
        {
            if (sender is Employee employee)
            {
                Staff.Remove(employee);

                // The employee is no longer in the Department.
                employee.EmployeeLayOff -= OnEmployeeLayOff;

                Console.WriteLine($"Department removed employee {employee.EmployeeID}.");
                    
            }
        }
    }
}