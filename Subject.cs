using System;
using System.Collections.Generic;
using System.Text;

namespace OOPExam
{
    internal class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Exam Exam { get; set; }
        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public void CreateExam(int examType, int time, Question[] questions)
        {
            if (examType == 1)
            {
                Exam = new PracticalExam(time, questions.Length);
            }
            else if (examType == 2)
            {
                Exam = new FinalExam(time, questions.Length);
            }

            Exam.QuestionList = questions;

        }
    }
}
