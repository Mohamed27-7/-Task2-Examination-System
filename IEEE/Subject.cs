using System;

namespace IEEE;

internal class Subject
{
    public Subject(int id, string name)
    {
        subID = id;
        subName = name;
    }
    public int subID { get; set; }
    public string subName { get; set; }

    public Exam subExam { get; set; }

    public bool ExamCreated = false;
    public void CreateExam(int type, int timeByMinute)
    {
        if (type == 1)
        {
            int tfnumber;
            bool v;
            do
            {
                Console.WriteLine("Enter True or False Questions number:");
                v = int.TryParse(Console.ReadLine(), out tfnumber);

                if (!v || tfnumber < 0)
                {
                    System.Console.WriteLine("Invalid Input!");
                }
            } while (!v || tfnumber < 0);


            int mcqnumber;
            bool v2;
            do
            {
                Console.WriteLine("Enter MCQ Questions number:");
                v2 = int.TryParse(Console.ReadLine(), out mcqnumber);

                if (!v2 || mcqnumber + tfnumber <= 0 || mcqnumber < 0)
                {
                    System.Console.WriteLine("Invalid Input");
                }
            } while (!v2 || mcqnumber + tfnumber <= 0 || mcqnumber < 0);

            int totalQuests = tfnumber + mcqnumber;


            subExam = new FinalExam(timeByMinute, totalQuests, this);
            if (tfnumber > 0)
            {
                subExam.SetTFQuestions(tfnumber);
            }
            if (mcqnumber > 0)
            {
                subExam.SetMCQQuestions(tfnumber);
            }

        }
        else if (type == 2)
        {
            int mcqnumber;
            bool v2;
            do
            {
                Console.WriteLine("Enter MCQ Questions number:");
                v2 = int.TryParse(Console.ReadLine(), out mcqnumber);

                if (!v2 || mcqnumber <= 0)
                {
                    System.Console.WriteLine("Invalid Input");
                }
            } while (!v2 || mcqnumber <= 0);

            subExam = new ParcticalExam(timeByMinute, mcqnumber, this);
            subExam.SetMCQQuestions(0);

        }

        ExamCreated = true;
        
    }

    public override string ToString()
    {
        return $"This is a {this.subName} subjcet and its ID: {this.subID}";
    }



}
