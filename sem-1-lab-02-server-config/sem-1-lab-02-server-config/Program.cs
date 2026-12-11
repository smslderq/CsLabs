using System;
using System.Globalization;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        CultureInfo culture = CultureInfo.InvariantCulture;

        Console.WriteLine("--- Автопроверка настроек игрового сервера ---");

        Console.Write("Лимит игроков на сервере: ");
        int maxPlayers = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Выделено ОЗУ (ГБ): ");
        double ramGb = double.Parse((Console.ReadLine() ?? "0").Replace(',', '.'), culture);

        Console.Write("Отображать сервер в общем списке? (true/false): ");
        bool isPublic = bool.Parse(Console.ReadLine() ?? "false");

        Console.Write("Требовать пароль для входа? (true/false): ");
        bool hasPassword = bool.Parse(Console.ReadLine() ?? "false");

        string verdict = CheckConfiguration(maxPlayers, ramGb, isPublic, hasPassword);

        Console.WriteLine("\nИтог проверки: " + verdict);
        Console.ReadLine();
    }

    public static string CheckConfiguration(int maxPlayers, double ramGb, bool isPublic, bool hasPassword)
    {
        string? blockingReason = FindBlockingIssue(maxPlayers, ramGb);
        if (blockingReason != null)
        {
            return blockingReason;
        }

        string? warningReason = FindWarningIssue(maxPlayers, ramGb, isPublic, hasPassword);
        if (warningReason != null)
        {
            return warningReason;
        }

        return "Сервер готов к запуску.";
    }

    private static string? FindBlockingIssue(int maxPlayers, double ramGb)
    {
        if (maxPlayers <= 0)
        {
            return "Запуск невозможен: количество игроков должно быть больше нуля.";
        }

        if (ramGb < 2.0)
        {
            return "Запуск невозможен: серверу недостаточно оперативной памяти.";
        }

        return null;
    }

    private static string? FindWarningIssue(int maxPlayers, double ramGb, bool isPublic, bool hasPassword)
    {
        if (isPublic && hasPassword)
        {
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
        }

        double recommendedRamGb = maxPlayers / 25.0;
        if (ramGb < recommendedRamGb)
        {
            return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";
        }

        return null;
    }
}