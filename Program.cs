using System;
using WordGuessGame.Interfaces;
using WordGuessGame.Services;

namespace WordGuessGame
{
    class Program
    {
        static void Main(string[] args)
        {
            bool playAgain;
            do{
                IWordProvider wordProvider = new WordProvider();
                IGuessValidator validator = new GuessValidator();
                IFeedbackGenerator feedback = new FeedbackGenerator();

                GameService game = new GameService(wordProvider, validator, feedback);
                game.StartGame();

                Console.Write("\nPlay again? (Y/N): ");
                playAgain = Console.ReadLine().ToUpper() == "Y";

            } while (playAgain);

            Console.WriteLine("Thanks for playing!");
        }
    }
}