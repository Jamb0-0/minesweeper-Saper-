// Создай новый файл HighScore.cs
using System;
using System.IO;
using System.Collections.Generic;

namespace ConsoleMinesweeper
{
    public class HighScoreEntry
    {
        public string PlayerName { get; set; }
        public TimeSpan Time { get; set; }
        public DateTime Date { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Mines { get; set; }

        public HighScoreEntry(string name, TimeSpan time, int width, int height, int mines)
        {
            PlayerName = name;
            Time = time;
            Date = DateTime.Now;
            Width = width;
            Height = height;
            Mines = mines;
        }

        public override string ToString()
        {
            return $"{PlayerName} - {Time.TotalSeconds:F1} сек. ({Date:dd.MM.yyyy})";
        }
    }

    public class HighScoreManager
    {
        private const string FileName = "highscores.txt";
        private List<HighScoreEntry> scores;

        public HighScoreManager()
        {
            scores = new List<HighScoreEntry>();
            LoadScores();
        }

        public void LoadScores()
        {
            if (!File.Exists(FileName))
                return;

            try
            {
                var lines = File.ReadAllLines(FileName);
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 6)
                    {
                        var entry = new HighScoreEntry(
                            parts[0],
                            TimeSpan.FromSeconds(double.Parse(parts[1])),
                            int.Parse(parts[2]),
                            int.Parse(parts[3]),
                            int.Parse(parts[4])
                        );
                        entry.Date = DateTime.Parse(parts[5]);
                        scores.Add(entry);
                    }
                }

                // Сортируем по времени (меньше - лучше)
                scores.Sort((a, b) => a.Time.CompareTo(b.Time));
            }
            catch
            {
                // Если файл поврежден, начнем заново
                scores.Clear();
            }
        }

        public void SaveScores()
        {
            try
            {
                var lines = new List<string>();
                foreach (var entry in scores)
                {
                    lines.Add($"{entry.PlayerName}|{entry.Time.TotalSeconds}|{entry.Width}|{entry.Height}|{entry.Mines}|{entry.Date:yyyy-MM-dd HH:mm:ss}");
                }
                File.WriteAllLines(FileName, lines);
            }
            catch
            {
                // Не удалось сохранить рекорды
            }
        }

        public bool IsHighScore(TimeSpan time, int width, int height, int mines)
        {
            // Если рекордов меньше 10, всегда сохраняем
            if (scores.Count < 10)
                return true;

            // Ищем худший результат для этой конфигурации
            var configScores = scores.FindAll(s =>
                s.Width == width && s.Height == height && s.Mines == mines);

            if (configScores.Count < 10)
                return true;

            // Сравниваем с худшим в топ-10
            var worstTime = configScores[configScores.Count - 1].Time;
            return time < worstTime;
        }

        public void AddScore(HighScoreEntry entry)
        {
            scores.Add(entry);
            // Сортируем и оставляем только топ-10 для каждой конфигурации
            scores.Sort((a, b) => a.Time.CompareTo(b.Time));

            // Группируем по конфигурациям и оставляем топ-10 в каждой
            var groupedScores = new List<HighScoreEntry>();
            var configs = new Dictionary<string, List<HighScoreEntry>>();

            foreach (var score in scores)
            {
                string key = $"{score.Width}x{score.Height}x{score.Mines}";
                if (!configs.ContainsKey(key))
                    configs[key] = new List<HighScoreEntry>();

                configs[key].Add(score);
            }

            // Берем топ-10 из каждой конфигурации
            scores.Clear();
            foreach (var config in configs)
            {
                scores.AddRange(config.Value.Take(10));
            }

            SaveScores();
        }

        public void ShowHighScores(int width, int height, int mines)
        {
            Console.Clear();
            Console.WriteLine("=== ТАБЛИЦА РЕКОРДОВ ===\n");
            Console.WriteLine($"Конфигурация: {width}x{height}, мин: {mines}\n");

            var configScores = scores.FindAll(s =>
                s.Width == width && s.Height == height && s.Mines == mines);

            if (configScores.Count == 0)
            {
                Console.WriteLine("Рекордов пока нет!");
            }
            else
            {
                for (int i = 0; i < Math.Min(configScores.Count, 10); i++)
                {
                    var score = configScores[i];
                    Console.ForegroundColor = i switch
                    {
                        0 => ConsoleColor.Yellow,
                        1 => ConsoleColor.Gray,
                        2 => ConsoleColor.DarkYellow,
                        _ => ConsoleColor.DarkGray
                    };

                    Console.WriteLine($"{i + 1}. {score}");
                }
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}