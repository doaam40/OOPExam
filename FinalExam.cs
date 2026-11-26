using System;
using System.Collections.Generic;
using System.Text;

namespace OOPExam
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {

        }
        public override void ShowExam()
        {
            Console.WriteLine("Final Exam");

            TimeSpan elapsedTime = TakeExam();

            Console.Clear();

            Console.WriteLine("Final Exam Results:");

            ShowResults();

            Console.WriteLine($"Time = {elapsedTime}");

            Console.WriteLine("Thank you");
        }

    }
}
