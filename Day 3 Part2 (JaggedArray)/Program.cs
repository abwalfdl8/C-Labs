namespace Day_3_Part2__JaggedArray_
{
    internal class Program
    {
        #region InputValidation

        static int ReadPositiveNumber(string message)
        {
            int number;

            do
            {
                Console.WriteLine(message);
                number = int.Parse(Console.ReadLine());

                if (number < 0)
                {
                    Console.WriteLine("Invalid Input, Enter Positive Number.");
                }
            }
            while (number < 0);

            return number;
        }

   

        #endregion

        #region DataEntry

        static void ReadEmployeesData(int[][] Hours, int[] employeesID)
        {
            int employeesCount = Hours.Length;

            for (int employee = 0; employee < employeesCount; employee++)
            {
                Console.WriteLine($"Enter Employee [{employee + 1}] ID:");
                employeesID[employee] = int.Parse(Console.ReadLine());

                int projectsCount = ReadPositiveNumber("Enter Number Of Projects:");
                Hours[employee] = new int[projectsCount];

                for (int project = 0; project < projectsCount; project++)
                {
                    Console.Write($"Enter hours for project [{project + 1}]: ");
                    Hours[employee][project] = int.Parse(Console.ReadLine());
                }

                Console.WriteLine("\n-------------------------------------------------\n");
            }
        }

        #endregion

        #region Display

        static void DisplayEmployeesWorkingHours(int[][] Hours)
        {
            for (int emp = 0; emp < Hours.Length; emp++)
            {
                Console.WriteLine($"Employee Number [{emp + 1}]:");

                for (int proj = 0; proj < Hours[emp].Length; proj++)
                {
                    Console.WriteLine(
                        $"Project Number [{proj + 1}] Hours: {Hours[emp][proj]}");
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

        static void PrintEmployeeAverageHours(int[][] Hours)
        {
            int totalHours;

            for (int emp = 0; emp < Hours.Length; emp++)
            {
                totalHours = 0;

                for (int proj = 0; proj < Hours[emp].Length; proj++)
                {
                    totalHours += Hours[emp][proj];
                }

                double averageHours = (double)totalHours / Hours[emp].Length;

                Console.WriteLine(
                    $"Employee[{emp + 1}] Average Hours: {averageHours}");
            }
        }

        #endregion

        #region Calculations

        static int[] GetEmployeesTotalWorkingHours(int[][] Hours)
        {
            int[] employeesTotal = new int[Hours.Length];

            for (int emp = 0; emp < Hours.Length; emp++)
            {
                for (int proj = 0; proj < Hours[emp].Length; proj++)
                {
                    employeesTotal[emp] += Hours[emp][proj];
                }
            }

            return employeesTotal;
        }

        static int GetProjectWithHighestTotalHours(int[][] Hours)
        {
            int maxProjectCount = 0;

            for (int emp = 0; emp < Hours.Length; emp++)
            {
                if (Hours[emp].Length > maxProjectCount)
                {
                    maxProjectCount = Hours[emp].Length;
                }
            }

            int highestProjectIndex = -1;
            int highestProjectTotal = -1;

            for (int project = 0; project < maxProjectCount; project++)
            {
                int projectTotal = 0;

                for (int emp = 0; emp < Hours.Length; emp++)
                {
                    if (project < Hours[emp].Length)
                    {
                        projectTotal += Hours[emp][project];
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

        static int CountEmployeesOver40Hours(int[][] Hours)
        {
            int count = 0;
            int[] employeesTotalHours = GetEmployeesTotalWorkingHours(Hours);

            for (int emp = 0; emp < Hours.Length; emp++)
            {
                if (employeesTotalHours[emp] > 40)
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
            int employees = ReadPositiveNumber("Enter Employees Count:");

            int[][] Hours = new int[employees][];
            int[] employeesID = new int[employees];

            Console.WriteLine("\n-------------------------------------------------\n");

            ReadEmployeesData(Hours, employeesID);

            Console.WriteLine("\n-------------------------------------------------\n");
            DisplayEmployeesWorkingHours(Hours);

            Console.WriteLine("\nEmployees Total Hours:");
            int[] employeeTotal = GetEmployeesTotalWorkingHours(Hours);
            PrintEmployeeTotalHours(employeeTotal);

            Console.WriteLine("\nEmployee Average Hours:");
            PrintEmployeeAverageHours(Hours);

            Console.WriteLine("\nProject With Highest Total Working Hours:");
            int highestProjectIndex = GetProjectWithHighestTotalHours(Hours);
            Console.WriteLine($"Highest Project Number: {highestProjectIndex + 1}");

            Console.WriteLine("\nCount Employees Over 40 Hours:");
            int employeesOver40Hours = CountEmployeesOver40Hours(Hours);
            Console.WriteLine($"Count Of Employees Over 40 Hours: {employeesOver40Hours}");
                
        }

        #endregion
    }
}