using System;

namespace WordGuessGame
{
    public class InvalidGuessException : Exception
    {
        public InvalidGuessException(string message) : base(message)
        {
        }
    }
}