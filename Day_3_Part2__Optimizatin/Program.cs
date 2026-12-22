namespace Day_3_Part2__Optimizatin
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

                Console.WriteLine("Enter a valid number greater than zero.");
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

        static void ReadEmployeesData(int[][] hours, int[] employeeIds)
        {
            for (int employee = 0; employee < hours.Length; employee++)
            {
                employeeIds[employee] =
                    ReadPositiveNumber($"Enter Employee [{employee + 1}] ID: ");

                // A project count can be zero, so use the non-negative reader.
                int projectsCount =
                    ReadNonNegativeNumber("Enter Number Of Projects: ");

                hours[employee] = new int[projectsCount];

                for (int project = 0; project < projectsCount; project++)
                {
                    hours[employee][project] =
                        ReadNonNegativeNumber(
                            $"Enter hours for project [{project + 1}]: ");
                }

                Console.WriteLine("\n-------------------------------------------------\n");
            }
        }

        #endregion

        #region Display

        static void DisplayEmployeesWorkingHours(
            int[][] hours,
            int[] employeeIds)
        {
            for (int employee = 0; employee < hours.Length; employee++)
            {
                // Use the ID entered by the user instead of the employee's row number.
                Console.WriteLine($"Employee ID [{employeeIds[employee]}]:");

                for (int project = 0; project < hours[employee].Length; project++)
                {
                    Console.WriteLine(
                        $"Project Number [{project + 1}] Hours: {hours[employee][project]}");
                }

                Console.WriteLine();
            }
        }

        static void PrintEmployeeTotalHours(
            int[] employeeTotals,
            int[] employeeIds)
        {
            for (int employee = 0; employee < employeeTotals.Length; employee++)
            {
                Console.WriteLine(
                    $"Employee ID [{employeeIds[employee]}]: {employeeTotals[employee]} hours");
            }
        }

        static void PrintEmployeeAverageHours(
            int[][] hours,
            int[] employeeTotals,
            int[] employeeIds)
        {
            for (int employee = 0; employee < hours.Length; employee++)
            {
                int projectCount = hours[employee].Length;

                if (projectCount == 0)
                {
                    Console.WriteLine(
                        $"Employee ID [{employeeIds[employee]}] has no projects.");
                }
                else
                {
                    // Reuse the total instead of adding this employee's hours again.
                    double averageHours =
                        (double)employeeTotals[employee] / projectCount;

                    Console.WriteLine(
                        $"Employee ID [{employeeIds[employee]}] Average Hours: {averageHours}");
                }
            }
        }

        #endregion

        #region Calculations

        static int[] GetEmployeesTotalWorkingHours(int[][] hours)
        {
            int[] employeeTotals = new int[hours.Length];

            for (int employee = 0; employee < hours.Length; employee++)
            {
                for (int project = 0; project < hours[employee].Length; project++)
                {
                    employeeTotals[employee] += hours[employee][project];
                }
            }

            return employeeTotals;
        }

        static int GetProjectWithHighestTotalHours(int[][] hours)
        {
            int maxProjectCount = 0;

            for (int employee = 0; employee < hours.Length; employee++)
            {
                if (hours[employee].Length > maxProjectCount)
                {
                    maxProjectCount = hours[employee].Length;
                }
            }

            int highestProjectIndex = -1;
            int highestProjectTotal = -1;

            for (int project = 0; project < maxProjectCount; project++)
            {
                int projectTotal = 0;

                for (int employee = 0; employee < hours.Length; employee++)
                {
                    // Some employees may not have this project index.
                    if (project < hours[employee].Length)
                    {
                        projectTotal += hours[employee][project];
                    }
                }

                if (projectTotal > highestProjectTotal)
                {
                    highestProjectTotal = projectTotal;
                    highestProjectIndex = project;
                }
            }

            return highestProjectIndex;
        }

        static int CountEmployeesOver40Hours(int[] employeeTotals)
        {
            int count = 0;

            // Reuse the totals already calculated in Main.
            for (int employee = 0; employee < employeeTotals.Length; employee++)
            {
                if (employeeTotals[employee] > 40)
                {
                    count++;
                }
            }

            return count;
        }

        #endregion

        #region Main

        static void Main(string[] args)
        {
            int employeesCount =
                ReadPositiveNumber("Enter Employees Count: ");

            int[][] hours = new int[employeesCount][];
            int[] employeeIds = new int[employeesCount];

            ReadEmployeesData(hours, employeeIds);

            Console.WriteLine("\nWorking Hours:");
            DisplayEmployeesWorkingHours(hours, employeeIds);

            // Optimization: calculate every employee's total once.
            // The totals are reused for display, averages, and the 40-hour count.
            int[] employeeTotals = GetEmployeesTotalWorkingHours(hours);

            Console.WriteLine("\nEmployees Total Hours:");
            PrintEmployeeTotalHours(employeeTotals, employeeIds);

            Console.WriteLine("\nEmployee Average Hours:");
            PrintEmployeeAverageHours(hours, employeeTotals, employeeIds);

            Console.WriteLine("\nProject With Highest Total Working Hours:");
            int highestProjectIndex =
                GetProjectWithHighestTotalHours(hours);

            if (highestProjectIndex >= 0)
            {
                Console.WriteLine($"Highest Project Number: {highestProjectIndex + 1}");
            }
            else
            {
                Console.WriteLine("There are no projects.");
            }

            Console.WriteLine("\nCount Of Employees Over 40 Hours:");
            int employeesOver40Hours =
                CountEmployeesOver40Hours(employeeTotals);

            Console.WriteLine(employeesOver40Hours);
        }

        #endregion
    }
}
