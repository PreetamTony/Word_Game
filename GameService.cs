using System;
using System.Collections.Generic;
using WordGuessGame.Interfaces;
using WordGuessGame.Models;
using WordGuessGame.Database;

namespace WordGuessGame.Services
{
    public class GameService
    {
        private readonly IWordProvider _wordProvider;
        private readonly IGuessValidator _validator;
        private readonly IFeedbackGenerator _feedbackGenerator;
        private DatabaseManager _dbManager;
        private int _userId;
        private int _currentWordId;

        private readonly HashSet<string> _previousGuesses = new HashSet<string>();
        private readonly int _maxAttempts = 6;

        private string _targetWord;
        private Difficulty _difficulty;
        private Score _score = null!;

        public GameService(
            IWordProvider wordProvider,
            IGuessValidator validator,
            IFeedbackGenerator feedbackGenerator,
            Difficulty difficulty = Difficulty.Medium)
        {
            _wordProvider = wordProvider;
            _validator = validator;
            _feedbackGenerator = feedbackGenerator;
            _difficulty = difficulty;
            _dbManager = null!;
            _userId = 0;
            _currentWordId = 0;

            _targetWord = _wordProvider.GetRandomWord(_difficulty);
            
            // Get the word ID if using DatabaseWordProvider
            if (_wordProvider is DatabaseWordProvider dbWordProvider)
            {
                _currentWordId = dbWordProvider.GetCurrentWordId();
            }
        }

        public void SetUserContext(int userId, DatabaseManager dbManager)
        {
            _userId = userId;
            _dbManager = dbManager;
        }

        public Score StartGame()
        {
            Console.WriteLine($"Word Guess Game Started! (Difficulty: {_difficulty})");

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
                        _score = new Score(attempt, _difficulty, true, _targetWord);
                        Console.WriteLine(_score);
                        
                        // Save to database if context is available
                        if (_dbManager != null)
                        {
                            _dbManager.SaveGameSession(_userId, _currentWordId, attempt, _score.Points, true, _difficulty);
                        }
                        
                        return _score;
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
            _score = new Score(_maxAttempts, _difficulty, false, _targetWord);
            Console.WriteLine(_score);
            
            // Save to database if context is available
            if (_dbManager != null)
            {
                _dbManager.SaveGameSession(_userId, _currentWordId, _maxAttempts, 0, false, _difficulty);
            }
            
            return _score;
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