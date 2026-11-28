using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectionActivity():
    base("Reflection Activity",
    "This activity will help you reflect on times in your life when you have shown strenght and resilience.")
    {
        _prompts = new List<string>()
        {
            "Think of a time when you stood uo for someone.",
            "Thik of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something selfless. "
        };

        _questions = new List<string>()
        {
            "Why was this experience meaningful to you? ",
            "Have you ever done anything like this before? ",
            "How did you get started? ",
            "How did you feel when it was complete? ",
            "What did you learn abou yourself? "
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Random random = new Random();
        int promptIndex = random.Next(_prompts.Count);
        Console.WriteLine(_prompts[promptIndex]);

        ShowSpinner(3);
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while(DateTime.Now < endTime)
        {
            int questionIndex = random.Next(_questions.Count);
            Console.WriteLine(_questions[questionIndex]);

            ShowSpinner(5);
        }

        DisplayEndingMessage();
    }
}