namespace Day_7_Part_3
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
            //if (numberOfSeconds < 0)
            //    throw new Exception("Seconds cannot be negative");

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
            return HashCode.Combine(hours, minutes, seconds);
        }

        // Convert the duration to total seconds.
        private int GetTotalSeconds()
        {
            return hours * 3600 + minutes * 60 + seconds;
        }

        // Add two durations.
        public static Duration operator +(Duration left, Duration right)
        {
            return new Duration(left.GetTotalSeconds() + right.GetTotalSeconds());
        }

        // Add seconds to a duration.
        public static Duration operator +(Duration duration, int seconds)
        {
            return new Duration(duration.GetTotalSeconds() + seconds);
        }

        // Add seconds to a duration.
        public static Duration operator +(int seconds, Duration duration)
        {
            return new Duration(seconds + duration.GetTotalSeconds());
        }

        // Add one minute.
        public static Duration operator ++(Duration duration)
        {
            return new Duration(duration.GetTotalSeconds() + 60);
        }

        // Subtract one minute.
        public static Duration operator --(Duration duration)
        {
            return new Duration(duration.GetTotalSeconds() - 60);
        }

        // Reverse the duration sign.
        public static Duration operator -(Duration duration)
        {
            return new Duration(-duration.GetTotalSeconds());
        }

        // Compare the total seconds.
        public static bool operator >(Duration left, Duration right)
        {
            return left.GetTotalSeconds() > right.GetTotalSeconds();
        }

        public static bool operator <(Duration left, Duration right)
        {
            return left.GetTotalSeconds() < right.GetTotalSeconds();
        }

        public static bool operator <=(Duration left, Duration right)
        {
            return left.GetTotalSeconds() <= right.GetTotalSeconds();
        }

        public static bool operator >=(Duration left, Duration right)
        {
            return left.GetTotalSeconds() >= right.GetTotalSeconds();
        }

        // A duration is true when it is not zero.
        public static implicit operator bool(Duration duration)
        {
            return duration != null && duration.GetTotalSeconds() != 0;
        }

        // Convert the duration to a date and time starting from DateTime.MinValue.
        public static explicit operator DateTime(Duration duration)
        {
            return DateTime.MinValue.AddSeconds(duration.GetTotalSeconds());
        }



    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Duration d1 = new Duration(1, 10, 10);
            Duration d2 = new Duration(1, 10, 10);

            Duration d3 = d1 + d2;
            Console.WriteLine(d3.ToString());

            Duration d4 = 100 + d2;
            Console.WriteLine(d4.ToString());

            Duration d5 = d1 + 100;
            Console.WriteLine(d5.ToString());

            Duration d6 = d1++;
            Console.WriteLine(d6.ToString());

            Duration d7 = d1--;
            Console.WriteLine(d7.ToString());

            //D1= -D2;
            Duration d8 = -d1;
            Console.WriteLine(d8.ToString());
            //D1>D2
            if(d1>d2)
            {
                Console.WriteLine("D1 Grater Than D2");
            }
            //D1<=D2
            if (d1 <= d2)
            {
                Console.WriteLine("D1 <= D2");
            }
            //If (D1);
            if(d1)
            {
                Console.WriteLine("true");
            }
            //DateTime Obj = (DateTime)D1

            DateTime d = (DateTime)d1;
            Console.WriteLine(d);



        }
    }
}
