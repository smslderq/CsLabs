using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

public class Program
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

    public static void Main(string[] args)
    {
        if (File.Exists("event_server.log"))
        {
            string[] lines = File.ReadAllLines("event_server.log");
            LogEntry[] entries = ParseLog(lines);
            Console.WriteLine(GetServerStatus(entries));
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        if (lines == null)
        {
            return Array.Empty<LogEntry>();
        }

        LogEntry[] entries = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            entries[i] = ParseLine(lines[i]);
        }

        return entries;
    }

    private static LogEntry ParseLine(string line)
    {
        int firstOpen = line.IndexOf('[');
        int firstClose = line.IndexOf(']', firstOpen);
        int secondOpen = line.IndexOf('[', firstClose);
        int secondClose = line.IndexOf(']', secondOpen);

        return new LogEntry
        {
            Timestamp = DateTime.ParseExact(
                line.Substring(0, 23),
                TimestampFormat,
                CultureInfo.InvariantCulture
            ),
            Level = line.Substring(firstOpen + 1, firstClose - firstOpen - 1),
            Category = line.Substring(secondOpen + 1, secondClose - secondOpen - 1),
            Message = line.Substring(secondClose + 2)
        };
    }

    private static LogEntry[] Filter(LogEntry[] entries, Func<LogEntry, bool> predicate)
    {
        if (entries == null)
        {
            return Array.Empty<LogEntry>();
        }

        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] != null && predicate(entries[i]))
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        return Filter(entries, entry => entry.Timestamp.Date == date.Date);
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        return Filter(entries, entry => entry.Level == level);
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        return Filter(entries, entry => entry.Category == category);
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return Array.Empty<LogEntry>();
        }

        return Filter(
            entries,
            entry => entry.Message != null &&
                     entry.Message.Contains(text, StringComparison.OrdinalIgnoreCase)
        );
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        if (entries == null)
        {
            return 0;
        }

        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] != null && entries[i].Level == level)
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        if (entries == null)
        {
            return "Сервер работает штатно";
        }

        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];
            if (entry == null)
            {
                continue;
            }

            if (entry.Level == "Fatal" && entry.Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (entry.Level == "Error")
            {
                hasError = true;
            }
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }

    public static void ExportFiltered(string path, LogEntry[] entries)
    {
        if (entries == null)
        {
            File.WriteAllLines(path, Array.Empty<string>());
            return;
        }

        string[] lines = new string[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry e = entries[i];
            lines[i] = $"{e.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture)} [{e.Level}][{e.Category}] {e.Message}";
        }

        File.WriteAllLines(path, lines);
    }
}