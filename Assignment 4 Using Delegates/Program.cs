using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_4_Using_Delegates
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an array containing words of different lengths
            string[] words =
            {
                "sky", "forest", "wood", "cloud", "falcon",
                "owl", "ocean", "water", "bow", "tiny", "arc"
            };

            // Create a Func delegate
            // Func<string, bool> means:
            // Input = string
            // Output = bool (true or false)
            //
            // Lambda expression checks if a word
            // has exactly 3 characters
            Func<string, bool> HasThreeCharacters = str => str.Length == 3;

            // Create an IEnumerable variable
            // Store only words that satisfy the delegate condition
            IEnumerable<string> threeLetterWords = words.Where(HasThreeCharacters);

            // Display heading
            Console.WriteLine("Words with exactly three characters:");

            // Loop through filtered words
            // and display each word
            foreach (string word in threeLetterWords)
            {
                Console.WriteLine(word);
            }

            // Keeps console window open until user presses Enter
            Console.ReadLine();
        }
    }
}