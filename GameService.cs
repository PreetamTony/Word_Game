using System;
using System.Collections.Generic;
using WordGuessGame.Interfaces;

namespace WordGuessGame.Services
{
    public class GameService
    {
        private readonly IWordProvider _wordProvider;
        private readonly IGuessValidator _validator;
        private readonly IFeedbackGenerator _feedbackGenerator;

        private readonly HashSet<string> _previousGuesses = new HashSet<string>();
        private readonly int _maxAttempts = 6;

        private string _targetWord;

        public GameService(
            IWordProvider wordProvider,
            IGuessValidator validator,
            IFeedbackGenerator feedbackGenerator)
        {
            _wordProvider = wordProvider;
            _validator = validator;
            _feedbackGenerator = feedbackGenerator;

            _targetWord = _wordProvider.GetRandomWord();
        }

        public void StartGame()
        {
            Console.WriteLine("Word Guess Game Started!");

            for (int attempt = 1; attempt <= _maxAttempts; attempt++)
            {
                try
                {
                    Console.Write($"\nAttempt {attempt}: ");
                    string input = Console.ReadLine().ToUpper();

                    _validator.Validate(input);

                    if (_previousGuesses.Contains(input))
                        throw new InvalidGuessException("Duplicate guess!");

                    _previousGuesses.Add(input);

                    string feedback = _feedbackGenerator.GenerateFeedback(input, _targetWord);

                    DisplayFeedback(input, feedback);

                    if (input == _targetWord)
                    {
                        Console.WriteLine(GetComment(attempt));
                        Console.WriteLine("Correct Guess!");
                        return;
                    }
                }
                catch (InvalidGuessException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                    attempt--;
                }
            }

            Console.WriteLine($"Game Over! Word: {_targetWord}");
        }

        private void DisplayFeedback(string guess, string feedback)
        {
            for (int i = 0; i < 5; i++)
            {
                Console.ForegroundColor = feedback[i] switch
                {
                    'G' => ConsoleColor.Green,
                    'Y' => ConsoleColor.Yellow,
                    _ => ConsoleColor.Gray
                };

                Console.Write($"{guess[i]} ");
                Console.ResetColor();
            }

            Console.WriteLine();

            foreach (var c in feedback)
                Console.Write($"{c} ");
            Console.WriteLine();
        }

        private string GetComment(int attempt)
        {
            return attempt switch
            {
                1 => "Genius!",
                2 => "Excellent!",
                3 => "Great job!",
                4 => "Good work!",
                5 => "Nice try!",
                6 => "That was close!",
                _ => ""
            };
        }
    }
}