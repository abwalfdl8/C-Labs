using System;

namespace _05_Day_5
{
    class Duration
    {
        int hours;
        int minutes;
        int seconds;

        public Duration(int _hours = 0, int _minutes = 0, int _seconds = 0)
        {
            Hours = _hours;
            Minutes = _minutes;
            Seconds = _seconds;
        }

        public Duration(int numberOfSeconds)
        {
            if (numberOfSeconds < 0)
                throw new Exception("Seconds cannot be negative");

            hours = numberOfSeconds / 3600;

            int remainingSeconds = numberOfSeconds % 3600;

            minutes = remainingSeconds / 60;
            seconds = remainingSeconds % 60;
        }

        public int Hours
        {
            get { return hours; }
            set
            {
                if (value >= 0)
                    hours = value;
                else
                    throw new Exception("Invalid hours");
            }
        }

        public int Minutes
        {
            get { return minutes; }
            set
            {
                if (value >= 0 && value < 60)
                    minutes = value;
                else
                    throw new Exception("Minutes must be from 0 to 59");
            }
        }

        public int Seconds
        {
            get { return seconds; }
            set
            {
                if (value >= 0 && value < 60)
                    seconds = value;
                else
                    throw new Exception("Seconds must be from 0 to 59");
            }
        }

        #region Optimized Methods

        // Change: Show hours only when hours are not zero.
        // Learning: Use if to choose the right text.
        public override string ToString()
        {
            if (hours == 0)
                return $"Minutes : {minutes}, Seconds : {seconds}";

            return $"Hours: {hours}, Minutes : {minutes}, Seconds : {seconds}";
        }

        // Change: Check the object type before comparing.
        // Learning: Check the type before using an object.
        public override bool Equals(object? obj)
        {
            if (obj is not Duration duration)
                return false;

            return hours == duration.hours
                && minutes == duration.minutes
                && seconds == duration.seconds;
        }

        // Change: Use all fields to make the hash code.
        // Learning: Equal objects should have the same hash code.
        public override int GetHashCode()
        {
            //return hours;
            return HashCode.Combine(hours, minutes, seconds);
        }

        #endregion
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Duration duration1 = new Duration(1, 10, 15);
            Duration duration2 = new Duration(1, 10, 15);
            Duration duration3 = new Duration(3600);
            Duration duration4 = new Duration(7800);
            Duration duration5 = new Duration(666);

            Duration[] durationArray =
            {
                duration1,
                duration2,
                duration3,
                duration4,
                duration5
            };

            foreach (Duration duration in durationArray)
            {
                Console.WriteLine(duration);
            }

            if (duration1.Equals(duration2))
                Console.WriteLine("\nYes, equal");
            else
                Console.WriteLine("\nNot equal");

            Console.WriteLine($"\nHashCode: {duration1.GetHashCode()}");
        }
    }
}