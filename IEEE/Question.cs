using System;
using System.Collections;
using System.Security.Cryptography;

namespace IEEE;

internal abstract class Question
{
    public Question(string Header, string Body, double Mark)
    {
        header = Header;
        body = Body;
        mark = Mark;
    }
    public string header { get; set; }
    public string body { get; set; }
    public double mark { get; set; }
    public int rightAnswerid { get; set; }

    public Answer[] AnswerList = new Answer[4];



    public override string ToString()
    {
        return $"This is a Question";
    }

};

