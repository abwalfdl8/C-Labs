using System.Data;

namespace _05_Day_4
{
    struct HireDate
    {
        int day;
        int month;
        int year;
        #region Date Validation

        public HireDate(int d, int m, int y)
        {
            Day = d;
            Month = m;
            Year = y;

            //optimization
            if (Day > DateTime.DaysInMonth(Year, Month))
                throw new Exception("Invalid day for this month");
        }

        #endregion
        public int Day
        {
            set
            {
                if (value > 0 && value <= 31)
                {
                    day = value;
                }
                else
                {
                    throw new Exception("Invaild day");
                }
            }
            get
            {
                return day;
            }

        }
        public int Month
        {
            set
            {
                if (value > 0 && value <= 12)
                {
                    month = value;
                }
                else
                {
                    throw new Exception("Invaild month");
                }
            }
            get
            {
                return month;
            }

        }
        public int Year
        {
            set
            {
                if (value > 0)
                {
                    year = value;
                }
                else
                {
                    throw new Exception("Invaild Year..");
                }
            }
            get
            {
                return year;
            }

        }






    }
    struct Employee
    {
        int id;
        double salary;
        HireDate hireDate;
        string name;
        public Employee(int _id)
        {
            id = _id;
            salary = 0;
            hireDate = default;
            name = "";
        }
        #region Constructors

        public Employee(int id, string name, double salary, HireDate hireDate)
        {
            this.id = 0;
            this.name = "";
            this.salary = 0;
            this.hireDate = default;

            ID = id;
            Name = name;
            Salary = salary;
            HireDate = hireDate;
        }

        #endregion

        public int ID
        {
            set
            {
                if (value > 0)
                {
                    id = value;
                }
                else
                {
                    throw new Exception("Invaild ID");
                }

            }
            get
            {
                return id;
            }

        }
        public double Salary
        {
            set
            {
                if (value > 0)
                {
                    salary = value;
                }
                else
                {
                    throw new Exception("Invaild Salary");
                }
            }
            get
            {
                return salary;
            }

        }
        public HireDate HireDate
        {
            set
            {
                hireDate = value;
            }
            get
            {
                return hireDate;
            }

        }

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (value != "")
                {
                    name = value;
                }
                else
                {
                    throw new Exception("Invaild Name..");
                }
            }
        }


        public static void ReadEmployeesData(Employee[] empArr)
        {
            for (int i = 0; i < empArr.Length; i++)
            {
                Console.WriteLine($"\nEmployee Number [{i+1}]: \n");

                Console.WriteLine($"Enter Employee ID: ");
                empArr[i].ID = int.Parse(Console.ReadLine());

                Console.Write("Enter Employee Name: ");
                empArr[i].Name = Console.ReadLine();

                Console.WriteLine($"Enter Employee Salary: ");
                empArr[i].Salary = double.Parse(Console.ReadLine());

                Console.Write("Enter hire day: ");
                int day = int.Parse(Console.ReadLine());

                Console.Write("Enter hire month: ");
                int month = int.Parse(Console.ReadLine());

                Console.Write("Enter hire year: ");
                int year = int.Parse(Console.ReadLine());

                empArr[i].HireDate = new HireDate(day, month, year);

            }
        }




        #region Sort

        static bool IsAfter(HireDate first ,HireDate second)
        {
            if(first.Year>second.Year)
            {
                return true;
            }
            if(first.Year<second.Year)
            {
                return false;
            }


            if (first.Month > second.Month)
                return true;

            if (first.Month < second.Month)
                return false;


            return first.Day > second.Day;

        }
        public static void SortByHireDateV1(Employee[] empArr)
        {
            for (int i = 0; i < empArr.Length - 1; i++)
            {
                for (int j = 0; j < empArr.Length - 1; j++)
                {
                    if (IsAfter(empArr[j].HireDate, empArr[j + 1].HireDate))
                    {
                        Employee temp = empArr[j];
                        empArr[j] = empArr[j + 1];
                        empArr[j + 1] = temp;
                    }
                }
            }
        }

        #endregion

        #region SortOptimizationV2
        public static int CompareHireDates(HireDate a, HireDate b)
        {
            if (a.Year != b.Year)
                return a.Year.CompareTo(b.Year);

            if (a.Month != b.Month)
                return a.Month.CompareTo(b.Month);

            return a.Day.CompareTo(b.Day);
        }


        public static void SortByHireDateV2(Employee[] empArr)
        {
            for (int i = 0; i < empArr.Length - 1; i++)
            {
                for (int j = i + 1; j < empArr.Length; j++)
                {
                    if (CompareHireDates(empArr[i].HireDate, empArr[j].HireDate) > 0)
                    {
                        Employee temp = empArr[i];
                        empArr[i] = empArr[j];
                        empArr[j] = temp;
                    }
                }
            }
        }

        #endregion

        #region SortOptimizationV3

        // Find the oldest employee in the unsorted part.
        // Swap only once, after finding the oldest index.
        // Learning: Compare first, then swap once in each pass.
        public static void SortByHireDateV3(Employee[] empArr)
        {
            for (int i = 0; i < empArr.Length - 1; i++)
            {
                int oldestIndex = i;

                for (int j = i + 1; j < empArr.Length; j++)
                {
                    if (CompareHireDates(
                        empArr[j].HireDate,
                        empArr[oldestIndex].HireDate) < 0)
                    {
                        oldestIndex = j;
                    }
                }

                if (oldestIndex != i)
                {
                    Employee temp = empArr[i];
                    empArr[i] = empArr[oldestIndex];
                    empArr[oldestIndex] = temp;
                }
            }
        }

        #endregion
        public static void PrintEmployees(Employee[] empArr)
        {
            foreach (Employee emp in empArr)
            {
                Console.WriteLine(
                    $"ID: {emp.ID}, Name: {emp.Name}, Salary: {emp.Salary}, " +
                    $"Hire Date: {emp.HireDate.Day}/{emp.HireDate.Month}/{emp.HireDate.Year}");
            }

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            Employee.ReadEmployeesData(EmpArr);
            Employee.SortByHireDateV3(EmpArr);

            Console.WriteLine("\nEmployees sorted by hire date:");
            Employee.PrintEmployees(EmpArr);







        }


    }
}
