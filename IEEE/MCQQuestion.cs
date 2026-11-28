using System;

namespace IEEE;

internal class MCQQuestion : Question
{
    public MCQQuestion(string Header, string Body, double Mark)
     : base(Header, Body, Mark) { }

    public override string ToString()
    {
        return "This is a MCQ Question ";
    }
}
