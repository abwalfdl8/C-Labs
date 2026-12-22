namespace _16_Day9_part_3
{
    class Question
    {
        public int ID { get; set; }
        public string Text { get; set; }

        public override bool Equals(object? obj)
        {
            Question question = obj as Question;

            if (question != null)
            {
                return this.ID == question.ID;
            }
            else
            {
                return false;
            }

        }
        public override int GetHashCode()
        {
            //HashCode.Combine(this.ID, this.Text);
            return ID;
        }

    }
    class QuestionList : List<Question>
    {

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
