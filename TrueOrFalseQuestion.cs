using System;
using System.Collections.Generic;
using System.Text;

namespace OOPExam
{
    internal class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string header, string body, int mark, Answers[] answer, Answers rightAnswer) : base(header, body, mark, answer, rightAnswer)
        {

        }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}:    Mark {Mark}");
            foreach (var answer in AnswerList)
            {
                Console.WriteLine($"{answer.AnswerId}- {answer.AnswerText}");
            }

        }
    }
}
