using System;

public sealed class GamePlayer
{
    private const int MaxHealthLimit = 1000;

    private string _login;
    private int _level;
    private int _health;
    private bool _isOnline;

    public string Login => _login;
    public int Level => _level;
    public int Health => _health;
    public bool IsOnline => _isOnline;

    public GamePlayer(string login, int level = 1, int health = 100, bool isOnline = true)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин игрока не может быть пустым.", nameof(login));
        }

        _login = login.Trim();
        SetLevel(level);
        SetHealth(health);
        _isOnline = isOnline;
    }

    public static GamePlayer FromCsvLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            throw new FormatException("Пустая строка в файле players.csv.");
        }

        // Формат: login|level|health|isOnline
        string[] parts = line.Trim().Split('|');
        if (parts.Length != 4)
        {
            throw new FormatException($"Ожидалось 4 поля в формате login|level|health|isOnline, получено {parts.Length}.");
        }

        if (!int.TryParse(parts[1].Trim(), out int level))
        {
            throw new FormatException($"Некорректный уровень '{parts[1]}' для игрока '{parts[0]}'.");
        }

        if (!int.TryParse(parts[2].Trim(), out int health))
        {
            throw new FormatException($"Некорректное здоровье '{parts[2]}' для игрока '{parts[0]}'.");
        }

        if (!bool.TryParse(parts[3].Trim(), out bool isOnline))
        {
            throw new FormatException($"Некорректный статус isOnline '{parts[3]}' для игрока '{parts[0]}'.");
        }

        return new GamePlayer(parts[0], level, health, isOnline);
    }

    public void Connect() => _isOnline = true;

    public void Disconnect() => _isOnline = false;

    public void SetLevel(int newLevel)
    {
        if (newLevel < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(newLevel), "Уровень игрока не может быть меньше 1.");
        }

        _level = newLevel;
    }

    public void SetHealth(int newHealth)
    {
        if (newHealth < 0 || newHealth > MaxHealthLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(newHealth), $"Здоровье должно быть в диапазоне от 0 до {MaxHealthLimit}.");
        }

        _health = newHealth;
    }

    public string FormatDetails()
    {
        string status = _isOnline ? "В сети (online)" : "Не в сети (offline)";
        return $"Логин: {_login} | Уровень: {_level} | Здоровье: {_health}/{MaxHealthLimit} | Статус: {status}";
    }
}