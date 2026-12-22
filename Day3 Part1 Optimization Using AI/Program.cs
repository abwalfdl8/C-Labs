namespace Day3_Part1_Optimization_Using_AI
{
    internal class Program
    {
        #region InputValidation

        static int ReadPositiveNumber(string message)
        {
            int number;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out number) && number > 0)
                {
                    return number;
                }

                Console.WriteLine("Enter a valid positive number.");
            }
        }

        static int ReadNonNegativeNumber(string message)
        {
            int number;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out number) && number >= 0)
                {
                    return number;
                }

                Console.WriteLine("Enter a valid number that is zero or greater.");
            }
        }

        #endregion

        #region DataEntry

        static void ReadEmployeeWorkingHours(int[,] hours)
        {
            for (int employee = 0; employee < hours.GetLength(0); employee++)
            {
                for (int project = 0; project < hours.GetLength(1); project++)
                {
                    hours[employee, project] = ReadNonNegativeNumber(
                        $"Hours for employee {employee + 1}, project {project + 1}: ");
                }
            }
        }

        static void ReadWorkingHoursByEmployeeAndProjectId(int[,] hours)
        {
            int employeeCount = hours.GetLength(0);
            int projectCount = hours.GetLength(1);
            bool[,] entered = new bool[employeeCount, projectCount];
            int enteredCount = 0;

            while (enteredCount < employeeCount * projectCount)
            {
                int employeeId = ReadPositiveNumber("Enter Employee ID: ");
                int projectId = ReadPositiveNumber("Enter Project ID: ");

                if (employeeId > employeeCount || projectId > projectCount)
                {
                    Console.WriteLine("Employee ID or Project ID is outside the valid range.");
                    continue;
                }

                int employeeIndex = employeeId - 1;
                int projectIndex = projectId - 1;

                if (entered[employeeIndex, projectIndex])
                {
                    Console.WriteLine("Hours for this employee and project were already entered.");
                    continue;
                }

                hours[employeeIndex, projectIndex] =
                    ReadNonNegativeNumber("Enter working hours: ");

                entered[employeeIndex, projectIndex] = true;
                enteredCount++;
            }
        }

        #endregion

        #region Display

        static void DisplayEmployeeWorkingHours(int[,] hours)
        {
            for (int employee = 0; employee < hours.GetLength(0); employee++)
            {
                Console.Write($"Employee {employee + 1}: ");

                for (int project = 0; project < hours.GetLength(1); project++)
                {
                    Console.Write(hours[employee, project] + " ");
                }

                Console.WriteLine();
            }
        }

        static void PrintEmployeeTotalHours(int[] employeeTotals)
        {
            for (int employee = 0; employee < employeeTotals.Length; employee++)
            {
                Console.WriteLine(
                    $"Employee {employee + 1}: {employeeTotals[employee]} hours");
            }
        }

        static void PrintProjectAverageHours(int[,] hours)
        {
            int employeeCount = hours.GetLength(0);
            int projectCount = hours.GetLength(1);

            for (int project = 0; project < projectCount; project++)
            {
                int projectTotal = 0;

                for (int employee = 0; employee < employeeCount; employee++)
                {
                    projectTotal += hours[employee, project];
                }

                double averageHours = (double)projectTotal / employeeCount;

                Console.WriteLine(
                    $"Project {project + 1}: {averageHours} hours");
            }
        }

        #endregion

        #region Calculations   //Optimization

        static int[] GetEmployeeTotalHours(int[,] hours)
        {
            int employeeCount = hours.GetLength(0);
            int projectCount = hours.GetLength(1);

            // Store each employee's total so we do not recalculate it later.
            int[] employeeTotals = new int[employeeCount];

            for (int employee = 0; employee < employeeCount; employee++)
            {
                for (int project = 0; project < projectCount; project++)
                {
                    employeeTotals[employee] += hours[employee, project];
                }
            }

            // Return the totals for both printing and finding the highest.
            return employeeTotals;
        }

        static int GetEmployeeWithHighestHours(int[] employeeTotals)
        {
            // Keep the index of the employee with the highest total found so far.
            int highestEmployee = 0;

            // Start from employee 1 because employee 0 is our initial comparison.
            for (int employee = 1; employee < employeeTotals.Length; employee++)
            {
                if (employeeTotals[employee] > employeeTotals[highestEmployee])
                {
                    highestEmployee = employee;
                }
            }

            // Return the index; add 1 when displaying it because indexes start at 0.
            return highestEmployee;
        }

        #endregion
       

        #region Main

        static void Main(string[] args)
        {
            int employeeCount = ReadPositiveNumber("Enter number of employees: ");
            int projectCount = ReadPositiveNumber("Enter number of projects: ");

            int[,] hours = new int[employeeCount, projectCount];

            int choice;

            do
            {
                Console.WriteLine("Choose input method:");
                Console.WriteLine("1 - Enter hours in order");
                Console.WriteLine("2 - Enter hours using Employee ID and Project ID");

                choice = ReadPositiveNumber("Your choice: ");

                if (choice != 1 && choice != 2)
                {
                    Console.WriteLine("Choose 1 or 2.");
                }
            }
            while (choice != 1 && choice != 2);

            if (choice == 1)
            {
                ReadEmployeeWorkingHours(hours);
            }
            else
            {
                ReadWorkingHoursByEmployeeAndProjectId(hours);
            }

            Console.WriteLine("\nWorking hours:");
            DisplayEmployeeWorkingHours(hours);
            // Calculate employee totals once and reuse them.
            int[] employeeTotals = GetEmployeeTotalHours(hours);

            Console.WriteLine("\nTotal working hours for each employee:");
            PrintEmployeeTotalHours(employeeTotals);

            Console.WriteLine("\nAverage working hours for each project:");
            PrintProjectAverageHours(hours);
            // Reuse the saved totals instead of summing the hours again.
            int highestEmployee = GetEmployeeWithHighestHours(employeeTotals);

            Console.WriteLine( $"\nEmployee {highestEmployee + 1} worked the most: "
                                                               +  $"{employeeTotals[highestEmployee]} hours");
                             
                
        }

        #endregion
    }
}