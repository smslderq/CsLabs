using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "map.txt");
            Map map = File.Exists(filePath)
                ? Map.LoadFromFile(filePath)
                : CreateDefaultMap();

            Player player = PlacePlayerOnFirstWalkable(map);
            RunMenu(map, ref player);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.WriteLine("Нажмите Enter для выхода.");
            Console.ReadLine();
        }
    }

    private static void RunMenu(Map map, ref Player player)
    {
        while (true)
        {
            PrintMenu();
            Console.Write("Выберите команду: ");
            string? input = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    ShowMap(map, player);
                    break;

                case "2":
                    ChangeCellCommand(map, player);
                    break;

                case "3":
                    MovePlayerCommand(map, ref player);
                    break;

                case "4":
                    map.SaveState();
                    Console.WriteLine("Снимок карты сохранён.");
                    break;

                case "5":
                    RestoreSnapshotCommand(map, player);
                    break;

                case "0":
                    Console.WriteLine("Выход из программы.");
                    return;

                default:
                    Console.WriteLine("Неизвестная команда. Введите число от 0 до 5.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1 - Показать карту");
        Console.WriteLine("2 - Изменить клетку");
        Console.WriteLine("3 - Переместить игрока");
        Console.WriteLine("4 - Создать снимок карты");
        Console.WriteLine("5 - Восстановить снимок");
        Console.WriteLine("0 - Выход");
    }

    private static void ShowMap(Map map, Player player)
    {
        Console.WriteLine($"Размер карты: {map.Width}x{map.Height} | Позиция игрока: {player.Position}");
        Console.WriteLine(map.Render(player));
    }

    private static void ChangeCellCommand(Map map, Player player)
    {
        Position pos = ReadPosition($"Введите координаты X и Y (0..{map.Width - 1} и 0..{map.Height - 1}):");
        if (!map.IsInside(pos))
        {
            Console.WriteLine("Координаты вне границ карты.");
            return;
        }

        Console.Write("Введите символ клетки (# - стена, . - земля, W - вода): ");
        string? rawSymbol = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(rawSymbol) || rawSymbol.Length != 1)
        {
            Console.WriteLine("Нужно ввести ровно один символ.");
            return;
        }

        char symbol = char.ToUpperInvariant(rawSymbol[0]) == 'W' ? Cell.Water : rawSymbol[0];
        if (symbol == Cell.PlayerSymbol)
        {
            Console.WriteLine("Для размещения/перемещения игрока используйте команду 3.");
            return;
        }

        if (!Cell.IsValidSymbol(symbol))
        {
            Console.WriteLine("Недопустимый символ. Разрешены: #, ., W.");
            return;
        }

        map.SetCell(pos, new Cell(symbol));
        Console.WriteLine($"Клетка {pos} изменена на '{symbol}'.");
        ShowMap(map, player);
    }

    private static void MovePlayerCommand(Map map, ref Player player)
    {
        Console.WriteLine("Направление: W/up (вверх), S/down (вниз), A/left (влево), D/right (вправо)");
        Console.Write("Введите направление: ");
        string? dir = Console.ReadLine()?.Trim().ToLowerInvariant();

        int dx = 0;
        int dy = 0;

        switch (dir)
        {
            case "w":
            case "up":
                dy = -1;
                break;
            case "s":
            case "down":
                dy = 1;
                break;
            case "a":
            case "left":
                dx = -1;
                break;
            case "d":
            case "right":
                dx = 1;
                break;
            default:
                Console.WriteLine("Неизвестное направление.");
                return;
        }

        Position target = player.Position.Offset(dx, dy);
        if (!map.IsInside(target))
        {
            Console.WriteLine($"Нельзя переместиться в {target}: выход за пределы карты.");
            return;
        }

        Cell targetCell = map.GetCell(target);
        if (!targetCell.IsWalkable)
        {
            Console.WriteLine($"Нельзя переместиться в {target}: клетка '{targetCell.Symbol}' непроходима.");
            return;
        }

        MovePlayer(ref player, target);
        Console.WriteLine($"Игрок перемещён в {player.Position}.");
        ShowMap(map, player);
    }

    private static void RestoreSnapshotCommand(Map map, Player player)
    {
        if (!map.HasSavedState)
        {
            Console.WriteLine("Снимок ещё не создан. Сначала выберите команду 4.");
            return;
        }

        map.RestoreState();
        Console.WriteLine("Состояние карты восстановлено из снимка.");
        ShowMap(map, player);
    }

    private static Position ReadPosition(string prompt)
    {
        Console.WriteLine(prompt);
        int x = ReadInt("X: ");
        int y = ReadInt("Y: ");
        return new Position(x, y);
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? raw = Console.ReadLine()?.Trim();
            if (int.TryParse(raw, out int value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    private static Map CreateDefaultMap()
    {
        Map map = new Map(8, 5, Cell.Ground);
        for (int x = 0; x < map.Width; x++)
        {
            map.SetCell(new Position(x, 0), new Cell(Cell.Wall));
            map.SetCell(new Position(x, map.Height - 1), new Cell(Cell.Wall));
        }

        return map;
    }

    private static Player PlacePlayerOnFirstWalkable(Map map)
    {
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                Position pos = new Position(x, y);
                if (map.GetCell(pos).Symbol == Cell.PlayerSymbol)
                {
                    map.SetCell(pos, new Cell(Cell.Ground));
                    return new Player(pos);
                }
            }
        }

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                Position pos = new Position(x, y);
                if (map.GetCell(pos).IsWalkable)
                {
                    return new Player(pos);
                }
            }
        }

        throw new InvalidOperationException("На карте нет проходимой клетки для игрока.");
    }

    private static void MovePlayer(ref Player player, Position newPosition)
    {
        player.MoveTo(newPosition);
    }
}