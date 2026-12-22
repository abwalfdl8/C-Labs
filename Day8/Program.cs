using System;

namespace Day8
{
    // Primary constructor
    class Point3D(int x, int y, int z) : IComparable, ICloneable, IDisposable
    {
        // Save primary constructor values in the properties.
        public int X { get; set; } = x ;
        public int Y { get; set; } = y;
        public int Z { get; set; } = z;

        // Extra constructors must chain to the primary constructor.
        public Point3D(int x) : this(x, 0, 0)
        {
        }

        public Point3D(int x, int y) : this(x, y, 0)
        {
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Point3D point)
            {
                return X == point.X
                    && Y == point.Y
                    && Z == point.Z;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        // Convert Point3D to string.
        public static implicit operator string(Point3D point)
        {
            return point.ToString();
        }

        // Allows: var (x, y, z) = point;
        public void Deconstruct(out int x, out int y, out int z)
        {
            x = X;
            y = Y;
            z = Z;
        }

        // Sort by X first, then by Y.
        public int CompareTo(object? obj)
        {
            Point3D point = obj as Point3D;

            if (point == null)
                return 1;

            if (X != point.X)
                return X.CompareTo(point.X);

            return Y.CompareTo(point.Y);
        }

        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }

        public void Dispose()
        {
            // Nothing to dispose.
        }
    }

    internal class Program
    {
        public static void ReadPoint3D(Point3D point)
        {
            int x, y, z;

            do
            {
                Console.Write("Enter X: ");
            }
            while (!int.TryParse(Console.ReadLine(), out x));

            do
            {
                Console.Write("Enter Y: ");
            }
            while (!int.TryParse(Console.ReadLine(), out y));

            do
            {
                Console.Write("Enter Z: ");
            }
            while (!int.TryParse(Console.ReadLine(), out z));

            point.X = x;
            point.Y = y;
            point.Z = z;
        }

        static void Main(string[] args)
        {
            Point3D p1 = new Point3D(3, 4, 9);
            Point3D p2 = new Point3D(5, 6, 7);
            Point3D p3 = new Point3D(10, 20, 3);

            Console.WriteLine("Enter the first point:");
            ReadPoint3D(p1);

            Console.WriteLine("Enter the second point:");
            ReadPoint3D(p2);

            // Test the cast to string.
            string pointText = (string)p1;
            Console.WriteLine(pointText);

            // Test deconstruction.
            // p1.Deconstruct(out int x,out int y,out int z);
            var (x, y, z) = p1;
            Console.WriteLine($"X: {x}, Y: {y}, Z: {z}");

            // Sort by X, then Y.
            Point3D[] points = { p1, p2, p3 };
            Array.Sort(points);

            Console.WriteLine("Sorted points:");

            for (int i = 0; i < points.Length; i++)
            {
                Console.WriteLine(points[i]);
            }

            // Test cloning.
            Point3D clonedPoint = (Point3D)p1.Clone();
            Console.WriteLine($"Cloned point: {clonedPoint}");
        }
    }
}