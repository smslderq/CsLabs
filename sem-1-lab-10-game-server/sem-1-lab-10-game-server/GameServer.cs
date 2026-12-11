using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

public sealed class GameServer
{
    private readonly List<GamePlayer> _playersList = new List<GamePlayer>();
    private readonly Dictionary<string, GamePlayer> _playersByLogin =
        new Dictionary<string, GamePlayer>(StringComparer.OrdinalIgnoreCase);

    public int Count => _playersList.Count;

    public void LoadFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл игроков не найден: {filePath}", filePath);
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            GamePlayer player = GamePlayer.FromCsvLine(line);
            ConnectPlayer(player);
        }
    }

    public void ConnectPlayer(GamePlayer player)
    {
        if (player == null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        if (_playersByLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException($"Игрок с логином '{player.Login}' уже зарегистрирован на сервере.");
        }

        player.Connect();
        _playersList.Add(player);
        _playersByLogin[player.Login] = player;
    }

    public void DisconnectPlayer(string login)
    {
        GamePlayer player = FindByDictionary(login)
            ?? throw new KeyNotFoundException($"Игрок с логином '{login}' не найден.");

        player.Disconnect();
    }

    public IReadOnlyList<GamePlayer> GetAllPlayers() => _playersList;

    // Поиск через List — перебор элементов O(n)
    public GamePlayer? FindByList(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return null;
        }

        string target = login.Trim();
        for (int i = 0; i < _playersList.Count; i++)
        {
            if (string.Equals(_playersList[i].Login, target, StringComparison.OrdinalIgnoreCase))
            {
                return _playersList[i];
            }
        }

        return null;
    }

    // Поиск через Dictionary — прямой доступ по ключу O(1) в среднем
    public GamePlayer? FindByDictionary(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return null;
        }

        return _playersByLogin.TryGetValue(login.Trim(), out GamePlayer? player) ? player : null;
    }

    public void UpdatePlayerStats(string login, int newLevel, int newHealth)
    {
        GamePlayer player = FindByDictionary(login)
            ?? throw new KeyNotFoundException($"Игрок с логином '{login}' не найден.");

        player.SetLevel(newLevel);
        player.SetHealth(newHealth);
    }

    public void BenchmarkSearch(string login, int iterations = 10000)
    {
        if (iterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iterations), "Число повторений должно быть больше нуля.");
        }

        GamePlayer? listResult = null;
        var listStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            listResult = FindByList(login);
        }
        listStopwatch.Stop();

        GamePlayer? dictResult = null;
        var dictStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            dictResult = FindByDictionary(login);
        }
        dictStopwatch.Stop();

        Console.WriteLine($"Игроков в базе: {_playersList.Count} | Повторений поиска: {iterations} | Логин: '{login}'");
        Console.WriteLine($"Найдено в List: {(listResult != null ? "да" : "нет")} | Время List: {listStopwatch.Elapsed.TotalMilliseconds:F4} мс");
        Console.WriteLine($"Найдено в Dictionary: {(dictResult != null ? "да" : "нет")} | Время Dictionary: {dictStopwatch.Elapsed.TotalMilliseconds:F4} мс");
    }
}