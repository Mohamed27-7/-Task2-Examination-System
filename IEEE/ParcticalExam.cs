using System;

namespace IEEE;

internal class ParcticalExam : Exam
{
    public ParcticalExam(int time, int numOfQuests, Subject sub) : base(time, numOfQuests, sub)
    {

    }

    public override void ShowExam()
    {
        Console.Clear();
        System.Console.WriteLine("\nPractical Exam\n");

        base.ShowExam();

        Console.Clear();
        System.Console.WriteLine($"Your Result is: {result}");
        result = 0;
        
        System.Console.WriteLine("\nRight Answers:");
        for (int i = 0; i < questions.Length; i++)
        {
            System.Console.WriteLine($"Question {i + 1}: {questions[i].rightAnswerid} {questions[i].AnswerList[questions[i].rightAnswerid - 1].AnswerText}");
        }
    }
    public override string ToString()
    {
        return "This is a Parctical Exam";
    }
}
