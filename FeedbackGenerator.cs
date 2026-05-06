using WordGuessGame.Interfaces;
namespace WordGuessGame{
    public class FeedbackGenerator : IFeedbackGenerator{
        public string GenerateFeedback(string guess, string target){
            char[] feedback = new char[5];
            bool[] used = new bool[5];
            for (int i=0; i<5; i++){
                if (guess[i] == target[i]){
                    feedback[i] = 'G';
                    used[i] = true;
                }
            }
            for (int i=0; i<5; i++){
                if (feedback[i]=='G') continue;
                for(int j=0; j<5; j++){
                    if(!used[j] && guess[i] == target[j]){
                        feedback[i] = 'Y';
                        used[j] = true;
                        break;
                    }
                }
                if (feedback[i] == '\0')
                feedback[i] = 'X';

            }
            return new string(feedback);
        }
    }

}