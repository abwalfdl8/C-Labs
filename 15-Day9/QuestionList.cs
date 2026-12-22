using System;
using System.Collections.Generic;
using System.Text;

namespace _15_Day9
{
    internal class QuestionList : List<Question>
    {
        public void Add(string questionText)
        {

            Question question = new Question
            {
                ID = this.Count + 1,
                Text = questionText
            };

            File.AppendAllText("Questions.txt", $"{question.ID}. {question.Text}{Environment.NewLine}");
               
            base.Add(question);

        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            foreach (Question question in this)
            {
               sb.AppendLine($"{question.ID}. {question.Text}");
            }

            return sb.ToString();
        }
    }
}
