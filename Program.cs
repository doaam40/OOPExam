namespace OOPExam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int questionType;
            int examType;
            int time;
            int questionNumber;
            string body;
            int mark;
            int correctAnswerId;
            string startExam;
            bool flag;

            Subject subject = new Subject(1, "C# Programming");

            do
            {
                Console.WriteLine("Enter the type of exam (1 for Practical, 2 for Final):");
                flag = int.TryParse(Console.ReadLine(), out examType);
            } while (!flag || !(examType == 2 || examType == 1));
            do
            {
                Console.WriteLine("Please enter the time for the exam (30 to 180 minutes):");
                flag = int.TryParse(Console.ReadLine(), out time);
            } while (!flag || !(time >= 30 && time <= 180));
            do
            {
                Console.WriteLine("Please enter the number of questions:");
                flag = int.TryParse(Console.ReadLine(), out questionNumber);
            } while (!flag || questionNumber == 0);

            Console.Clear();
            Question[] Questions = new Question[questionNumber];
            Answers[] mcqAnswers = new Answers[4];
            Answers[] trueFalseAnswers = { new Answers(1, "True"), new Answers(2, "False") };

            if (examType == 1)
            {
                for (int i = 0; i < questionNumber; i++)
                {
                    if (questionNumber > 1)
                        Console.WriteLine($"Enter details for question {i + 1}:");

                    Console.WriteLine("Please enter the question body:");
                    body = Console.ReadLine();
                    do
                    {
                        Console.WriteLine("Please enter the question mark:");
                        flag = int.TryParse(Console.ReadLine(), out mark);
                    } while (!flag || mark == 0);
                    Console.WriteLine("Choices of Question:");
                    for (int j = 0; j < mcqAnswers.Length; j++)
                    {
                        Console.WriteLine($"Please enter choise number {j + 1}:");
                        Answers answer = new Answers((j + 1), Console.ReadLine());
                        mcqAnswers[j] = answer;
                    }
                    do
                    {
                        Console.WriteLine("Please enter the ID of the correct answer (1 to 4):");
                        flag = int.TryParse(Console.ReadLine(), out correctAnswerId);
                    } while (!flag || !(correctAnswerId >= 1 && correctAnswerId <= 4));

                    Question question = new MCQQuestion($"MCQ Question", body, mark, mcqAnswers, mcqAnswers[correctAnswerId - 1]);
                    Questions[i] = question;
                }
            }
            else if (examType == 2)
            {
                for (int i = 0; i < questionNumber; i++)
                {
                    if (questionNumber > 1)
                        Console.WriteLine($"Enter details for question {i + 1}:");

                    do
                    {
                        Console.WriteLine("Choose question type: 1 for MCQ, 2 for True/False:");
                        flag = int.TryParse(Console.ReadLine(), out questionType);
                    } while (!flag || !(questionType == 2 || questionType == 1));

                    Console.Clear();

                    if (questionType == 1)
                    {
                        Console.WriteLine("Please enter the question body:");
                        body = Console.ReadLine();
                        do
                        {
                            Console.WriteLine("Please enter the question mark:");
                            flag = int.TryParse(Console.ReadLine(), out mark);
                        } while (!flag || mark == 0);
                        Console.WriteLine("Choices of Question:");
                        for (int j = 0; j < mcqAnswers.Length; j++)
                        {
                            Console.WriteLine($"Please enter choise number {j + 1}:");
                            Answers answer = new Answers((j + 1), Console.ReadLine());
                            mcqAnswers[j] = answer;
                        }
                        do
                        {
                            Console.WriteLine("Please enter the ID of the correct answer (1 to 4):");
                            flag = int.TryParse(Console.ReadLine(), out correctAnswerId);
                        } while (!flag || !(correctAnswerId >= 1 && correctAnswerId <= 4));

                        Question question = new MCQQuestion($"MCQ Question", body, mark, mcqAnswers, mcqAnswers[correctAnswerId - 1]);
                        Questions[i] = question;
                    }
                    else
                    {
                        Console.WriteLine("Please enter the question body:");
                        body = Console.ReadLine();
                        do
                        {
                            Console.WriteLine("Please enter the question mark:");
                            flag = int.TryParse(Console.ReadLine(), out mark);
                        } while (!flag || mark == 0);

                        do
                        {
                            Console.WriteLine("Please enter the ID of the correct answer (1 for True, 2 for False):");
                            flag = int.TryParse(Console.ReadLine(), out correctAnswerId);
                        } while (!flag || !(correctAnswerId == 2 || correctAnswerId == 1));

                        Question question = new TrueOrFalseQuestion($"True | False Question", body, mark, trueFalseAnswers, trueFalseAnswers[correctAnswerId - 1]);
                        Questions[i] = question;
                    }
                    Console.Clear();
                }
            }

            subject.CreateExam(examType, time, Questions);
            do
            {
                Console.Clear();
                Console.WriteLine("Do You Want To Start Exam (Y | N)");
                startExam = Console.ReadLine().Trim().ToLower();
            } while (startExam != "y" && startExam != "n");

            if (startExam == "y")
                subject.Exam.ShowExam();
            else
                Console.WriteLine("Thank you");

        }
    }
}
