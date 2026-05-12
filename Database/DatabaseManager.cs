using System;
using System.Collections.Generic;
using Npgsql;
using WordGuessGame.Models;

namespace WordGuessGame.Database
{
    public class DatabaseManager
    {
        private readonly string _connectionString;

        public DatabaseManager(string connectionString)
        {
            _connectionString = connectionString;
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection error: {ex.Message}");
                return false;
            }
        }

        // User authentication
        public User AuthenticateUser(string username, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT user_id, username, password_hash, email, total_score, games_played, games_won, created_date FROM users WHERE username = @username";
                
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new User
                            {
                                UserId = Convert.ToInt32(reader["user_id"]),
                                Username = reader["username"].ToString() ?? string.Empty,
                                PasswordHash = reader["password_hash"].ToString() ?? string.Empty,
                                Email = reader["email"].ToString() ?? string.Empty,
                                TotalScore = Convert.ToInt32(reader["total_score"]),
                                GamesPlayed = Convert.ToInt32(reader["games_played"]),
                                GamesWon = Convert.ToInt32(reader["games_won"]),
                                CreatedDate = Convert.ToDateTime(reader["created_date"])
                            };
                            
                            // Verify password
                            if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                            {
                                return user;
                            }
                        }
                    }
                }
            }
            return null;
        }

        public bool RegisterUser(string username, string password, string email)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, password_hash, email) VALUES (@username, @password, @email)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(password));
                        cmd.Parameters.AddWithValue("@email", email ?? "");
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (NpgsqlException)
            {
                return false; 
            }
        }

        public Word GetRandomWord(Difficulty difficulty)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"SELECT word_id, word_text, difficulty_level FROM words 
                               WHERE difficulty_level = @difficulty AND is_active = true ORDER BY RANDOM() LIMIT 1";
                
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@difficulty", (int)difficulty);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Word
                            {
                                WordId = Convert.ToInt32(reader["word_id"]),
                                WordText = reader["word_text"].ToString() ?? string.Empty,
                                DifficultyLevel = Convert.ToInt32(reader["difficulty_level"])
                            };
                        }
                    }
                }
            }
            return null;
        }
        public List<Word> GetAllWords()
        {
            var words = new List<Word>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT word_id, word_text, difficulty_level FROM words WHERE is_active = true";
                
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            words.Add(new Word
                            {
                                WordId = Convert.ToInt32(reader["word_id"]),
                                WordText = reader["word_text"].ToString() ?? string.Empty,
                                DifficultyLevel = Convert.ToInt32(reader["difficulty_level"])
                            });
                        }
                    }
                }
            }
            return words;
        }

        public void SaveGameSession(int userId, int wordId, int attemptsUsed, int score, bool isWon, Difficulty difficulty)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = @"INSERT INTO game_sessions (user_id, word_id, difficulty_level, attempts_used, score, is_won) 
                        VALUES (@userId, @wordId, @difficulty, @attemptsUsed, @score, @isWon)";
                        
                        using (var cmd = new NpgsqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.Parameters.AddWithValue("@wordId", wordId);
                            cmd.Parameters.AddWithValue("@difficulty", (int)difficulty);
                            cmd.Parameters.AddWithValue("@attemptsUsed", attemptsUsed);
                            cmd.Parameters.AddWithValue("@score", score);
                            cmd.Parameters.AddWithValue("@isWon", isWon);
                            cmd.ExecuteNonQuery();
                        }

                        string updateQuery = @"UPDATE users SET games_played = games_played + 1,
                                            total_score = total_score + @score,games_won = games_won + @gamesWonIncrement WHERE user_id = @userId";
                        
                        using (var cmd = new NpgsqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.Parameters.AddWithValue("@score", score);
                            cmd.Parameters.AddWithValue("@gamesWonIncrement", isWon ? 1 : 0);
                            cmd.ExecuteNonQuery();
                        }
                        
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<GameSession> GetUserGameHistory(int userId, int limit = 10)
        {
            var history = new List<GameSession>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"SELECT session_id, attempts_used, score, is_won, game_date, difficulty_level 
                               FROM game_sessions WHERE user_id = @userId ORDER BY game_date DESC 
                               LIMIT @limit";
                
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@limit", limit);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            history.Add(new GameSession
                            {
                                SessionId = Convert.ToInt32(reader["session_id"]),
                                AttemptsUsed = Convert.ToInt32(reader["attempts_used"]),
                                Score = Convert.ToInt32(reader["score"]),
                                IsWon = Convert.ToBoolean(reader["is_won"]),
                                GameDate = Convert.ToDateTime(reader["game_date"]),
                                DifficultyLevel = (Difficulty)Convert.ToInt32(reader["difficulty_level"])
                            });
                        }
                    }
                }
            }
            return history;
        }

        public UserStats GetUserStats(int userId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"select total_score, games_played, games_won from users 
                               WHERE user_id = @userId";
                
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserStats
                            {
                                TotalScore = Convert.ToInt32(reader["total_score"]),
                                GamesPlayed = Convert.ToInt32(reader["games_played"]),
                                GamesWon = Convert.ToInt32(reader["games_won"])
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}