using System;
using System.Collections.Generic;
using WordGuessGame.Database;
using WordGuessGame.Interfaces;
using WordGuessGame.Models;

namespace WordGuessGame.Services
{
    public class DatabaseWordProvider : IWordProvider
    {
        private readonly DatabaseManager _dbManager;
        private Word? _currentWord;
        
        public DatabaseWordProvider(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }
        
        public string GetRandomWord(Difficulty difficulty = Difficulty.Medium)
        {
            _currentWord = _dbManager.GetRandomWord(difficulty);
            if (_currentWord != null)
            {
                return _currentWord.WordText;
            }
            return GetFallbackWord(difficulty);
        }
        
        public int GetCurrentWordId()
        {
            return _currentWord?.WordId ?? 0;
        }
        
        private string GetFallbackWord(Difficulty difficulty)
        {
            var fallbackWords = new Dictionary<Difficulty, string[]>
            {
                { Difficulty.Easy, new[] { "cat", "dog", "sun", "car", "book" } },
                { Difficulty.Medium, new[] { "computer", "elephant", "mountain", "beautiful", "happiness" } },
                { Difficulty.Hard, new[] { "quintessential", "phenomenon", "mnemonic", "serendipity", "ephemeral" } }
            };
            
            var words = fallbackWords[difficulty];
            var random = new Random();
            return words[random.Next(words.Length)];
        }
    }
}