using System;
using System.Collections.Generic;
using System.Linq;
using WordGuessGame.Interfaces;
using WordGuessGame.Models;

namespace WordGuessGame
{
    public class WordProvider : IWordProvider
    {
        private readonly Dictionary<Difficulty, List<string>> _wordLists = new()
        {
            {
                Difficulty.Easy, new List<string>
                {
                    "APPLE", "MANGO", "GRAPE", "TRAIN", "PLANT", "BRAIN",
                    "HOUSE", "WATER", "LIGHT", "MONEY", "HAPPY", "SMILE"
                }
            },
            {
                Difficulty.Medium, new List<string>
                {
                    "QUICK", "BRAVE", "DREAM", "FLASH", "GHOST", "MAGIC",
                    "POWER", "QUEST", "SHINE", "STORM", "SWORD", "TRUST"
                }
            },
            {
                Difficulty.Hard, new List<string>
                {
                    "BLAZE", "CRYPT", "DWARF", "FJORD", "GYPHY", "JAZZY",
                    "QUIZ", "VEXED", "WALTZ", "ZEBRA", "NYMPH", "CRWTH"
                }
            }
        };

        public string GetRandomWord(Difficulty difficulty = Difficulty.Medium)
        {
            Random random = new Random();
            var wordList = _wordLists[difficulty];
            int index = random.Next(wordList.Count);
            return wordList[index];
        }
    }
}