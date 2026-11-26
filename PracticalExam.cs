using System;
using System.Collections.Generic;
using System.Text;

namespace OOPExam
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {

        }
        public override void ShowExam()
        {
            Console.WriteLine("Practical Exam");

            TimeSpan elapsedTime = TakeExam();

            Console.Clear();

            Console.WriteLine("Practical Exam Results:");

            ShowResults();

            Console.WriteLine($"Time = {elapsedTime}");

            Console.WriteLine("Thank you");
        }

    }
}
