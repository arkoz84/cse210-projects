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

        // EXCEEDDING EXPECTATIONS: I am doing a menu for the user to select which activity they want to do. The menu will loop until the user selects the option to quit.
      
        while (true)
        {
            Console.Clear();
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+--------------------------------------+");
            Console.WriteLine("|           MINDFULNESS MENU           |");
            Console.WriteLine("+--------------------------------------+");
            Console.ResetColor();

            Console.WriteLine("|                                      |");
            Console.WriteLine("|  1. Breathing activity               |");
            Console.WriteLine("|  2. Reflecting activity              |");
            Console.WriteLine("|  3. Listing activity                 |");
            Console.WriteLine("|  4. Quit                             |");
            Console.WriteLine("|                                      |");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+--------------------------------------+");
            Console.ResetColor();

            Console.Write("Select an option (1-4): ");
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