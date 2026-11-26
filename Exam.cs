using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace OOPExam
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] QuestionList { get; set; }
        protected Answers[] StudentAnswers { get; set; }

        public Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            QuestionList = new Question[numberOfQuestions];
            StudentAnswers = new Answers[numberOfQuestions];
        }
        public abstract void ShowExam();
        public TimeSpan TakeExam()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.WriteLine($"Question {i + 1}: {QuestionList[i].Body}?");

                QuestionList[i].DisplayQuestion();

                int answerId;
                bool flag;

                do
                {
                    Console.WriteLine("Enter your answer ID:");
                    flag = int.TryParse(Console.ReadLine(), out answerId);
                } while (!flag || !(answerId >= 1 && answerId <= QuestionList[i].AnswerList.Length));

                StudentAnswers[i] = QuestionList[i].AnswerList[answerId - 1];
                Console.Clear();
            }

            stopwatch.Stop();

            return stopwatch.Elapsed;
        }
        protected int CalculateGrade()
        {
            int grade = 0;

            for (int i = 0; i < NumberOfQuestions; i++)
            {
                if (StudentAnswers[i].AnswerId == QuestionList[i].RightAnswer.AnswerId)
                {
                    grade += QuestionList[i].Mark;
                }
            }

            return grade;
        }
        protected int CalculateTotalMarks()
        {
            int total = 0;

            for (int i = 0; i < NumberOfQuestions; i++)
            {
                total += QuestionList[i].Mark;
            }

            return total;
        }
        protected void ShowResults()
        {
            for (int i = 0; i < NumberOfQuestions; i++)
            {

                Console.WriteLine($"Question {i + 1}: {QuestionList[i].Body}?");

                Console.WriteLine($"Your Answer => {StudentAnswers[i]}");

                Console.WriteLine($"Correct Answer => {QuestionList[i].RightAnswer}");
                Console.WriteLine();
            }
            Console.WriteLine($"Your Grade is {CalculateGrade()} from {CalculateTotalMarks()}");
        }

    }
}
