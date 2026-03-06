using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class Question
{
    public string questionText;
    public string[] answers;
    public int correctAnswerIndex;

    public Question(string text, string[] answersArray, int correctIndex)
    {
        questionText = text;
        answers = answersArray;
        correctAnswerIndex = correctIndex;
    }
}
