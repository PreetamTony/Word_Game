using System;
using WordGuessGame.Database;
using WordGuessGame.Models;

namespace WordGuessGame.Services
{
    public class AuthService
    {
        private readonly DatabaseManager _dbManager;
        private User? _currentUser;

        public AuthService(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        public User? CurrentUser => _currentUser;
        public bool IsLoggedIn => _currentUser != null;

        public bool Login()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("     WORD GUESS GAME - LOGIN    ");
            Console.WriteLine("══════════════════════════════");
            Console.ResetColor();
            
            Console.Write("\nUsername: ");
            string? username = Console.ReadLine();
            
            Console.Write("Password: ");
            string? password = ReadPassword();
            
            if (username != null && password != null)
            {
                _currentUser = _dbManager.AuthenticateUser(username, password);
            }
            
            if (_currentUser != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Welcome back, {_currentUser.Username}!");
                var stats = _dbManager.GetUserStats(_currentUser.UserId);
                if (stats != null)
                {
                    Console.WriteLine($"  Total Score: {stats.TotalScore} | Games Won: {stats.GamesWon}/{stats.GamesPlayed} | Win Rate: {stats.WinRate:F1}%");
                }
                Console.ResetColor();
                System.Threading.Thread.Sleep(2000);
                return true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n✗ Invalid username or password!");
                Console.ResetColor();
                System.Threading.Thread.Sleep(1500);
                return false;
            }
        }

        public bool Register()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("   WORD GUESS GAME - REGISTER   ");
            Console.WriteLine("══════════════════════════════");
            Console.ResetColor();
            
            Console.Write("\nUsername: ");
            string? username = Console.ReadLine();
            
            Console.Write("Password: ");
            string? password = ReadPassword();
            
            Console.Write("Confirm Password: ");
            string? confirmPassword = ReadPassword();
            
            if (username == null || password == null || confirmPassword == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n✗ Invalid input!");
                Console.ResetColor();
                System.Threading.Thread.Sleep(1500);
                return false;
            }
            
            if (password != confirmPassword)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n✗ Passwords do not match!");
                Console.ResetColor();
                System.Threading.Thread.Sleep(1500);
                return false;
            }
            
            Console.Write("Email (optional): ");
            string? email = Console.ReadLine();
            
            if (_dbManager.RegisterUser(username, password, email ?? ""))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Registration successful! You can now login.");
                Console.ResetColor();
                System.Threading.Thread.Sleep(1500);
                return true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n✗ Registration failed! Username might already exist.");
                Console.ResetColor();
                System.Threading.Thread.Sleep(1500);
                return false;
            }
        }

        public void Logout()
        {
            _currentUser = null!;
        }

        private string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;
            
            do
            {
                key = Console.ReadKey(true);
                
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            
            Console.WriteLine();
            return password;
        }
    }
}