using System;
using System.Collections.Generic;
using WordGuessGame.Interfaces;
using WordGuessGame.Services;
using WordGuessGame.Models;

namespace WordGuessGame
{
    class Program
    {
        private static List<Score> _gameHistory = new List<Score>();

        static void Main(string[] args)
        {
            bool playAgain;
            do{
                Console.WriteLine("=== WORD GUESS GAME ===");
                Console.WriteLine("1. Easy (Common words)");
                Console.WriteLine("2. Medium (Moderate words)");
                Console.WriteLine("3. Hard (Challenging words)");
                Console.Write("Select difficulty (1-3): ");

                Difficulty difficulty = GetDifficultySelection();
                
                IWordProvider wordProvider = new WordProvider();
                IGuessValidator validator = new GuessValidator();
                IFeedbackGenerator feedback = new FeedbackGenerator();

                GameService game = new GameService(wordProvider, validator, feedback, difficulty);
                Score score = game.StartGame();
                
                _gameHistory.Add(score);
                DisplayGameStats();

                Console.Write("\nPlay again? (Y/N): ");
                playAgain = Console.ReadLine().ToUpper() == "Y";

            } while (playAgain);

            Console.WriteLine("Thanks for playing!");
            DisplayFinalStats();
        }

        private static Difficulty GetDifficultySelection()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 3)
                {
                    return choice switch
                    {
                        1 => Difficulty.Easy,
                        2 => Difficulty.Medium,
                        3 => Difficulty.Hard,
                        _ => Difficulty.Medium
                    };
                }
                Console.Write("Invalid selection. Please enter 1-3: ");
            }
        }

        private static void DisplayGameStats()
        {
            Console.WriteLine("\n=== CURRENT SESSION STATS ===");
            int gamesPlayed = _gameHistory.Count;
            int gamesWon = _gameHistory.Count(s => s.Won);
            int totalScore = _gameHistory.Where(s => s.Won).Sum(s => s.Points);
            double winRate = gamesPlayed > 0 ? (double)gamesWon / gamesPlayed * 100 : 0;

            Console.WriteLine($"Games Played: {gamesPlayed}");
            Console.WriteLine($"Games Won: {gamesWon}");
            Console.WriteLine($"Win Rate: {winRate:F1}%");
            Console.WriteLine($"Total Score: {totalScore}");
            Console.WriteLine($"Average Score: {(gamesWon > 0 ? totalScore / (double)gamesWon : 0):F1}");
        }

        private static void DisplayFinalStats()
        {
            if (_gameHistory.Count > 0)
            {
                Console.WriteLine("\n=== FINAL SESSION SUMMARY ===");
                DisplayGameStats();
                
                Console.WriteLine("\nGame History:");
                for (int i = 0; i < _gameHistory.Count; i++)
                {
                    Console.WriteLine($"Game {i + 1}: {_gameHistory[i]}");
                }
            }
        }
    }
}