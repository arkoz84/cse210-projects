using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through "
            + "breathing in and out slowly. Clear your mind and focus "
            + "on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int remainingSeconds = GetDuration();

        while (remainingSeconds > 0)
        {
            Console.Write("Breathe in... ");
            int inhaleSeconds = Math.Min(4, remainingSeconds);
            ShowCountDown(inhaleSeconds);
            remainingSeconds -= inhaleSeconds;
            Console.WriteLine();

            if (remainingSeconds > 0)
            {
                Console.Write("Breathe out... ");
                int exhaleSeconds = Math.Min(6, remainingSeconds);
                ShowCountDown(exhaleSeconds);
                remainingSeconds -= exhaleSeconds;
                Console.WriteLine();
            }
        }

        DisplayEndingMessage();
    }
}