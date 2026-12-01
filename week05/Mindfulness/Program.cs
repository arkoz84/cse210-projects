using System;

class Program
{
    static void Main(string[] args)
    {
        //Activity activity = new Activity("Breathing Activity","This activity will help you relax by breathing in and out slowly.");
        //activity.DisplayStartingMessage();
        //Console.WriteLine($"You selected {activity.GetDuration()} seconds.");

        //Console.WriteLine("Testing the countdown:");
        //activity.ShowCountDown(5);
        //activity.DisplayEndingMessage();

        //BreathingActivity activity = new BreathingActivity();
        //activity.Run();

        //Activity activity = new Activity("Spinner Test","Testing the waiting animation.");
        //Console.Write("Thinking... ");
        //activity.ShowSpinner(5);
        //Console.WriteLine("Finished!");

        //ReflectingActivity activity = new ReflectingActivity();
        //activity.Run();

        //ListingActivity activity = new ListingActivity();
        //activity.Run();

        while (true)
        {
            Console.Clear();
            
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            if (choice == null || choice == "4")
            {
                return;
            }

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();
            }
            else if (choice == "2")
            {
                ReflectingActivity activity = new ReflectingActivity();
                activity.Run();
            }
            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();
            }
            else
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
        
    }
}