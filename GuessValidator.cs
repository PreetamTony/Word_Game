using System;
using System.Text.RegularExpressions;
using WordGuessGame.Interfaces;

namespace WordGuessGame{
    public class GuessValidator : IGuessValidator{
        public void Validate(string input){
            if(string.IsNullOrWhiteSpace(input)){
                throw new InvalidGuessException("Guess cannot be empty.");
            }
            if (input.Length != 5){
                throw new InvalidGuessException("Guess must be exactly 5 letters !");
            }
            if(!Regex.IsMatch(input, @"^[a-zA-Z]+$")){
                throw new InvalidGuessException("Guess must contain only letters !");
            }
        }
    }
}