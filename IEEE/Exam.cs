using System;
using System.Dynamic;
using System.Runtime.InteropServices.Java;

namespace IEEE;

internal abstract class Exam
{
    public Question[] questions;
    public Exam(int time, int numOfQuests, Subject subject)
    {
        examTime = time;
        numberOfQuestions = numOfQuests;
        Sub = subject;
        questions = new Question[numberOfQuestions];
    }
    public int examTime { get; set; }
    public int numberOfQuestions { get; set; }
    public double result = 0;
    public Subject Sub { get; set; }
    public int TFQuestionsNum { get; set; }

    #region Set Questions

    public void SetTFQuestions(int TFQuestionsNumber)
    {
        TFQuestionsNum = TFQuestionsNumber;

        System.Console.WriteLine("\nEnter True or False Questions\n");
        System.Console.WriteLine("Default Answers: 1 True   2 False\n");

        for (int i = 0; i < TFQuestionsNumber; i++)
        {
            System.Console.WriteLine($"Enter Question {i + 1} Header:");
            string header = Console.ReadLine();

            System.Console.WriteLine($"Enter Question {i + 1} Body:");
            string body = Console.ReadLine();

            bool v;
            double mark;
            do
            {
                System.Console.WriteLine($"Enter Question {i + 1} Mark:");
                v = double.TryParse(Console.ReadLine(), out mark);
            } while (!v || mark <= 0);

            bool v2;
            int id;
            do
            {
                System.Console.WriteLine("Enter The Correct Answer ID:");
                v2 = int.TryParse(Console.ReadLine(), out id);

                if (!v2 || id < 1 || id > 2)
                {
                    System.Console.WriteLine("Invalid ID \nValid IDs: 1 2\n");
                }
            }
            while (!v2 || id < 1 || id > 2);

            questions[i] = new TFQuestion(header, body, mark, id);

            System.Console.WriteLine("\nQuestion Added!\n");

        }
    }




    public void SetMCQQuestions(int TFQuestionsNumber)
    {
        TFQuestionsNum = TFQuestionsNumber;

        Console.WriteLine("\nEnter MCQ Questions\n");

        string header;
        string body;
        for (int i = TFQuestionsNumber; i < numberOfQuestions; i++)
        {
            System.Console.WriteLine($"Enter Question {i + 1} Header:");
            header = Console.ReadLine();

            System.Console.WriteLine($"Enter Question {i + 1} Body:");
            body = Console.ReadLine();

            double mark;
            bool v;
            do
            {
                System.Console.WriteLine($"Enter Question {i + 1} Mark:");
                v = double.TryParse(Console.ReadLine(), out mark);

                if (!v || mark <= 0)
                {
                    System.Console.WriteLine("Invalid Mark\nEnter a Positive double number\n");
                }

            } while (!v || mark <= 0);

            questions[i] = new MCQQuestion(header, body, mark);

            for (int j = 0; j < 4; j++)
            {
                string text;
                do
                {
                    Console.WriteLine($"Enter Answer {j + 1} Text:");
                    text = Console.ReadLine();
                } while (text == null);
                questions[i].AnswerList[j] = new Answer(j + 1, text);
            }

            bool v2;
            int id2;
            do
            {
                System.Console.WriteLine("Enter The Correct Answer ID:");
                v2 = int.TryParse(Console.ReadLine(), out id2);

                if (!v2 || id2 < 1 || id2 > 4)
                {
                    System.Console.WriteLine("Invalid ID\nValid IDs: 1 2 3 4\n");
                }
            }
            while (!v2 || id2 < 1 || id2 > 4);
            questions[i].rightAnswerid = id2;


            System.Console.WriteLine("\nQuestion Added!\n");



        }
    }

    #endregion




    virtual public void ShowExam()
    {
        System.Console.WriteLine($"Subject: {Sub.subName}    Time: {examTime} Minutes    Questions: {questions.Length}");
        for (int i = 0; i < questions.Length; i++)
        {
            System.Console.WriteLine($"Question {i + 1}:  ({questions[i].mark} Marks)");
            System.Console.WriteLine(questions[i].header);
            System.Console.WriteLine(questions[i].body);

            foreach (var ans in questions[i].AnswerList)
            {
                System.Console.WriteLine(ans.AnswerID + " " + ans.AnswerText);
            }

            int id;
            bool v;
            do
            {
                Console.WriteLine("Enter Your Answer ID:");
                v = int.TryParse(Console.ReadLine(), out id);

                if (!v || id < 1 || id > 4)
                {
                    System.Console.WriteLine("Invalid ID\nValid IDs: 1 2 3 4\n");
                }
            } while (!v || id < 1 || id > 4);

            if (id == questions[i].rightAnswerid)
            {
                result += questions[i].mark;
            }
            System.Console.WriteLine("");
        }

    }

}