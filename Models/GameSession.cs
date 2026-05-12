using System;

namespace WordGuessGame.Models
{
    public class GameSession
    {
        public int SessionId { get; set; }
        public int UserId { get; set; }
        public int WordId { get; set; }
        public int AttemptsUsed { get; set; }
        public int Score { get; set; }
        public bool IsWon { get; set; }
        public DateTime GameDate { get; set; }
        public Difficulty DifficultyLevel { get; set; }
    }
}