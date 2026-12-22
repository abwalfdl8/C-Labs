using System;

namespace Day6_Part2
{
    class Point3D
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public Point3D(int x)
        {
            X = x;
        }

        public Point3D(int x, int y) : this(x)
        {
            Y = y;
        }

        public Point3D(int x, int y, int z) : this(x, y)
        {
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Point3D point3D)
            {
                return point3D.X == X
                    && point3D.Y == Y
                    && point3D.Z == Z;
            }

            return false;
        }
    }

    internal class Program
    {
        public static void ReadPoint3D(Point3D point3D)
        {
            int x, y, z;

            Console.WriteLine("\nEnter Point Coordinates:");

            do
            {
                Console.Write("Enter X: ");
            }
            while (!int.TryParse(Console.ReadLine(), out x));

            point3D.X = x;

            do
            {
                Console.Write("Enter Y: ");
            }
            while (!int.TryParse(Console.ReadLine(), out y));

            point3D.Y = y;

            do
            {
                Console.Write("Enter Z: ");
            }
            while (!int.TryParse(Console.ReadLine(), out z));

            point3D.Z = z;
        }

        static void Main(string[] args)
        {
            Point3D p1 = new Point3D(10, 10, 10);
            Point3D p2 = new Point3D(10, 10, 10);

            ReadPoint3D(p1);
            ReadPoint3D(p2);

            Console.WriteLine(p1.ToString());
            Console.WriteLine(p2.ToString());

            if (p1 == p2)
                Console.WriteLine("== says: Equal");
            else
                Console.WriteLine("== says: Not Equal");

            if (p1.Equals(p2))
                Console.WriteLine("Equals says: Equal");
            else
                Console.WriteLine("Equals says: Not Equal");
        }
    }
}