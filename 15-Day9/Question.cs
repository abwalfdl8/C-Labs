using System;
using System.Collections.Generic;
using System.Text;

namespace _15_Day9
{
    internal class Question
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
}
