using WordGuessGame.Models;

namespace WordGuessGame.Interfaces
{
    public interface IWordProvider
    {
        string GetRandomWord(Difficulty difficulty = Difficulty.Medium);
    }
}