using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ConsoleAppTests")]

namespace ConsoleApp
{
    /// <summary>Result of comparing one guess with the secret number.</summary>
    internal enum GuessResult
    {
        TooLow,
        TooHigh,
        Correct
    }

    /// <summary>What we remember about one finished game.</summary>
    internal record GameResult(bool Won, int Attempts);

    internal static class Program
    {
        // Game settings: change them here and the whole program follows.
        private const int Min = 1;
        private const int Max = 1000;
        private const int MaxAttempts = 10;

        private static readonly Random rd = new();

        internal static void Main()
        {
            List<GameResult> results = [];

            while (true)
            {
                ShowMenu();
                int choice = ReadInt("Your choice: ", 0, 3);

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("Program termination");
                        return;
                    case 1:
                        int secret = GenerateRandomNumber(Min, Max);
                        results.Add(PlayGame(secret));
                        break;
                    case 2:
                        ShowStatistics(results);
                        break;
                    case 3:
                        ClearConsole();
                        break;
                }
            }
        }

        // ---------- Menu and input ----------

        internal static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== Menu ===");
            Console.WriteLine("0. Quit");
            Console.WriteLine("1. Start new game");
            Console.WriteLine("2. Show statistics");
            Console.WriteLine("3. Clear console");
        }

        internal static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    // End of input (Ctrl+Z / Ctrl+D or end of a piped file): stop instead of looping forever.
                    Console.WriteLine();
                    Console.WriteLine("Input closed. Program termination");
                    Environment.Exit(0);
                }

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Invalid value. Please enter an integer from {min} to {max}.");
            }
        }

        internal static void ClearConsole()
        {
            // Console.Clear() throws an exception when output is redirected (e.g. to a file).
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        // ---------- Game ----------

        internal static int GenerateRandomNumber(int min, int max)
        {
            return rd.Next(min, max + 1);
        }

        internal static GuessResult CheckGuess(int guess, int secret)
        {
            if (guess < secret)
            {
                return GuessResult.TooLow;
            }
            if (guess > secret)
            {
                return GuessResult.TooHigh;
            }
            return GuessResult.Correct;
        }

        internal static GameResult PlayGame(int secret)
        {
            ClearConsole();
            Console.WriteLine("Starting a new game...");
            Console.WriteLine($"I guessed a number between {Min} and {Max}. Try to guess it!");

            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                Console.WriteLine($"You have {MaxAttempts - attempt + 1} attempts left.");
                int guess = ReadInt("Enter your guess: ", Min, Max);

                switch (CheckGuess(guess, secret))
                {
                    case GuessResult.TooLow:
                        Console.WriteLine("Too low!");
                        break;
                    case GuessResult.TooHigh:
                        Console.WriteLine("Too high!");
                        break;
                    case GuessResult.Correct:
                        Console.WriteLine($"Congratulations! You guessed the number in {attempt} attempts.");
                        return new GameResult(true, attempt);
                }
            }

            Console.WriteLine($"Out of attempts! The number was {secret}.");
            return new GameResult(false, MaxAttempts);
        }

        // ---------- Statistics ----------

        internal static void ShowStatistics(List<GameResult> results)
        {
            Console.WriteLine("\n=== Statistics ===");

            if (results.Count == 0)
            {
                Console.WriteLine("No games played yet.");
                return;
            }

            int wins = CountWins(results);
            Console.WriteLine($"Games played: {results.Count}");
            Console.WriteLine($"Games won:    {wins}");

            if (wins > 0)
            {
                Console.WriteLine($"Average attempts to win: {AverageAttemptsToWin(results):F1}");
                Console.WriteLine($"Best game: {BestAttempts(results)} attempts");
            }
        }

        internal static int CountWins(List<GameResult> results) =>
            results.Count(r => r.Won);

        // Only won games count: a lost game is not "10 attempts to win".
        internal static double AverageAttemptsToWin(List<GameResult> results)
        {
            List<int> attempts = WinningAttempts(results);
            return attempts.Count == 0 ? 0 : attempts.Average();
        }

        internal static int BestAttempts(List<GameResult> results)
        {
            List<int> attempts = WinningAttempts(results);
            return attempts.Count == 0 ? 0 : attempts.Min();
        }

        private static List<int> WinningAttempts(List<GameResult> results) =>
            [.. results.Where(r => r.Won).Select(r => r.Attempts)];
    }
}