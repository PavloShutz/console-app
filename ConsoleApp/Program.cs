using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleAppTests")]

namespace ConsoleApp
{
    internal static class Program
    {
        private readonly static Random rd = new();

        internal static void Main()
        {
            Console.WriteLine("Program startup");

            const int min = 1;
            const int max = 1000;

            bool isRunning = true;
            while (isRunning)
            {
                int randomNumber = GenerateRandomNumber(min, max);

                // Create a menu for the user to choose an action
                // available actions: start game, exit
                Console.WriteLine("\n=== Menu ===");
                Console.WriteLine("0. Quit");
                Console.WriteLine("1. Start new game");
                Console.WriteLine("2. Show statistics");
                Console.WriteLine("3. Clear console");

                int choice = ReadInt("Your choice: ", 0, 3);
                isRunning = choice switch
                {
                    0 => false,
                    1 => HandleNewGame(ref randomNumber),
                    2 => HandleShowStatistics(),
                    3 => HandleClearConsole(),
                    _ => true
                };
            }

            Console.WriteLine("Program termination");
        }

        internal static int GenerateRandomNumber(int min, int max)
        {
            return rd.Next(min, max + 1);
        }

        internal static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Invalid value. Please enter an integer from {min} to {max}.");
            }
        }

        internal static bool HandleNewGame(ref int randomNumber)
        {
            Console.Clear();
            Console.WriteLine("Starting a new game...");
            Console.WriteLine("I guessed a number between 1 and 1000. Try to guess it!");
            const int attempts = 10;
            int usedAttempts = 0;

            while (usedAttempts < attempts)
            {
                Console.WriteLine($"You have {attempts - usedAttempts} attempts left.");
                int guess = ReadInt("Enter your guess: ", 1, 1000);
                usedAttempts++;

                if (guess == randomNumber)
                {
                    Console.WriteLine("Congratulations! You guessed the number.");
                    break;
                }
                else if (guess < randomNumber)
                {
                    Console.WriteLine("Too low!");
                }
                else
                {
                    Console.WriteLine("Too high!");
                }
            }

            return true;
        }

        internal static bool HandleShowStatistics()
        {
            Console.WriteLine("Showing statistics...");
            return true;
        }

        internal static bool HandleClearConsole()
        {
            Console.Clear();
            return true;
        }

        internal static bool GuessNumber(int numberToGuess, int userGuess)
        {
            if (userGuess == numberToGuess)
            {
                Console.WriteLine("Congratulations! You guessed the number.");
                return true;
            }
            else if (userGuess < numberToGuess)
            {
                Console.WriteLine("Too low!");
                return false;
            }
            else
            {
                Console.WriteLine("Too high!");
                return false;
            }
        }
    }
}