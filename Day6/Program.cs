using System;

namespace Day6
{
    enum enGender
    {
        Male,
        Female
    }

    [Flags]
    enum enSecurityLevel : byte
    {
        Guest = 1,
        Developer = 2,
        Secretary = 4,
        DBA = 8,
        SecurityOfficer = Guest | Developer | Secretary | DBA
    }

    struct HireDate
    {
        int day;
        int month;
        int year;

        public HireDate(int d, int m, int y)
        {
            day = 0;
            month = 0;
            year = 0;

            if (y < 1 || y > 9999)
                throw new ArgumentOutOfRangeException();

            if (m < 1 || m > 12)
                throw new ArgumentOutOfRangeException();

            if (d < 1 || d > DateTime.DaysInMonth(y, m))
                throw new ArgumentOutOfRangeException();

            Day = d;
            Month = m;
            Year = y;
        }

        public int Day
        {
            get { return day; }
            set
            {
                if (value >= 1 && value <= 31)
                    day = value;
                else
                    throw new ArgumentOutOfRangeException();
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value >= 1 && value <= 12)
                    month = value;
                else
                    throw new ArgumentOutOfRangeException();
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value >= 1 && value <= 9999)
                    year = value;
                else
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    struct Employee
    {
        int id;
        double salary;
        HireDate hireDate;
        enGender gender;
        enSecurityLevel securityLevel;
        string name;

        public Employee(int _id)
        {
            id = 0;
            salary = 0;
            hireDate = default;
            gender = default;
            securityLevel = default;
            name = "";

            ID = _id;
        }

        public Employee(
            int id,
            string name,
            double salary,
            HireDate hireDate,
            enGender gender,
            enSecurityLevel securityLevel)
        {
            this.id = 0;
            this.name = "";
            this.salary = 0;
            this.hireDate = default;
            this.gender = default;
            this.securityLevel = default;

            ID = id;
            Name = name;
            Salary = salary;
            HireDate = hireDate;
            Gender = gender;
            SecurityLevel = securityLevel;
        }

        public int ID
        {
            get { return id; }
            set
            {
                if (value > 0)
                    id = value;
                else
                    throw new ArgumentException("ID must be greater than zero.");
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    throw new ArgumentException("Name cannot be empty.");
            }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value > 0 )
                    salary = value;
                else
                    throw new ArgumentException("Salary must be greater than zero.");
            }
        }

        public HireDate HireDate
        {
            get { return hireDate; }
            set { hireDate = value; }
        }

        public enGender Gender
        {
            get { return gender; }
            set
            {
                if (value == enGender.Male || value == enGender.Female)
                    gender = value;
                else
                    throw new ArgumentException("Gender must be Male or Female.");
            }
        }

        public enSecurityLevel SecurityLevel
        {
            get { return securityLevel; }
            set { securityLevel = value; }
        }

        public override string ToString()
        {
            return string.Format(
                "ID: {0}\tName: {1}\tGender: {2}\tSalary: {3:C}\tHire Date: {4}/{5}/{6}\tSecurity: {7}",
                ID,
                Name,
                Gender,
                Salary,
                HireDate.Day,
                HireDate.Month,
                HireDate.Year,
                SecurityLevel);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] empArr = new Employee[3];

            for (int i = 0; i < empArr.Length; i++)
            {
                Console.WriteLine($"\nEmployee Number [{i + 1}]");

                int id;
                do
                {
                    Console.Write("Enter ID: ");
                }
                while (!int.TryParse(Console.ReadLine(), out id) || id <= 0);

                string name;
                do
                {
                    Console.Write("Enter Name: ");
                    name = Console.ReadLine() ?? "";
                }
                while (string.IsNullOrWhiteSpace(name));

                double salary;
                do
                {
                    Console.Write("Enter Salary: ");
                }
                while (!double.TryParse(Console.ReadLine(), out salary) || salary <= 0 );
                      
                     

                enGender gender;

                while (true)
                {
                    Console.Write("Enter Gender (Male/Female): ");
                    string input = Console.ReadLine() ?? "";

                    if (string.Equals(input, "Male", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(input, "Female", StringComparison.OrdinalIgnoreCase))
                    {
                        gender = (enGender)Enum.Parse(typeof(enGender), input, true);
                        break;
                    }

                    Console.WriteLine("Enter Male or Female.");
                }

                HireDate hireDate;

                while (true)
                {
                    int day;
                    do
                    {
                        Console.Write("Enter hire day: ");
                    }
                    while (!int.TryParse(Console.ReadLine(), out day));

                    int month;
                    do
                    {
                        Console.Write("Enter hire month: ");
                    }
                    while (!int.TryParse(Console.ReadLine(), out month));

                    int year;
                    do
                    {
                        Console.Write("Enter hire year: ");
                    }
                    while (!int.TryParse(Console.ReadLine(), out year));

                    try
                    {
                        hireDate = new HireDate(day, month, year);
                        break;
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("Invalid date. Enter the date again.");
                    }
                }

                enSecurityLevel securityLevel;

                if (i == 0)
                    securityLevel = enSecurityLevel.DBA;
                else if (i == 1)
                    securityLevel = enSecurityLevel.Guest;
                else
                    securityLevel = enSecurityLevel.SecurityOfficer;

                empArr[i] = new Employee( id, name, salary, hireDate, gender,securityLevel);
                    
                   
                 
                   
                  
                  
            }

            #region Original Sort

            // This is the old sort.
            // It checks every pass, even when the array is already sorted.
            SortEmployeesV1(empArr);

            #endregion

            #region Sort Optimization

            // Change: Stop when no swap happens.
            // Learning: A sorted array needs no more passes.
            SortEmployeesOptimized(empArr);

            #endregion

            Console.WriteLine("\nEmployees sorted by ID:");

            foreach (Employee employee in empArr)
            {
                Console.WriteLine(employee.ToString());
            }

            Console.WriteLine("\nBoxing during sorting: 0");
            Console.WriteLine("Unboxing during sorting: 0");
        }

        #region Original Sort Method

        static void SortEmployeesV1(Employee[] empArr)
        {
            for (int i = 0; i < empArr.Length - 1; i++)
            {
                for (int j = 0; j < empArr.Length - 1 - i; j++)
                {
                    if (empArr[j].ID > empArr[j + 1].ID)
                    {
                        Employee temp = empArr[j];
                        empArr[j] = empArr[j + 1];
                        empArr[j + 1] = temp;
                    }
                }
            }
        }

        #endregion

        #region Optimized Sort Method

        static void SortEmployeesOptimized(Employee[] empArr)
        {
            for (int i = 0; i < empArr.Length - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < empArr.Length - 1 - i; j++)
                {
                    if (empArr[j].ID > empArr[j + 1].ID)
                    {
                        Employee temp = empArr[j];
                        empArr[j] = empArr[j + 1];
                        empArr[j + 1] = temp;

                        swapped = true;
                    }
                }

                if (swapped==false)
                    break;
            }
        }

        #endregion
    }
}