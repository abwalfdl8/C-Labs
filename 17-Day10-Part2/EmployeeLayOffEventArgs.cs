using System;

namespace _17_Day10_Part2
{
    // This class carries the layoff reason with the event.
    public class EmployeeLayOffEventArgs : EventArgs
    {
        public enLayOffCause LayOffCause { get; }

        public EmployeeLayOffEventArgs(enLayOffCause cause)
        {
            LayOffCause = cause;
        }
    }
}