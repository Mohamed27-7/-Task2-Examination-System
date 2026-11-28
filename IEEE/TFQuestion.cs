using System;

namespace IEEE;

internal class TFQuestion : Question
{
    public TFQuestion(string Header, string Body, double Mark, int RightAnswerID)
     : base(Header, Body, Mark)
    {
        rightAnswerid = RightAnswerID;
    }



    public override string ToString()
    {
        return "This is a True and False Question ";
    }

}
