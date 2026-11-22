// Exceeding Requirements:
// 1. Added a library of multiple scriptures (including both single-verse and multi-verse passages)
//    and the program randomly selects one each time it runs.
// 2. Implemented the stretch challenge in Scripture.HideRandomWords() so that it only selects
//    from words that are not already hidden, ensuring steady progress on every Enter press.

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Scripture> scriptureLibrary = new List<Scripture>
        {
            new Scripture(
                new Reference("Proverbs", 3, 5, 6),
                "Trust in the Lord with all thine heart and lean not unto thine own understanding. In all thy ways acknowledge him and he shall direct thy paths."
            ),
            new Scripture(
                new Reference("John", 3, 16),
                "For God so loved the world that he gave his only begotten Son that whosoever believeth in him should not perish but have everlasting life."
            ),
            new Scripture(
                new Reference("2 Nephi", 2, 25),
                "Adam fell that men might be and men are that they might have joy."
            ),
            new Scripture(
                new Reference("Alma", 37, 6, 7),
                "By small and simple things are great things brought to pass and small means in many instances doth confound the wise."
            )
        };

        Random random = new Random();
        Scripture scripture = scriptureLibrary[random.Next(scriptureLibrary.Count)];

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.Write("Press enter to continue or type 'quit' to finish: ");
            string userInput = Console.ReadLine();

            if (userInput != null && userInput.Trim().ToLower() == "quit")
            {
                break;
            }

            scripture.HideRandomWords(3);
        }
    }
}