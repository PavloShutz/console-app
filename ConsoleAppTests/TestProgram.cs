using ConsoleApp;

namespace ConsoleAppTests
{
    public class ProgramTests
    {
        private TextReader originalInput = null!;
        private TextWriter originalOutput = null!;

        [SetUp]
        public void SetUp()
        {
            originalInput = Console.In;
            originalOutput = Console.Out;
        }

        [TearDown]
        public void TearDown()
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        [TestCase(3, 5, GuessResult.TooLow)]
        [TestCase(7, 5, GuessResult.TooHigh)]
        [TestCase(5, 5, GuessResult.Correct)]
        public void CheckGuess_ReturnsExpectedResult(int guess, int secret, int expected)
        {
            Assert.That(Program.CheckGuess(guess, secret), Is.EqualTo((GuessResult)expected));
        }

        [Test]
        public void GenerateRandomNumber_ReturnsNumberWithinInclusiveBounds()
        {
            for (int i = 0; i < 100; i++)
            {
                int number = Program.GenerateRandomNumber(1, 3);
                Assert.That(number, Is.InRange(1, 3));
            }
        }

        [Test]
        public void ReadInt_SkipsInvalidAndOutOfRangeInput()
        {
            Console.SetIn(new StringReader("not a number\n9\n4\n"));
            var output = new StringWriter();
            Console.SetOut(output);

            int result = Program.ReadInt("Value: ", 1, 5);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Is.EqualTo(4));
                Assert.That(output.ToString(), Does.Contain("Invalid value."));
            }
            Assert.That(output.ToString(), Does.Contain("Value: "));
        }

        [Test]
        public void PlayGame_ReturnsWinOnCorrectGuess()
        {
            Console.SetIn(new StringReader("2\n7\n"));
            Console.SetOut(new StringWriter());

            GameResult result = Program.PlayGame(7);

            Assert.That(result, Is.EqualTo(new GameResult(true, 2)));
        }

        [Test]
        public void PlayGame_ReturnsLossAfterMaximumAttempts()
        {
            Console.SetIn(new StringReader("1\n1\n1\n1\n1\n1\n1\n1\n1\n1\n"));
            Console.SetOut(new StringWriter());

            GameResult result = Program.PlayGame(2);

            Assert.That(result, Is.EqualTo(new GameResult(false, 10)));
        }

        [Test]
        public void Statistics_UseOnlyWonGamesForAttemptMetrics()
        {
            var results = new List<GameResult>
            {
                new(true, 4),
                new(false, 10),
                new(true, 2)
            };

            Assert.Multiple(() =>
            {
                Assert.That(Program.CountWins(results), Is.EqualTo(2));
                Assert.That(Program.AverageAttemptsToWin(results), Is.EqualTo(3));
                Assert.That(Program.BestAttempts(results), Is.EqualTo(2));
            });
        }

        [Test]
        public void ShowStatistics_WhenNoGamesHaveBeenPlayed_ShowsEmptyMessage()
        {
            var output = new StringWriter();
            Console.SetOut(output);

            Program.ShowStatistics([]);

            Assert.That(output.ToString(), Does.Contain("No games played yet."));
        }

        [Test]
        public void ShowStatistics_ShowsGamesAndWinMetrics()
        {
            var output = new StringWriter();
            Console.SetOut(output);
            var results = new List<GameResult>
            {
                new(true, 4),
                new(false, 10),
                new(true, 2)
            };

            Program.ShowStatistics(results);
            string text = output.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(text, Does.Contain("Games played: 3"));
                Assert.That(text, Does.Contain("Games won:    2"));
                Assert.That(text, Does.Contain($"Average attempts to win: {3.0:F1}"));
                Assert.That(text, Does.Contain("Best game: 2 attempts"));
            });
        }
    }
}
