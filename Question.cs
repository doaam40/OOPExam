using System;
using System.Collections.Generic;
using System.Text;

namespace OOPExam
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answers[] AnswerList { get; set; }
        public Answers RightAnswer { get; set; }

        public Question(string header, string body, int mark, Answers[] answer, Answers rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answer;
            RightAnswer = rightAnswer;
        }

        public abstract void DisplayQuestion();
    }
}
