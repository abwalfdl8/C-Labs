using System.Threading.Channels;

namespace Day3_Problems___2DArrays
{
    internal class Program
    {
        #region InputValidation

        static int ReadNumber(string message)
        {
            int num;

            do
            {
                Console.WriteLine(message);
                num = int.Parse(Console.ReadLine());

                if (num < 0)
                {
                    Console.WriteLine("Invalid input. Enter a positive number.");
                }
            }
            while (num < 0);

            return num;
        }

        #endregion

        #region DataEntry

        static void ReadEmployeeWorkingHours(int[,] Hours)
        {
            for (int i = 0; i < Hours.GetLength(0); i++)
            {
                for (int j = 0; j < Hours.GetLength(1); j++)
                {
                    Console.Write($"Hours for employee {i + 1}, project {j + 1}: ");
                    Hours[i, j] = int.Parse(Console.ReadLine());
                }

                Console.WriteLine("\n-----------------------------------");
            }
        }

        static void ReadWorkingHoursByEmployeeAndProjectId(int[,] Hours)
        {
            for (int i = 0; i < Hours.GetLength(0) * Hours.GetLength(1); i++)
            {
                Console.Write("Enter Employee ID: ");
                int employeeId = int.Parse(Console.ReadLine());

                Console.Write("Enter Project ID: ");
                int projectId = int.Parse(Console.ReadLine());

                Console.Write("Enter working hours: ");
                int workingHours = int.Parse(Console.ReadLine());

                Hours[employeeId - 1, projectId - 1] = workingHours;

                Console.WriteLine("\n---------------------------------------");
            }
        }

        #endregion

        #region Display

        static void DisplayEmployeeWorkingHour(int[,] Hours)
        {
            for (int i = 0; i < Hours.GetLength(0); i++)
            {
                Console.WriteLine($"Employee [{i + 1}]: ");

                for (int j = 0; j < Hours.GetLength(1); j++)
                {
                    Console.Write(Hours[i, j] + " ");
                }

                Console.WriteLine();
            }
        }

        static void PrintEmployeeTotalWorkHours(int[,] Hours)
        {
            for (int employee = 0; employee < Hours.GetLength(0); employee++)
            {
                int totalHours = 0;

                for (int project = 0; project < Hours.GetLength(1); project++)
                {
                    totalHours += Hours[employee, project];
                }

                Console.WriteLine($"Employee {employee + 1}: {totalHours} hours");
            }
        }

        static void PrintProjectAverageWorkHours(int[,] Hours)
        {
            for (int project = 0; project < Hours.GetLength(1); project++)
            {
                int totalHours = 0;

                for (int employee = 0; employee < Hours.GetLength(0); employee++)
                {
                    totalHours += Hours[employee, project];
                }

                double averageHours = (double)totalHours / Hours.GetLength(0);
                Console.WriteLine($"Project {project + 1}: {averageHours} hours");
            }
        }

        #endregion

        #region Calculations

        static int GetEmployeeWithHighestHours(int[,] Hours)
        {
            int highestTotalHours = int.MinValue;
            int employeeWithHighestHours = -1;

            for (int employee = 0; employee < Hours.GetLength(0); employee++)
            {
                int totalHours = 0;

                for (int project = 0; project < Hours.GetLength(1); project++)
                {
                    totalHours += Hours[employee, project];
                }

                if (totalHours > highestTotalHours)
                {
                    highestTotalHours = totalHours;
                    employeeWithHighestHours = employee;
                }
            }

            return employeeWithHighestHours + 1;
        }

        #endregion

        #region Main

        static void Main(string[] args)
        {
            int employeeNumbers = ReadNumber("Enter Number Of Employees: ");
            int projectNumbers = ReadNumber("Enter Number Of Projects: ");

            int[,] Hours = new int[employeeNumbers, projectNumbers];

            Console.WriteLine("Choose input method:");
            Console.WriteLine("1 - Enter hours by employee and project order");
            Console.WriteLine("2 - Enter hours using Employee ID and Project ID");
            Console.Write("Your choice: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    ReadEmployeeWorkingHours(Hours);
                    break;

                case 2:
                    ReadWorkingHoursByEmployeeAndProjectId(Hours);
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\nWorking Hours: ");
            DisplayEmployeeWorkingHour(Hours);

            Console.WriteLine("\nTotal Working Hours For Each Employee: ");
            PrintEmployeeTotalWorkHours(Hours);

            Console.WriteLine("\nAverage Working Hours For Each Project: ");
            PrintProjectAverageWorkHours(Hours);

            Console.WriteLine("\nEmployee Who Works Highest Hours: ");
            Console.WriteLine(GetEmployeeWithHighestHours(Hours));
        }

        #endregion
    }
}