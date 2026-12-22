namespace Day11__Win_Form
{
    public enum enGender
    {
        Male,
        Female
    }

    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public enGender Gender { get; set; }

        // This text appears when a Student is shown in a ListBox.
        public override string ToString()
        {
            return $"{ID} - {Name} ({Department}, {Gender})";
        }
    }
}

