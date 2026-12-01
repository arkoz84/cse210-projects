using System;

class Program
{
    static void Main(string[] args)
    {
        
        // EXCEEDDING EXPECTATIONS: I created a new activity and a counter

        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        int groundingCount = 0;

        while (true)
        {
            Console.Clear();
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+--------------------------------------+");
            Console.WriteLine("|           MINDFULNESS MENU           |");
            Console.WriteLine("+--------------------------------------+");
            Console.ResetColor();

            Console.WriteLine("|  1. Breathing activity               |");
            Console.WriteLine("|  2. Reflecting activity              |");
            Console.WriteLine("|  3. Listing activity                 |");
            Console.WriteLine("|  4. Grounding activity               |");
            Console.WriteLine("|  5. View activity log                |");
            Console.WriteLine("|  6. Quit                             |");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+--------------------------------------+");
            Console.ResetColor();

            Console.Write("Select an option (1-6): ");
            string choice = Console.ReadLine();

            if (choice == null || choice == "6")
            {
                return;
            }

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();
                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectingActivity activity = new ReflectingActivity();
                activity.Run();
                reflectingCount++;
            }
            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();
                listingCount++;
            }
            else if (choice == "4")
            {
                GroundingActivity activity = new GroundingActivity();
                activity.Run();
                groundingCount++;
            }
            else if (choice == "5")
            {
                Console.Clear();
                Console.WriteLine("Activity log for this session");
                Console.WriteLine();
                Console.WriteLine($"Breathing:  {breathingCount}");
                Console.WriteLine($"Reflecting: {reflectingCount}");
                Console.WriteLine($"Listing:    {listingCount}");
                Console.WriteLine($"Grounding:  {groundingCount}");

                int total = breathingCount + reflectingCount
                    + listingCount + groundingCount;

                Console.WriteLine();
                Console.WriteLine($"Total activities completed: {total}");
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Please select a number from 1 to 6.");
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
        
    }
}