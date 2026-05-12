namespace WordGuessGame.Models
{
    public class Word{
        public int WordId { get; set; }
        public string WordText { get; set; } = string.Empty;
        public int DifficultyLevel { get; set; }
        public bool IsActive {get; set; }
    }
}