using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        GameServer server = new GameServer();
        string csvPath = Path.Combine(AppContext.BaseDirectory, "players.csv");

        try
        {
            if (File.Exists(csvPath))
            {
                server.LoadFromCsv(csvPath);
                Console.WriteLine($"Загружено игроков из players.csv: {server.Count}");
            }
            else
            {
                Console.WriteLine("Файл players.csv не найден в выходной папке — запуск с пустым сервером.");
            }
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Ошибка при загрузке players.csv: {ex.Message}");
        }

        Console.WriteLine();
        RunMenu(server);
    }

    private static void RunMenu(GameServer server)
    {
        while (true)
        {
            PrintMenu();
            Console.Write("Выберите команду: ");
            string? input = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (input)
                {
                    case "1":
                        ConnectPlayerMenu(server);
                        break;

                    case "2":
                        DisconnectPlayerMenu(server);
                        break;

                    case "3":
                        ShowAllPlayersMenu(server);
                        break;

                    case "4":
                        FindPlayerMenu(server);
                        break;

                    case "5":
                        ChangeStatsMenu(server);
                        break;

                    case "6":
                        ShowPlayerInfoMenu(server);
                        break;

                    case "7":
                        BenchmarkMenu(server);
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы.");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 7.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1 - Подключить игрока");
        Console.WriteLine("2 - Отключить игрока");
        Console.WriteLine("3 - Показать всех игроков");
        Console.WriteLine("4 - Найти игрока");
        Console.WriteLine("5 - Изменить характеристики");
        Console.WriteLine("6 - Показать информацию");
        Console.WriteLine("7 - Сравнить скорость поиска (List vs Dictionary)");
        Console.WriteLine("0 - Выход");
    }

    private static void ConnectPlayerMenu(GameServer server)
    {
        string login = ReadNonEmpty("Введите логин нового игрока: ");
        int level = ReadInt("Введите уровень (от 1): ");
        int health = ReadInt("Введите здоровье (0..1000): ");

        GamePlayer player = new GamePlayer(login, level, health, isOnline: true);
        server.ConnectPlayer(player);
        Console.WriteLine($"Игрок '{player.Login}' подключён.");
    }

    private static void DisconnectPlayerMenu(GameServer server)
    {
        string login = ReadNonEmpty("Введите логин игрока для отключения: ");
        server.DisconnectPlayer(login);
        Console.WriteLine($"Игрок '{login}' переведён в статус offline.");
    }

    private static void ShowAllPlayersMenu(GameServer server)
    {
        IReadOnlyList<GamePlayer> players = server.GetAllPlayers();
        if (players.Count == 0)
        {
            Console.WriteLine("Список игроков пуст.");
            return;
        }

        Console.WriteLine($"Всего игроков: {players.Count}");
        for (int i = 0; i < players.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {players[i].FormatDetails()}");
        }
    }

    private static void FindPlayerMenu(GameServer server)
    {
        string login = ReadNonEmpty("Введите логин для поиска: ");
        GamePlayer? found = server.FindByDictionary(login);
        if (found == null)
        {
            Console.WriteLine($"Игрок с логином '{login}' не найден.");
            return;
        }

        Console.WriteLine("Игрок найден:");
        Console.WriteLine(found.FormatDetails());
    }

    private static void ChangeStatsMenu(GameServer server)
    {
        string login = ReadNonEmpty("Введите логин игрока: ");
        int newLevel = ReadInt("Введите новый уровень (от 1): ");
        int newHealth = ReadInt("Введите новое здоровье (0..1000): ");

        server.UpdatePlayerStats(login, newLevel, newHealth);
        Console.WriteLine("Характеристики обновлены.");
    }

    private static void ShowPlayerInfoMenu(GameServer server)
    {
        string login = ReadNonEmpty("Введите логин игрока: ");
        GamePlayer? player = server.FindByDictionary(login);
        if (player == null)
        {
            Console.WriteLine($"Игрок с логином '{login}' не найден.");
            return;
        }

        Console.WriteLine(player.FormatDetails());
    }

    private static void BenchmarkMenu(GameServer server)
    {
        if (server.Count == 0)
        {
            Console.WriteLine("Нет игроков для замера скорости.");
            return;
        }

        string defaultLogin = server.GetAllPlayers()[server.Count - 1].Login;
        Console.Write($"Введите логин для поиска (Enter — использовать '{defaultLogin}'): ");
        string? rawLogin = Console.ReadLine()?.Trim();
        string targetLogin = string.IsNullOrEmpty(rawLogin) ? defaultLogin : rawLogin;

        int iterations = ReadInt("Сколько раз повторить поиск (например, 10000): ");
        server.BenchmarkSearch(targetLogin, iterations);
    }

    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }

            Console.WriteLine("Значение не может быть пустым.");
        }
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
}
