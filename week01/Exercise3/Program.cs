using System;

class Program
{
    static void Main()
    {
        // Variable to control if the user wants to play again
        string playAgain = "yes";

        while (playAgain == "yes")
        {
            // Create a random number generator
            Random randomGenerator = new Random();
            int magicNumber = randomGenerator.Next(1, 101); // Random number between 1–100

            int guess = -1;
            int guessCount = 0;

            Console.WriteLine("\nWelcome to the Guess My Number game!");
            Console.WriteLine("I'm thinking of a number between 1 and 100.\n");

            // Loop until the user guesses the correct number
            while (guess != magicNumber)
            {
                Console.Write("What is your guess? ");
                guess = int.Parse(Console.ReadLine());
                guessCount++;

                if (guess < magicNumber)
                {
                    Console.WriteLine("Higher\n");
                }
                else if (guess > magicNumber)
                {
                    Console.WriteLine("Lower\n");
                }
                else
                {
                    Console.WriteLine($"\nYou guessed it! The magic number was {magicNumber}.");
                    Console.WriteLine($"It took you {guessCount} guesses.\n");
                }
            }

            // Ask if the user wants to play again
            Console.Write("Do you want to play again (yes/no)? ");
            playAgain = Console.ReadLine().Trim().ToLower();
        }

        Console.WriteLine("\nThanks for playing Guess My Number! Goodbye!");
    }
}
