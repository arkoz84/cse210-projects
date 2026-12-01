using System;

public class GroundingActivity : Activity
{
    public GroundingActivity()
        : base(
            "Grounding Activity",
            "This activity will help you focus on your surroundings. Quietly notice what you can see, feel, and hear.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int remainingSeconds = GetDuration();

        if (remainingSeconds == 0)
        {
            return;
        }

        string[] prompts =
        {
            "Notice five things you can see.",
            "Notice four things you can feel.",
            "Notice three things you can hear.",
            "Notice two things you can smell.",
            "Notice one thing you appreciate right now."
        };

        int promptIndex = 0;

        while (remainingSeconds > 0)
        {
            Console.WriteLine();
            Console.WriteLine(prompts[promptIndex]);

            int thinkingSeconds = Math.Min(8, remainingSeconds);
            ShowSpinner(thinkingSeconds);
            remainingSeconds -= thinkingSeconds;

            promptIndex = (promptIndex + 1) % prompts.Length;
        }

        DisplayEndingMessage();
    }
}