namespace _15_Day9
{
 
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Dictionary

            Dictionary<Question, List<Choice>> Exam = new Dictionary<Question, List<Choice>>();

            Question q1 = new Question()
            {
                ID = 1,
                Text = "What is 2 + 2 ?"
            };

            List<Choice> Choices1 = new List<Choice>()
            {
                new Choice(){ Text="3",IsCorrect=false}
               ,new Choice(){Text="4",IsCorrect=true},
                new Choice() {Text="5",IsCorrect=false}
            };

            Question q2 = new Question()
            {
                ID = 2,
                Text = "What is 3 * 4 ?"
            };

            List<Choice> Choices2 = new List<Choice>()
            {
                new Choice(){ Text="10",IsCorrect=false}
               ,new Choice(){Text="15",IsCorrect=false},
                new Choice() {Text="12",IsCorrect=true}
            };

            Exam.Add(q1, Choices1);
            Exam.Add(q2, Choices2);

            foreach (KeyValuePair<Question, List<Choice>> question in Exam)
            {
                Console.WriteLine(question.Key.Text);

                foreach (Choice c in question.Value)
                {
                    Console.WriteLine("\n" + c.Text);
                }
                Console.WriteLine("-----------------------------");
            }
            #endregion


            #region Part3 Question List

            QuestionList questions = new QuestionList();

            questions.Add("What is 2 + 2?");
            questions.Add("What is 3 * 4?");
            questions.Add("What is 8 / 2?");

            Console.WriteLine(questions);

            #endregion



        }
    }
}
