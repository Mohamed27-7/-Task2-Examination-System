using System;

namespace IEEE;

internal class Answer
{
    public Answer(int id, string text)
    {
        AnswerID = id;
        AnswerText = text;
    }
    public int AnswerID { get; set; }
    public string AnswerText { get; set; }

    public override string ToString()
    {
        return $"This is an Answer and its ID: {this.AnswerID}";
    }
}