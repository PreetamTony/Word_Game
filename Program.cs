using System;
using System.Collections.Generic;
using WordGuessGame.Interfaces;
using WordGuessGame.Services;
using WordGuessGame.Models;
using WordGuessGame.Database;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace WordGuessGame
{
    class Program
    {
        private static DatabaseManager? _dbManager;
        private static AuthService? _authService;
        private static User? _currentUser;
        private static List<Score> _gameHistory = new List<Score>();

        static void Main(string[] args)
        {
            // Load configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            
            string? connectionString = configuration.GetConnectionString("PostgreSQL");
            if (connectionString == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Connection string not found in appsettings.json!");
                Console.ResetColor();
                return;
            }
            
            _dbManager = new DatabaseManager(connectionString);
            _authService = new AuthService(_dbManager!);
            
            // Test database connection
            if (_dbManager != null && !_dbManager.TestConnection())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Cannot connect to PostgreSQL database!");
                Console.WriteLine("Please check your connection string in appsettings.json");
                Console.WriteLine("Make sure PostgreSQL is running.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }
            
            bool isRunning = true;
            
            while (isRunning)
            {
                if (_authService != null && !_authService.IsLoggedIn)
                {
                    ShowLoginMenu();
                }
                else
                {
                    _currentUser = _authService.CurrentUser;
                    ShowMainMenu();
                }
            }
        }
        
        static void ShowLoginMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("WORD GUESS GAME");
            Console.WriteLine("═══════════════════════════════");
            Console.ResetColor();
            Console.WriteLine("\n1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("3. Exit");
            Console.Write("\nChoose an option: ");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    _authService.Login();
                    break;
                case "2":
                    _authService.Register();
                    break;
                case "3":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\nThanks for playing! Goodbye!");
                    Console.ResetColor();
                    Environment.Exit(0);
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid option!");
                    Console.ResetColor();
                    System.Threading.Thread.Sleep(1000);
                    break;
            }
        }
        
        static void ShowMainMenu()
        {
            bool inGameMenu = true;
            
            while (inGameMenu && _authService != null && _authService.IsLoggedIn)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"╔════════════════════════════════╗");
                Console.WriteLine($"║     WELCOME {_currentUser.Username.ToUpper()}        ║");
                Console.WriteLine($"╚════════════════════════════════╝");
                Console.ResetColor();
                
                // Display user stats from database
                if (_currentUser != null && _dbManager != null)
                {
                    var stats = _dbManager.GetUserStats(_currentUser.UserId);
                    if (stats != null)
                    {
                        Console.WriteLine($"\nStatistics:");
                        Console.WriteLine($"   Total Score: {stats.TotalScore}");
                        Console.WriteLine($"   Games Played: {stats.GamesPlayed}");
                        Console.WriteLine($"   Games Won: {stats.GamesWon}");
                        Console.WriteLine($"   Win Rate: {stats.WinRate:F1}%");
                    }
                }
                
                Console.WriteLine("\n1. Play Game");
                Console.WriteLine("2. View Game History");
                Console.WriteLine("3. Refresh Statistics");
                Console.WriteLine("4. Logout");
                Console.Write("\nChoose an option: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        PlayGame();
                        break;
                    case "2":
                        ShowGameHistory();
                        break;
                    case "3":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n✓ Statistics refreshed!");
                        Console.ResetColor();
                        System.Threading.Thread.Sleep(1000);
                        break;
                    case "4":
                        _authService.Logout();
                        inGameMenu = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option!");
                        Console.ResetColor();
                        System.Threading.Thread.Sleep(1000);
                        break;
                }
            }
        }
        
        static void PlayGame()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== WORD GUESS GAME ===");
            Console.WriteLine("1. Easy (Common words)");
            Console.WriteLine("2. Medium (Moderate words)");
            Console.WriteLine("3. Hard (Challenging words)");
            Console.Write("Select difficulty (1-3): ");
            
            Difficulty difficulty = GetDifficultySelection();
            
            // Use DatabaseWordProvider instead of the old WordProvider
            if (_dbManager != null)
            {
                IWordProvider wordProvider = new DatabaseWordProvider(_dbManager);
                IGuessValidator validator = new GuessValidator();
                IFeedbackGenerator feedback = new FeedbackGenerator();
                
                GameService game = new GameService(wordProvider, validator, feedback, difficulty);
                if (_currentUser != null)
                {
                    game.SetUserContext(_currentUser.UserId, _dbManager);
                }
                Score score = game.StartGame();
                
                _gameHistory.Add(score);
                DisplayGameStats();
            }
            
            Console.Write("\nPlay again? (Y/N): ");
            if (Console.ReadLine().ToUpper() != "Y")
            {
                return;
            }
        }
        
        static void ShowGameHistory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== GAME HISTORY ===");
            Console.ResetColor();
            
            var history = _currentUser != null && _dbManager != null 
                ? _dbManager.GetUserGameHistory(_currentUser.UserId) 
                : new List<GameSession>();
            
            if (history.Count == 0)
            {
                Console.WriteLine("\nNo game history found. Play some games first!");
            }
            else
            {
                Console.WriteLine("\n{0,-5} {1,-15} {2,-10} {3,-10} {4,-20} {5,-10}",
                    "ID", "Attempts", "Score", "Result", "Date", "Difficulty");
                Console.WriteLine(new string('-', 70));
                
                foreach (var session in history)
                {
                    string result = session.IsWon ? "WON" : "LOST";
                    string difficulty = session.DifficultyLevel.ToString();
                    ConsoleColor resultColor = session.IsWon ? ConsoleColor.Green : ConsoleColor.Red;
                    
                    Console.ForegroundColor = resultColor;
                    Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10} {4,-20} {5,-10}",
                        session.SessionId,
                        session.AttemptsUsed,
                        session.Score,
                        result,
                        session.GameDate.ToString("yyyy-MM-dd HH:mm"),
                        difficulty);
                    Console.ResetColor();
                }
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        
        static Difficulty GetDifficultySelection()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 3)
                {
                    return choice switch
                    {
                        1 => Difficulty.Easy,
                        2 => Difficulty.Medium,
                        3 => Difficulty.Hard,
                        _ => Difficulty.Medium
                    };
                }
                Console.Write("Invalid selection. Please enter 1-3: ");
            }
        }
        
        static void DisplayGameStats()
        {
            Console.WriteLine("\n=== CURRENT SESSION STATS ===");
            int gamesPlayed = _gameHistory.Count;
            int gamesWon = _gameHistory.Count(s => s.Won);
            int totalScore = _gameHistory.Where(s => s.Won).Sum(s => s.Points);
            double winRate = gamesPlayed > 0 ? (double)gamesWon / gamesPlayed * 100 : 0;
            
            Console.WriteLine($"Games Played: {gamesPlayed}");
            Console.WriteLine($"Games Won: {gamesWon}");
            Console.WriteLine($"Win Rate: {winRate:F1}%");
            Console.WriteLine($"Total Score: {totalScore}");
            Console.WriteLine($"Average Score: {(gamesWon > 0 ? totalScore / (double)gamesWon : 0):F1}");
        }
    }
}