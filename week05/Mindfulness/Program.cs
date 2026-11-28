// Exceeding Requirements:
// I added a tracking feature to count how many times each
// mindfulness activity has been completed. This allows users
// to keep track of their participation in the activities.


using System;

class Program
{
    static int breathingCount = 0;
    static int reflectionCount = 0;
    static int listingCount = 0;
    static void Main(string[] args)
    {

        string choice = "";

        while(choice != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflection activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                breathingCount++;
                activity.Run();
            }

            else if (choice == "2")
            {
                ReflectionActivity activity = new ReflectionActivity();
                reflectionCount++;
                activity.Run();

            }

            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                listingCount++;
                activity.Run();
            }
        }

        Console.WriteLine("Activity Statistics:");
        Console.WriteLine($"Breathing: {breathingCount}");
        Console.WriteLine($"Reflection: {reflectionCount}");
        Console.WriteLine($"Listing: {listingCount}");

        Console.WriteLine("Goodbye!");
    }
}