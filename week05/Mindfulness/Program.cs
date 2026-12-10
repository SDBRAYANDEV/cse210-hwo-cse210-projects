using System;
using System.IO;

// Exceeding Requirements:
// 1. Prevented duplicate random prompts and reflection questions from being selected
//    until all available items in the list have been used at least once during the session.
// 2. Added session activity tracking that counts how many times each activity is completed
//    and total mindfulness seconds, saving and loading the log automatically to "mindfulness_log.txt"
//    with a menu option to view progress statistics.

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        int totalSeconds = 0;
        string logFile = "mindfulness_log.txt";

        if (File.Exists(logFile))
        {
            string[] lines = File.ReadAllLines(logFile);
            if (lines.Length >= 4)
            {
                breathingCount = int.Parse(lines[0]);
                reflectingCount = int.Parse(lines[1]);
                listingCount = int.Parse(lines[2]);
                totalSeconds = int.Parse(lines[3]);
            }
        }

        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();

        string choice = "";
        while (choice != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                breathingActivity.Run();
                breathingCount++;
                totalSeconds += breathingActivity.GetDuration();
                SaveLog(logFile, breathingCount, reflectingCount, listingCount, totalSeconds);
            }
            else if (choice == "2")
            {
                reflectingActivity.Run();
                reflectingCount++;
                totalSeconds += reflectingActivity.GetDuration();
                SaveLog(logFile, breathingCount, reflectingCount, listingCount, totalSeconds);
            }
            else if (choice == "3")
            {
                listingActivity.Run();
                listingCount++;
                totalSeconds += listingActivity.GetDuration();
                SaveLog(logFile, breathingCount, reflectingCount, listingCount, totalSeconds);
            }
            else if (choice == "4")
            {
                Console.Clear();
                Console.WriteLine("=== Mindfulness Session Log ===");
                Console.WriteLine($"Breathing Activities Completed:  {breathingCount}");
                Console.WriteLine($"Reflecting Activities Completed: {reflectingCount}");
                Console.WriteLine($"Listing Activities Completed:    {listingCount}");
                Console.WriteLine($"Total Mindfulness Time:          {totalSeconds} seconds");
                Console.WriteLine();
                Console.Write("Press enter to return to the menu...");
                Console.ReadLine();
            }
        }
    }

    static void SaveLog(string fileName, int breathing, int reflecting, int listing, int seconds)
    {
        string[] lines =
        {
            breathing.ToString(),
            reflecting.ToString(),
            listing.ToString(),
            seconds.ToString()
        };
        File.WriteAllLines(fileName, lines);
    }
}