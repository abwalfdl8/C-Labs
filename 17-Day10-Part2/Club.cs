using System;
using System.Collections.Generic;

namespace _17_Day10_Part2
{
    public class Club
    {
        public List<Employee> Members { get; } = new List<Employee>();

        public void AddMember(Employee employee)
        {
            Members.Add(employee);

            // The Club listens for this employee's layoff event.
            employee.EmployeeLayOff += OnEmployeeLayOff;
        }

        private void OnEmployeeLayOff( object? sender,EmployeeLayOffEventArgs e)
        {
            // The Club removes a member only for this reason.
            if (e.LayOffCause == enLayOffCause.VacationStockNegative && sender is Employee employee) 
            {
                Members.Remove(employee);

                // The employee is no longer in the Club.
                employee.EmployeeLayOff -= OnEmployeeLayOff;

                Console.WriteLine(  $"Club removed employee {employee.EmployeeID}.");
                  
            }
        }
    }
}