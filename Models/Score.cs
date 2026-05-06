using WordGuessGame.Models;

namespace WordGuessGame.Models
{
    public class Score
    {
        public int Points { get; private set; }
        public Difficulty Difficulty { get; private set; }
        public int AttemptsUsed { get; private set; }
        public bool Won { get; private set; }
        public string Word { get; private set; }

        public Score(int attemptsUsed, Difficulty difficulty, bool won, string word)
        {
            AttemptsUsed = attemptsUsed;
            Difficulty = difficulty;
            Won = won;
            Word = word;
            CalculateScore();
        }

        private void CalculateScore()
        {
            if (!Won)
            {
                Points = 0;
                return;
            }

            // Base score based on attempts 
            int attemptScore = AttemptsUsed switch
            {
                1 => 1000,
                2 => 800,
                3 => 600,
                4 => 400,
                5 => 200,
                6 => 100,
                _ => 0
            };

            // Difficulty multiplier
            int difficultyMultiplier = Difficulty switch
            {
                Difficulty.Easy => 1,
                Difficulty.Medium => 2,
                Difficulty.Hard => 3,
                _ => 1
            };

            Points = attemptScore * difficultyMultiplier;
        }

        public override string ToString()
        {
            return Won ? $"Score: {Points} points (Difficulty: {Difficulty}, Attempts: {AttemptsUsed})"
                : $"Score: 0 points (Failed to guess '{Word}' on {Difficulty} difficulty)";
        }
    }
}
