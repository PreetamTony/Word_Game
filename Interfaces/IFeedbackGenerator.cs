namespace WordGuessGame.Interfaces
{
    public interface IFeedbackGenerator
    {
        string GenerateFeedback(string guess, string target);
    }
}