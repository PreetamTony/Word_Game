using System;
using System.Collections.Generic;
using WordGuessGame.Interfaces;

namespace WordGuessGame
{
    public class WordProvider : IWordProvider
    {
        private List<string> words = new List<string>
        {
            "APPLE", "MANGO", "GRAPE", "TRAIN", "PLANT", "BRAIN"
        };

        public string GetRandomWord()
        {
            Random random = new Random();
            int index = random.Next(words.Count);
            return words[index];
        }
    }
}