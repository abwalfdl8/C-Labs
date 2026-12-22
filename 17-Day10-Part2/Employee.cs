using System;

namespace _17_Day10_Part2
{
    //publisher
    public class Employee
    {
        public int EmployeeID { get; set; }
        public DateTime BirthDate { get; set; }
        public int VacationStock { get; set; }

        // The Department and Club can listen to this event.
        public event EventHandler<EmployeeLayOffEventArgs>? EmployeeLayOff;

        private int Age
        {
            get
            {
                int age = DateTime.Today.Year - BirthDate.Year;

                // Subtract one if the birthday has not happened yet this year.
                if (BirthDate.Date > DateTime.Today)
                    age--;

                return age;
            }
        }

        // This method sends the event to all subscribers.
        protected virtual void OnEmployeeLayOff(EmployeeLayOffEventArgs e)
        {
            EmployeeLayOff?.Invoke(this, e);
        }

        public bool RequestVacation(DateTime from, DateTime to)
        {
            // The end date must be the same day or after the start date.
            if (to.Date < from.Date)
                return false;

            // Count both the start date and the end date.
            int requestedDays = (to.Date - from.Date).Days + 1;

            VacationStock -= requestedDays;

            // A negative balance causes a layoff event.
            if (VacationStock < 0)
            {
                OnEmployeeLayOff( new EmployeeLayOffEventArgs(enLayOffCause.VacationStockNegative));                 
                return false;
            }

            return true;
        }

        public void EndOfYearOperation()
        {
            // Check the vacation balance first.
            if (VacationStock < 0)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs(enLayOffCause.VacationStockNegative));   
                        
            }
            // If the balance is fine, check the employee's age.
            else if (Age > 60)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs( enLayOffCause.AgeAbove60));       
                
            }
        }
    }
}