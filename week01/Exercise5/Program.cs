using System;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Display the welcome message
        DisplayWelcome();

        // Step 2: Ask for the user's name and store it
        string userName = PromptUserName();

        // Step 3: Ask for the user's favorite number and store it
        int favoriteNumber = PromptUserNumber();

        // Step 4: Compute the square of the number
        int squaredNumber = SquareNumber(favoriteNumber);

        // Step 5: Display the final result
        DisplayResult(userName, squaredNumber);
    }

    // Function 1: Display a welcome message
    static void DisplayWelcome()
    {
        Console.WriteLine("Welcome to the program!");
    }

    // Function 2: Ask for and return the user's name
    static string PromptUserName()
    {
        Console.Write("Please enter your name: ");
        string name = Console.ReadLine();
        return name;
    }

    // Function 3: Ask for and return the user's favorite number
    static int PromptUserNumber()
    {
        Console.Write("Please enter your favorite number: ");
        int number = int.Parse(Console.ReadLine());
        return number;
    }

    // Function 4: Square the given number
    static int SquareNumber(int number)
    {
        int square = number * number;
        return square;
    }

    // Function 5: Display the user's name and squared number
    static void DisplayResult(string name, int square)
    {
        Console.WriteLine($"{name}, the square of your number is {square}");
    }
}
