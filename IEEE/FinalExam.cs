using System;

namespace IEEE;

internal class FinalExam : Exam
{
    public FinalExam(int time, int numOfQuests, Subject sub) : base(time, numOfQuests, sub)
    {

    }

    public override void ShowExam()
    {
        Console.Clear();
        System.Console.WriteLine("Final Exam\n");
        System.Console.WriteLine($"Subject: {Sub.subName}    Time: {examTime} Minutes    Questions: {questions.Length}");
        for (int i = 0; i < questions.Length; i++)
        {
            System.Console.WriteLine($"Question {i + 1}:  ({questions[i].mark} Marks)");
            System.Console.WriteLine(questions[i].header);
            System.Console.WriteLine(questions[i].body);

            if (i < TFQuestionsNum)
            {
                System.Console.WriteLine("1 True    2 False");
            }
            else
            {
                foreach (var ans in questions[i].AnswerList)
                {
                    System.Console.WriteLine(ans.AnswerID + " " + ans.AnswerText);
                }
            }

            int id;
            bool v;

            if (i < TFQuestionsNum)
            {
                do
                {
                    Console.WriteLine("Enter Your Answer ID:");
                    v = int.TryParse(Console.ReadLine(), out id);

                    if(!v || id<1 || id > 2)
                    {
                        System.Console.WriteLine("Invalid ID\nValid IDs: 1 2");
                    }
                }while(!v || id<1 || id>2);
            }
            else{
                do
                {
                    Console.WriteLine("Enter Your Answer ID:");
                    v = int.TryParse(Console.ReadLine(), out id);

                    if(!v || id < 1 || id > 4)
                    {
                        System.Console.WriteLine("Invalid ID\nValid IDs: 1 2 3 4");
                    }

                } while (!v || id < 1 || id > 4);
            }    

            if (id == questions[i].rightAnswerid)
            {
                result += questions[i].mark;
            }
            System.Console.WriteLine("");
        }
        Console.Clear();
        System.Console.WriteLine($"Your Result is: {result}");
        result = 0;
    }



    public override string ToString()
    {
        return "This is a Final Exam";
    }
}
