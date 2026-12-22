namespace Lab2_Part2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region jagged Array
            //Console.Write("Enter number of employees: ");
            //int employeesCount = int.Parse(Console.ReadLine());

            //int[] employeeIds = new int[employeesCount];

            //int[][] hours = new int[employeesCount][];
            //int maxProjects = 0;

            //for (int employee = 0; employee < employeesCount; employee++)
            //{
            //    Console.Write("Enter Employee ID: ");
            //    employeeIds[employee] = int.Parse(Console.ReadLine());

            //    Console.Write($"How many projects for employee {employeeIds[employee]}? ");
            //    int projectsCount = int.Parse(Console.ReadLine());


            //    if (projectsCount > maxProjects)
            //    {
            //        maxProjects = projectsCount;
            //    }

            //    hours[employee] = new int[projectsCount];

            //    for (int project = 0; project < projectsCount; project++)
            //    {
            //        Console.Write($"Enter hours for project {project + 1}: ");
            //        hours[employee][project] = int.Parse(Console.ReadLine());
            //    }



            //}

            //for (int employee = 0; employee < employeesCount; employee++)
            //{
            //    Console.WriteLine($"\nEmployee ID: {employeeIds[employee]}");

            //    int totalHours = 0;

            //    for (int project = 0; project < hours[employee].Length; project++)
            //    {
            //        Console.WriteLine($"Project {project + 1}: {hours[employee][project]} hours");
            //        totalHours += hours[employee][project];
            //    }

            //    Console.WriteLine($"Total hours: {totalHours}");

            //    double averageHours = 0;

            //    if (hours[employee].Length > 0)
            //    {
            //        averageHours = (double)totalHours / hours[employee].Length;
            //    }

            //    Console.WriteLine($"Average hours: {averageHours}");
            //}

            //// Find the project with the highest total working hours
            int highestProjectTotal = -1;
            int highestProjectNumber = -1;

            for (int project = 0; project < maxProjects; project++)
            {
                int projectTotal = 0;

                for (int employee = 0; employee < employeesCount; employee++)
                {
                    if (project < hours[employee].Length)
                    {
                        projectTotal += hours[employee][project];
                    }
                }

                if (projectTotal > highestProjectTotal)
                {
                    highestProjectTotal = projectTotal;
                    highestProjectNumber = project;
                }
            }

            if (highestProjectNumber != -1)
            {
                Console.WriteLine($"Project {highestProjectNumber + 1} has the highest total: {highestProjectTotal} hours");

            }

            //// Count employees who worked more than 40 hours in total
            //int employeesOver40 = 0;

            //for (int employee = 0; employee < employeesCount; employee++)
            //{
            //    int totalHours = 0;

            //    for (int project = 0; project < hours[employee].Length; project++)
            //    {
            //        totalHours += hours[employee][project];
            //    }

            //    if (totalHours > 40)
            //    {
            //        employeesOver40++;
            //    }
            //}

            //Console.WriteLine($"Employees who worked more than 40 hours: {employeesOver40}");



            #endregion

            #region jaggedArray Optimized Using AI

            Console.Write("Enter number of employees: ");
            int employeesCount = int.Parse(Console.ReadLine());

            int[] employeeIds = new int[employeesCount];
            int[][] hours = new int[employeesCount][];
            int maxProjects = 0;

            for (int employee = 0; employee < employeesCount; employee++)
            {
                Console.Write("Enter Employee ID: ");
                employeeIds[employee] = int.Parse(Console.ReadLine());

                Console.Write($"How many projects for employee {employeeIds[employee]}? ");
                int projectsCount = int.Parse(Console.ReadLine());

                if (projectsCount > maxProjects)
                {
                    maxProjects = projectsCount;
                }

                hours[employee] = new int[projectsCount];

                for (int project = 0; project < projectsCount; project++)
                {
                    Console.Write($"Enter hours for project {project + 1}: ");
                    hours[employee][project] = int.Parse(Console.ReadLine());
                }
            }

            int[] projectTotals = new int[maxProjects];
            int employeesOver40 = 0;

            for (int employee = 0; employee < employeesCount; employee++)
            {
                Console.WriteLine($"\nEmployee ID: {employeeIds[employee]}");

                int totalHours = 0;

                for (int project = 0; project < hours[employee].Length; project++)
                {
                    int projectHours = hours[employee][project];

                    Console.WriteLine($"Project {project + 1}: {projectHours} hours");

                    totalHours += projectHours;
                    projectTotals[project] += projectHours;
                }

                Console.WriteLine($"Total hours: {totalHours}");

                double averageHours = 0;

                if (hours[employee].Length > 0)
                {
                    averageHours = (double)totalHours / hours[employee].Length;
                }

                Console.WriteLine($"Average hours: {averageHours}");

                if (totalHours > 40)
                {
                    employeesOver40++;
                }
            }

            int highestProjectTotal = -1;
            int highestProjectNumber = -1;

            for (int project = 0; project < maxProjects; project++)
            {
                if (projectTotals[project] > highestProjectTotal)
                {
                    highestProjectTotal = projectTotals[project];
                    highestProjectNumber = project;
                }
            }

            if (highestProjectNumber != -1)
            {
                Console.WriteLine(
                    $"Project {highestProjectNumber + 1} has the highest total: {highestProjectTotal} hours");
            }
            else
            {
                Console.WriteLine("There are no projects.");
            }

            Console.WriteLine(
                $"Employees who worked more than 40 hours: {employeesOver40}");

            #endregion






        }
    }
}
