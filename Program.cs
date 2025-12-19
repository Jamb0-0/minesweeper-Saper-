using System;

namespace ConsoleMinesweeper
{
    public class Cell
    {
        public bool HasMine {  get; set; }
        public bool IsOpened { get; set; }
        public bool HasFlag { get; set; }
        public int NearbyMines { get; set; }

        public Cell()
        {
            HasMine = false;
            IsOpened = false;
            HasFlag = false;
            NearbyMines = 0;
        }

        public char GetDisplayChar(bool showMines = false)
        {
            if (HasFlag)
                return 'F';

            if (!IsOpened && !showMines)
                return '█';

            if (HasMine)
            {
                if (IsOpened)
                    return '*';  
                else if (showMines)
                    return 'M';  
                else
                    return '█'; 
            }

            if (!IsOpened)
                return '█';

            if (NearbyMines > 0)
                return NearbyMines.ToString()[0];

            return ' ';
        }

        public ConsoleColor GetDisplayColor(bool showMines = false)
        {
            if (HasFlag)
                return ConsoleColor.Green;

            if (!IsOpened && !showMines)
                return ConsoleColor.Gray;

            if (HasMine)
            {
                if (IsOpened)
                    return ConsoleColor.Red;    // Взорванная мина
                else if (showMines)
                    return ConsoleColor.DarkRed; // Скрытая мина в отладке
                else
                    return ConsoleColor.Gray;    // Скрытая мина
            }

            if (!IsOpened)
                return ConsoleColor.Gray;

            // Цвета для цифр
            return NearbyMines switch
            {
                1 => ConsoleColor.Blue,
                2 => ConsoleColor.Green,
                3 => ConsoleColor.Red,
                4 => ConsoleColor.DarkBlue,
                5 => ConsoleColor.DarkRed,
                6 => ConsoleColor.DarkCyan,
                7 => ConsoleColor.Black,
                8 => ConsoleColor.DarkGray,
                _ => ConsoleColor.White
            };
        }
    }

    public class MinesweeperGame
    {
        private Cell[,] field;
        private int width;
        private int height;
        private int totalMines;
        private bool gameOver;
        private bool gameWon;
        private bool firstMove;       
        private Random random;
        private bool debugMode = false;
        private DateTime gameStartTime;
        private TimeSpan gameTime;
        private bool timerRunning;
        private HighScoreManager highScoreManager;

        public MinesweeperGame(int width = 10, int height = 10, int totalMines = 15)
        {
            this.width = width;
            this.height = height;
            this.totalMines = Math.Min(totalMines, width * height - 1);
            this.gameOver = false;
            this.gameWon = false;
            this.firstMove = true;
            this.debugMode = false;
            this.timerRunning = false;
            this.gameTime = TimeSpan.Zero;
            this.random = new Random();
            this.highScoreManager = new HighScoreManager();

            InitializeField();
        }

        private void InitializeField()
        {
            field = new Cell[height, width];
            firstMove = true;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    field[y, x] = new Cell();
                }
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    field[y, x].NearbyMines = 0;
                }
            }
        }

        public static MinesweeperGame ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== САПЁР ===\n");
                Console.ResetColor();

                Console.WriteLine("Выберите уровень сложности:");
                Console.WriteLine("1. 🟢 Легкий (6x6, 5 мин)");
                Console.WriteLine("2. 🟡 Средний (8x8, 10 мин)");
                Console.WriteLine("3. 🔴 Сложный (12x12, 20 мин)");
                Console.WriteLine("4. ⚙️  Настройка (свой размер)");
                Console.WriteLine("5. 🏆 Таблица рекордов");
                Console.WriteLine("6. ❌ Выход");

                Console.Write("\nВыбор: ");
                var key = Console.ReadKey().Key;
                Console.WriteLine();

                switch (key)
                {
                    case ConsoleKey.D1:
                        return new MinesweeperGame(6, 6, 5);
                    case ConsoleKey.D2:
                        return new MinesweeperGame(8, 8, 10);
                    case ConsoleKey.D3:
                        return new MinesweeperGame(12, 12, 20);
                    case ConsoleKey.D4:
                        return ShowCustomGameMenu();
                    case ConsoleKey.D5:
                        ShowHighScoresMenu();
                        break;
                    case ConsoleKey.D6:
                        return null;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        Console.WriteLine("Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static MinesweeperGame ShowCustomGameMenu()
        {
            Console.Clear();
            Console.WriteLine("=== НАСТРОЙКА ИГРЫ ===\n");

            int width = ReadInt("Ширина поля (5-30): ", 5, 30);
            int height = ReadInt("Высота поля (5-30): ", 5, 30);
            int maxMines = width * height - 1;
            int mines = ReadInt($"Количество мин (1-{maxMines}): ", 1, maxMines);

            return new MinesweeperGame(width, height, mines);
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Ошибка! Введите число от {min} до {max}");
            }
        }

        private static void ShowHighScoresMenu()
        {
            var manager = new HighScoreManager();

            Console.Clear();
            Console.WriteLine("=== ТАБЛИЦЫ РЕКОРДОВ ===\n");
            Console.WriteLine("Выберите конфигурацию:");
            Console.WriteLine("1. Легкий (6x6, 5 мин)");
            Console.WriteLine("2. Средний (8x8, 10 мин)");
            Console.WriteLine("3. Сложный (12x12, 20 мин)");
            Console.WriteLine("4. Все конфигурации");

            Console.Write("\nВыбор: ");
            var key = Console.ReadKey().Key;
            Console.WriteLine();

            switch (key)
            {
                case ConsoleKey.D1:
                    manager.ShowHighScores(6, 6, 5);
                    break;
                case ConsoleKey.D2:
                    manager.ShowHighScores(8, 8, 10);
                    break;
                case ConsoleKey.D3:
                    manager.ShowHighScores(12, 12, 20);
                    break;
                case ConsoleKey.D4:
                    manager.ShowHighScores(6, 6, 5);
                    manager.ShowHighScores(8, 8, 10);
                    manager.ShowHighScores(12, 12, 20);
                    break;
            }
        }

        private void StartTimer()
        {
            gameStartTime = DateTime.Now;
            timerRunning = true;
        }

        private void StopTimer()
        {
            if (timerRunning)
            {
                gameTime = DateTime.Now - gameStartTime;
                timerRunning = false;
            }
        }

        private void UpdateTimer()
        {
            if (timerRunning)
            {
                gameTime = DateTime.Now - gameStartTime;
            }
        }

        private string GetTimeString()
        {
            return $"{(int)gameTime.TotalMinutes:00}:{gameTime.Seconds:00}";
        }

        private void SaveHighScore()
        {
            if (highScoreManager.IsHighScore(gameTime, width, height, totalMines))
            {
                Console.Clear();
                Console.WriteLine("🎉 НОВЫЙ РЕКОРД! 🎉\n");
                Console.WriteLine($"Ваше время: {GetTimeString()}");
                Console.Write("Введите ваше имя: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                    name = "Игрок";

                var entry = new HighScoreEntry(name.Trim(), gameTime, width, height, totalMines);
                highScoreManager.AddScore(entry);

                Console.WriteLine("\nРекорд сохранен!");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        public void DrawField()
        {
            Console.Clear();

            // Красивый заголовок
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║               С А П Ё Р              ║");
            Console.WriteLine("╚══════════════════════════════════════╝\n");
            Console.ResetColor();

            // Подсчитываем статистику
            int flagsCount = 0;
            int openedCells = 0;
            int safeCells = width * height - totalMines;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (field[y, x].HasFlag)
                        flagsCount++;
                    if (field[y, x].IsOpened && !field[y, x].HasMine)
                        openedCells++;
                }
            }

            // Обновляем время
            UpdateTimer();

            // Статистика
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("📊 СТАТИСТИКА:");
            Console.ResetColor();
            Console.WriteLine($"⏱️  Время: {GetTimeString()}");
            Console.WriteLine($"💣 Мин: {totalMines}  |  🏴 Флажков: {flagsCount}");
            Console.WriteLine($"📈 Прогресс: {openedCells}/{safeCells} клеток");
            Console.WriteLine();

            // Рисуем номера столбцов
            Console.Write("     ");
            for (int x = 0; x < width; x++)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($"{(x + 1):D2} ");
                Console.ResetColor();
            }
            Console.WriteLine();

            // Верхняя граница поля
            Console.Write("    ┌");
            for (int x = 0; x < width; x++)
            {
                Console.Write("───");
                if (x < width - 1) Console.Write("┬");
            }
            Console.WriteLine("┐");

            // Само поле с буквами строк
            for (int y = 0; y < height; y++)
            {
                // Буква строки
                char rowLetter = (char)('A' + y);
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($"  {rowLetter} │");
                Console.ResetColor();

                // Клетки строки
                for (int x = 0; x < width; x++)
                {
                    var cell = field[y, x];

                    // Выбираем цвет и символ
                    Console.ForegroundColor = cell.GetDisplayColor(debugMode);

                    char displayChar = cell.GetDisplayChar(debugMode);

                    // Для флажков используем специальный символ
                    if (cell.HasFlag)
                    {
                        Console.Write("🏴 ");
                    }
                    else if (cell.IsOpened && cell.HasMine)
                    {
                        Console.Write(" 💥");
                    }
                    else
                    {
                        Console.Write($" {displayChar} ");
                    }

                    Console.ResetColor();

                    // Вертикальные разделители
                    if (x < width - 1)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("│");
                        Console.ResetColor();
                    }
                }

                // Правая граница строки
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("│");
                Console.ResetColor();

                // Горизонтальные разделители (кроме последней строки)
                if (y < height - 1)
                {
                    Console.Write("    ├");
                    for (int x = 0; x < width; x++)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("───");
                        if (x < width - 1) Console.Write("┼");
                        Console.ResetColor();
                    }
                    Console.WriteLine("┤");
                }
            }

            // Нижняя граница поля
            Console.Write("    └");
            for (int x = 0; x < width; x++)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("───");
                if (x < width - 1) Console.Write("┴");
                Console.ResetColor();
            }
            Console.WriteLine("┘\n");

            // Индикатор режима отладки
            if (debugMode)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠️  РЕЖИМ ОТЛАДКИ: все мины видны (M)");
                Console.ResetColor();
            }

            // Состояние игры
            if (gameOver)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║       💥 ИГРА ОКОНЧЕНА! 💥          ║");
                Console.WriteLine("║      Вы наступили на мину!           ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
            }
            else if (gameWon)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║         🎉 ПОБЕДА! 🎉               ║");
                Console.WriteLine($"║     Время: {GetTimeString()}        ║");
                Console.WriteLine("║      Все мины обезврежены!           ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
            }

            // Разделитель
            Console.WriteLine("\n" + new string('═', 40));

            // Управление
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("🎮 УПРАВЛЕНИЕ:");
            Console.ResetColor();

            Console.WriteLine("┌──────────────────────────────────────┐");
            Console.WriteLine("│  Открыть клетку:    A1, B5, C10      │");
            Console.WriteLine("│  Флажок:           FA1, FB5, FC10    │");
            Console.WriteLine("│  Новая игра:       N                 │");
            Console.WriteLine("│  Рекорды:          H                 │");
            Console.WriteLine("│  Подсказка:        R                 │");
            Console.WriteLine("│  Отладка:          D                 │");
            Console.WriteLine("│  Выход:            Q                 │");
            Console.WriteLine("└──────────────────────────────────────┘");

            // Быстрые подсказки
            if (!gameOver && !gameWon && !firstMove)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"\n💡 Совет: {(flagsCount < totalMines ? $"Осталось {totalMines - flagsCount} мин" : "Все флажки расставлены")}");
                Console.ResetColor();
            }

            // Отступ для ввода команды
            Console.WriteLine("\n" + new string('─', 40));
            if (!gameOver && !gameWon)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Введите команду > ");
                Console.ResetColor();
            }
        }

        public void Run()
        {
            while (true)
            {
                DrawField();

                if (gameOver || gameWon)
                {
                    Console.Write("\nНажмите N для новой игры или Q для выхода: ");
                    var key = Console.ReadKey().Key;
                    if (key == ConsoleKey.N)
                    {
                        // Новая игра с теми же параметрами
                        gameOver = false;
                        gameWon = false;
                        InitializeField();
                        continue;
                    }
                    else if (key == ConsoleKey.Q)
                    {
                        break;
                    }
                    continue;
                }

                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine()?.ToUpper()?.Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                // Обработка специальных команд
                if (input == "Q")
                    break;
                if (input == "N")
                {
                    InitializeField();
                    continue;
                }
                if (input == "D")
                {
                    debugMode = !debugMode;
                    Console.WriteLine($"Режим отладки: {(debugMode ? "ВКЛ" : "ВЫКЛ")}");
                    Console.WriteLine("Нажмите Enter для продолжения...");
                    Console.ReadLine();
                    continue;
                }
                if (input == "H")
                {
                    highScoreManager.ShowHighScores(width, height, totalMines);
                    continue;
                }

                if (input == "R")
                {
                    // Подсказка (открывает случайную безопасную клетку)
                    GiveHint();
                    continue;
                }

                if (input.StartsWith("F") && input.Length >= 3)
                {
                    // Установка/снятие флажка
                    var (x, y, success) = ParseCoordinates(input.Substring(1));
                    if (success)
                    {
                        ToggleFlag(x, y);
                    }
                    else
                    {
                        Console.WriteLine("Неверные координаты! Формат: F[буква][цифра], например FA1");
                        Console.WriteLine("Нажмите Enter для продолжения...");
                        Console.ReadLine();
                    }
                }
                else
                {
                    // Открытие клетки
                    var (x, y, success) = ParseCoordinates(input);
                    if (success)
                    {
                        OpenCell(x, y);
                    }
                    else
                    {
                        if (input.StartsWith("F"))
                        {
                            Console.WriteLine("Неверный формат! Для флажка нужно: F[буква][цифра]");
                        }
                        else
                        {
                            Console.WriteLine("Неверные координаты! Формат: [буква][цифра], например A1");
                        }
                        Console.WriteLine("Нажмите Enter для продолжения...");
                        Console.ReadLine();
                    }
                }
            }

            Console.WriteLine("\nСпасибо за игру!");
        }

        private void GiveHint()
        {
            if (gameOver || gameWon || firstMove)
                return;

            // Ищем закрытую безопасную клетку
            var candidates = new List<(int x, int y)>();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var cell = field[y, x];
                    if (!cell.IsOpened && !cell.HasFlag && !cell.HasMine)
                    {
                        candidates.Add((x, y));
                    }
                }
            }

            if (candidates.Count > 0)
            {
                var hint = candidates[random.Next(candidates.Count)];
                Console.WriteLine($"💡 Подсказка: попробуйте клетку {GetCoordinateString(hint.x, hint.y)}");
                Console.WriteLine("Нажмите Enter для продолжения...");
                Console.ReadLine();

                // Мигание подсказанной клетки
                BlinkCell(hint.x, hint.y);
            }
            else
            {
                Console.WriteLine("Подсказки закончились!");
                Console.WriteLine("Нажмите Enter для продолжения...");
                Console.ReadLine();
            }
        }

        private void BlinkCell(int x, int y)
        {
            var originalColor = field[y, x].GetDisplayColor(debugMode);
            var originalChar = field[y, x].GetDisplayChar(debugMode);

            for (int i = 0; i < 3; i++)
            {
                Console.SetCursorPosition(4 + x * 4, 5 + y * 2);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(" ◈ ");
                Console.ResetColor();
                Thread.Sleep(200);

                Console.SetCursorPosition(4 + x * 4, 5 + y * 2);
                Console.ForegroundColor = originalColor;
                Console.Write($" {originalChar} ");
                Console.ResetColor();
                Thread.Sleep(200);
            }
        }

        private void ToggleFlag(int x, int y)
        {
            if (gameOver || gameWon)
                return;

            var cell = field[y, x];

            if (cell.IsOpened)
                return;

            cell.HasFlag = !cell.HasFlag;
        }

        private void PlaceMines(int safeX, int safeY)
        {
            int minesPlaced = 0;

            while (minesPlaced < totalMines)
            {
                int x = random.Next(width);
                int y = random.Next(height);

                if ((x == safeX && y == safeY) || field[y, x].HasMine)
                    continue;

                field[y, x].HasMine = true;
                minesPlaced++;
            }

            CalculateNearbyMines();
        }

        private void CalculateNearbyMines()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    field[y, x].NearbyMines = CountMinesAround(x, y);
                }
            }
        }

        private int CountMinesAround(int cellX, int cellY)
        {
            int count = 0;

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int x = cellX + dx;
                    int y = cellY + dy;

                    if (x >= 0 && x < width && y >= 0 && y < height)
                    {
                        if (field[y, x].HasMine)
                            count++;
                    }
                }
            }

            return count;
        }

        private void OpenCell(int x, int y)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
                return;

            var cell = field[y, x];

            if (cell.IsOpened || cell.HasFlag)
                return;

            if (firstMove)
            {
                ProcessFirstMove(x, y);
                return;
            }

            cell.IsOpened = true;

            if (cell.HasMine)
            {
                gameOver = true;
                StopTimer();
                RevealAllMines();
                return;
            }

            // Если клетка пустая - открываем соседние рекурсивно
            if (cell.NearbyMines == 0)
            {
                OpenEmptyArea(x, y);
            }

            CheckWinCondition();
        }

        private string GetCoordinateString(int x, int y)
        {
            char rowLetter = (char)('A' + y);
            return $"{rowLetter}{x + 1}";
        }

        private void CheckWinCondition()
        {
            bool allSafeCellsOpened = true;
            bool allMinesFlagged = true;
            int correctlyFlaggedMines = 0;
            int totalFlaggedCells = 0;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var cell = field[y, x];

                    if (!cell.HasMine && !cell.IsOpened)
                    {
                        allSafeCellsOpened = false;
                    }

                    if (cell.HasFlag)
                    {
                        totalFlaggedCells++;
                        if (cell.HasMine)
                        {
                            correctlyFlaggedMines++;
                        }
                        else
                        {
                            allMinesFlagged = false;
                        }
                    }
                    else if (cell.HasMine)
                    {
                        allMinesFlagged = false;
                    }
                }
            }

            if (allSafeCellsOpened || (allMinesFlagged && totalFlaggedCells == totalMines))
            {
                gameWon = true;
                StopTimer();
                MarkAllMines();
                SaveHighScore(); 
            }
        }

        private void MarkAllMines()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (field[y, x].HasMine)
                    {
                        field[y, x].HasFlag = true;
                    }
                }
            }
        }

        private void RevealAllMines()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var cell = field[y, x];

                    if (cell.HasMine)
                    {
                        cell.IsOpened = true;

                    }
                    else if (cell.HasFlag)
                    {
                        cell.HasFlag = false;
                        cell.IsOpened = true;
                    }
                }
            }
        }

        private (int x, int y, bool success) ParseCoordinates(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length < 2)
                return (0, 0, false);

            char rowChar = input[0];

            // Проверяем, что это буква от A до Z
            if (rowChar < 'A' || rowChar > 'Z')
                return (0, 0, false);

            int y = rowChar - 'A';

            // Пытаемся извлечь номер столбца (вся остальная часть строки может быть числом)
            string numberPart = input.Substring(1);
            if (!int.TryParse(numberPart, out int x))
                return (0, 0, false);

            // Преобразуем в 0-based индекс (пользователь вводит 1-based)
            x--;

            // Проверяем, что координаты в пределах поля
            if (x < 0 || x >= width || y < 0 || y >= height)
                return (0, 0, false);

            return (x, y, true);
        }

        private void ProcessFirstMove(int x, int y)
        {
            PlaceMines(x, y);
            firstMove = false;

            var cell = field[y, x];
            cell.IsOpened = true;

            OpenAreaAroundFirstMove(x, y);

            if (!timerRunning)
            {
                StartTimer();
            }
        }

        private void OpenAreaAroundFirstMove(int startX, int startY)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int x = startX + dx;
                    int y = startY + dy;

                    if (x >= 0 && x < width && y >= 0 && y < height)
                    {
                        var cell = field[y, x];
                        if (!cell.HasMine && !cell.HasFlag)
                        {
                            cell.IsOpened = true;

                            if (cell.NearbyMines == 0)
                            {
                                OpenEmptyArea(x, y);
                            }
                        }
                    }
                }
            }
        }

        private void OpenEmptyArea(int startX, int startY)
        {
            // Простейший алгоритм - всегда открывает область 3x3 для теста
            Console.WriteLine("\nOpenEmptyArea: открываем область 3x3");

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int x = startX + dx;
                    int y = startY + dy;

                    if (x >= 0 && x < width && y >= 0 && y < height)
                    {
                        var cell = field[y, x];
                        if (!cell.IsOpened && !cell.HasFlag && !cell.HasMine)
                        {
                            cell.IsOpened = true;
                            Console.WriteLine($"  Открыта {GetCoordinateString(x, y)} (мин вокруг: {cell.NearbyMines})");
                        }
                    }
                }
            }
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Сапёр";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                while (true)
                {
                    var game = MinesweeperGame.ShowMainMenu();

                    if (game == null)
                        break;

                    game.Run();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }

            Console.WriteLine("\nСпасибо за игру! До встречи!");
        }
    }
}
    