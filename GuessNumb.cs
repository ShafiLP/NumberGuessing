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

            while (!guessed)
            {
                int userNumb = userInput();

                if (userNumb == randInt)
                {
                    Console.WriteLine("Zahl erraten!");
                    guessed = true;
                } else if (userNumb < randInt)
                {
                    Console.WriteLine("Zahl ist zu klein!");
                } else
                {
                    Console.WriteLine("Zahl ist zu groß!");
                }
            } 
        }
        static int userInput()
        {
            string userInput = "";
            bool validNumb = false;
            while (!validNumb)
            {
                userInput = Console.ReadLine();

                // Check if empty or not a number
                if (string.IsNullOrWhiteSpace(userInput) || !int.TryParse(userInput, out int userInt))
                {
                    Console.WriteLine("Eingabe ungültig!");
                } else
                {
                    validNumb = true;
                }
            }

            return int.Parse(userInput);
        }
    }
}