using System;
using System.Reflection.Metadata;

namespace GuessNumb
{
    class Program
    {

        static void Main(string[] args)
        {
            Random random = new Random();

            // Generate random integer between 1 and 100
            int randInt = random.Next(100);
            Console.WriteLine("Errate die zufällige Zahl!");

            bool guessed = false;

            // Loop until user guesses right
            while (!guessed)
            {
                int userNumb = userInput();

                if (userNumb == randInt)
                {
                    // Guess correct
                    Console.WriteLine("Zahl erraten!");
                    guessed = true;
                } else if (userNumb < randInt)
                {
                    // Guess too low
                    Console.WriteLine("Zahl ist zu klein!");
                } else
                {
                    // Guess too high
                    Console.WriteLine("Zahl ist zu groß!");
                }
            } 
        }
        
        // Method to get an int from user input
        static int userInput()
        {
            string userInput = "";
            bool validNumb = false;
            while (!validNumb)
            {
                // Read user input from consoles
                userInput = Console.ReadLine();

                // Check if empty or not a number
                if (string.IsNullOrWhiteSpace(userInput) || !int.TryParse(userInput, out int userInt))
                {
                    Console.WriteLine("Eingabe ungültig!");
                } else
                {
                    // End loop if input is valid
                    validNumb = true;
                }
            }

            // Return user input as int
            return int.Parse(userInput);
        }
    }
}
