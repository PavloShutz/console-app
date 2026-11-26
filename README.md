# ConsoleApp: Number Guessing Game

[![Tech stack](https://skillicons.dev/icons?i=cs,dotnet,git,github)](https://skillicons.dev)

A C# console game in which you guess a secret number from 1 to 1000. You have 10 attempts, and after each wrong guess the game tells you whether it was too low or too high.

- **Menu:** start a game, view statistics, clear the console or quit
- **Input checks:** non-integers and out-of-range values are rejected, and don't use up an attempt
- **Statistics:** games played and games won, plus the average and best number of attempts once you have a win. Lost games don't count toward the last two.
- **Tests:** an NUnit test project covers guess checking, number bounds, input handling, game results and statistics

Statistics are kept in memory only and reset when you exit.

## Installation

You need [Git](https://git-scm.com/) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/PavloShutz/console-app.git
cd console-app
dotnet restore ConsoleApp.slnx
dotnet build ConsoleApp.slnx
```

Restoring downloads the test project's NuGet packages. The game project itself has no package dependencies.

## Run Locally

Run these commands from the repository root.

Start the game:

```bash
dotnet run --project ConsoleApp
```

Run the tests:

```bash
dotnet test ConsoleApp.slnx
```

## Tech Stack

| Area | Technology |
|---|---|
| Language | C#, with nullable reference types and implicit usings enabled |
| Platform | .NET 10 (`net10.0`), console application |
| Testing | NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0 |
| Test tooling | NUnit.Analyzers 4.7.0, coverlet.collector 6.0.4 |
| Solution format | `.slnx` |

```text
console-app/
├── ConsoleApp/
│   ├── ConsoleApp.csproj
│   └── Program.cs          # menu, game logic and statistics
├── ConsoleAppTests/
│   ├── ConsoleAppTests.csproj
│   └── TestProgram.cs      # NUnit tests
├── ConsoleApp.slnx
└── README.md
```

## Usage/Examples

### Menu

```text
=== Menu ===
0. Quit
1. Start new game
2. Show statistics
3. Clear console
Your choice:
```

### Playing a game

Choose `1`. Starting a game clears the console, unless output is redirected. This example is illustrative and assumes the secret number is 625:

```text
Starting a new game...
I guessed a number between 1 and 1000. Try to guess it!
You have 10 attempts left.
Enter your guess: 500
Too low!
You have 9 attempts left.
Enter your guess: 750
Too high!
You have 8 attempts left.
Enter your guess: 625
Congratulations! You guessed the number in 3 attempts.
```

**Tip:** guess the middle of the remaining range each time. This always finds a number from 1 to 1000 within 10 attempts.

### Statistics

After that one game, choosing `2` shows the following. The decimal separator may differ with your regional settings.

```text
=== Statistics ===
Games played: 1
Games won:    1
Average attempts to win: 3.0
Best game: 3 attempts
```

### Changing the rules

To change the number range or attempt limit, edit these constants in `ConsoleApp/Program.cs`:

```csharp
private const int Min = 1;
private const int Max = 1000;
private const int MaxAttempts = 10;
```

Then rebuild the project. The loss test expects a 10-attempt limit and supplies exactly 10 guesses, so update it if you change `MaxAttempts`. Check the other `PlayGame` test if your new range or limit no longer allows its guesses of 2 and 7. The tip above applies to the default settings.

## Authors

- Pavlo Shutz: [github.com/PavloShutz](https://github.com/PavloShutz)
