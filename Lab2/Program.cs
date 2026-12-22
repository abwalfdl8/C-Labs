namespace Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of employees: ");
            int employees = int.Parse(Console.ReadLine());

            Console.Write("Enter number of projects: ");
            int projects = int.Parse(Console.ReadLine());

            int[,] hours = new int[employees, projects];

            // Method 1: Enter hours in employee and project order
            /*
            for (int employee = 0; employee < employees; employee++)
            {
                for (int project = 0; project < projects; project++)
                {
                    Console.Write($"Hours for employee {employee + 1}, project {project + 1}: ");
                    hours[employee, project] = int.Parse(Console.ReadLine());
                }
            }
            */

            // Method 2: Enter hours using employee and project IDs
            for (int i = 0; i < employees * projects; i++)
            {
                Console.Write("Enter Employee ID: ");
                int employeeId = int.Parse(Console.ReadLine());

                Console.Write("Enter Project ID: ");
                int projectId = int.Parse(Console.ReadLine());

                Console.Write("Enter working hours: ");
                int workingHours = int.Parse(Console.ReadLine());

                hours[employeeId - 1, projectId - 1] = workingHours;

                Console.WriteLine("\n---------------------------------------------\n");
            }

            Console.WriteLine("\nWorking hours:");

            for (int employee = 0; employee < employees; employee++)
            {
                Console.Write($"Employee {employee + 1}: ");

                for (int project = 0; project < projects; project++)
                {
                    Console.Write(hours[employee, project] + " ");
                }

                Console.WriteLine();
            }


            Console.WriteLine("\nTotal working hours for each employee:");

            for (int employee = 0; employee < employees; employee++)
            {
                int totalHours = 0;

                for (int project = 0; project < projects; project++)
                {
                    totalHours += hours[employee, project];
                }

                Console.WriteLine($"Employee {employee + 1}: {totalHours} hours");
            }

            Console.WriteLine("\nAverage working hours for each project:");

            for (int project = 0; project < projects; project++)
            {
                int totalHours = 0;

                for (int employee = 0; employee < employees; employee++)
                {
                    totalHours += hours[employee, project];
                }

                double averageHours = (double)totalHours / employees;

                Console.WriteLine($"Project {project + 1}: {averageHours} hours");
            }

            //8-Find the employee who worked the highest total number of hours.

            int highestTotalHours = 0;
            int employeeWithHighestHours = 0;

            for (int employee = 0; employee < employees; employee++)
            {
                int totalHours = 0;

                for (int project = 0; project < projects; project++)
                {
                    totalHours += hours[employee, project];
                }

                if (totalHours > highestTotalHours)
                {
                    highestTotalHours = totalHours;
                    employeeWithHighestHours = employee;
                }
            }

            Console.WriteLine($"Employee {employeeWithHighestHours + 1} worked the most: {highestTotalHours} hours");









        }

    }
}