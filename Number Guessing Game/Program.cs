
using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        int secretNumber = random.Next(1, 101);
        int guess = 0;
        int attempts = 0;

        Console.WriteLine("==================================");
        Console.WriteLine("       NUMBER GUESSING GAME");
        Console.WriteLine("==================================");
        Console.WriteLine();

        Console.WriteLine("I have selected a number from 1 to 100.");
        Console.WriteLine("Try to guess the number!");
        Console.WriteLine();

        while (guess != secretNumber)
        {
            Console.Write("Enter your guess: ");

            bool validInput = int.TryParse(
                Console.ReadLine(),
                out guess
            );

            if (!validInput)
            {
                Console.WriteLine("Please enter a valid number.");
                Console.WriteLine();
                continue;
            }

            if (guess < 1 || guess > 100)
            {
                Console.WriteLine("Please enter a number between 1 and 100.");
                Console.WriteLine();
                continue;
            }

            attempts++;

            if (guess < secretNumber)
            {
                Console.WriteLine("Too low! Try again.");
            }
            else if (guess > secretNumber)
            {
                Console.WriteLine("Too high! Try again.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Congratulations! You guessed correctly!");
                Console.WriteLine($"The number was {secretNumber}.");
                Console.WriteLine($"Total guesses: {attempts}");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
