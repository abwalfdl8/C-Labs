using System.Collections.Generic;

namespace Day11__Win_Form
{
    internal static class StudentRepository
    {
        // All forms use this one shared list.
        public static List<Student> Students { get; } = new List<Student>();
    }
}
