using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    public ReflectingActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times when you "
            + "have shown strength and resilience. Think about what "
            + "you learned and how it can help you in other situations.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        if (GetDuration() == 0)
        {
            return;
        }

        int promptIndex = Random.Shared.Next(_prompts.Count);

        Console.WriteLine("Consider this experience:");
        Console.WriteLine(_prompts[promptIndex]);
        Console.WriteLine();
        Console.Write("When you have an experience in mind, press Enter.");

        if (Console.ReadLine() == null)
        {
            return;
        }

        int remainingSeconds = GetDuration();

        while (remainingSeconds > 0)
        {
            int questionIndex = Random.Shared.Next(_questions.Count);
            Console.WriteLine();
            Console.WriteLine(_questions[questionIndex]);

            int thinkingSeconds = Math.Min(8, remainingSeconds);
            ShowSpinner(thinkingSeconds);
            remainingSeconds -= thinkingSeconds;
        }

        DisplayEndingMessage();
    }
}