using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class SaveEntry
{
    public string Name { get; set; } = string.Empty;

    [JsonProperty("file")]
    public string FileName { get; set; } = string.Empty;

    public string UpdatedAt { get; set; } = string.Empty;
}

public class Position
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }
}

public class SaveData
{
    public string Character { get; set; } = string.Empty;
    public string Map { get; set; } = string.Empty;
    public Position Position { get; set; } = new Position();
    public int Health { get; set; }
    public List<string> Inventory { get; set; } = new List<string>();
}

public class Program
{
    private const string IndexPath = "index.json";
    private const string SavesDirectory = "saves";
    private const string BackupsDirectory = "backups";
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Directory.CreateDirectory(SavesDirectory);
        Directory.CreateDirectory(BackupsDirectory);

        List<SaveEntry>? entries = LoadIndex(IndexPath);
        if (entries == null)
        {
            Console.WriteLine("Работа завершена.");
            return;
        }

        bool running = true;
        while (running)
        {
            PrintMenu();
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowSaveList(entries);
                    break;

                case "2":
                    ViewSaveAction(entries);
                    break;

                case "3":
                    EditSaveAction(entries);
                    break;

                case "4":
                    CreateBackupAction(entries);
                    break;

                case "5":
                    RestoreBackupAction(entries);
                    break;

                case "6":
                    DeleteSaveAction(entries);
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Выход из менеджера сохранений.");
                    break;

                default:
                    Console.WriteLine("Неизвестный пункт меню. Выберите число от 1 до 7.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== Менеджер сохранений игры ===");
        Console.WriteLine("1. Показать список сохранений.");
        Console.WriteLine("2. Посмотреть данные сохранения.");
        Console.WriteLine("3. Изменить данные персонажа и записать их обратно.");
        Console.WriteLine("4. Создать резервную копию.");
        Console.WriteLine("5. Восстановить резервную копию.");
        Console.WriteLine("6. Удалить сохранение.");
        Console.WriteLine("7. Выйти.");
        Console.Write("Выберите действие: ");
    }

    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine($"Ошибка: файл индекса '{indexPath}' не найден.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(indexPath, Encoding.UTF8);
            List<SaveEntry>? entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            if (entries == null)
            {
                Console.WriteLine($"Ошибка: файл индекса '{indexPath}' пуст или имеет некорректную структуру.");
                return null;
            }

            return entries;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Ошибка чтения JSON в файле индекса '{indexPath}': {ex.Message}");
            return null;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка ввода-вывода при чтении '{indexPath}': {ex.Message}");
            return null;
        }
    }

    public static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("Ошибка: не указано имя файла сохранения.");
            return null;
        }

        string filePath = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Ошибка: файл сохранения '{filePath}' не найден.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(filePath, Encoding.UTF8);
            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);
            if (save == null)
            {
                Console.WriteLine($"Ошибка: файл сохранения '{filePath}' пуст или некорректен.");
                return null;
            }

            save.Position ??= new Position();
            save.Inventory ??= new List<string>();
            return save;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Ошибка JSON в файле сохранения '{filePath}': {ex.Message}");
            return null;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка при чтении файла сохранения '{filePath}': {ex.Message}");
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        if (entry == null || save == null)
        {
            Console.WriteLine("Нет данных для отображения.");
            return;
        }

        Console.WriteLine($"Сохранение: {entry.Name} (файл: {entry.FileName}, обновлено: {entry.UpdatedAt})");
        Console.WriteLine($"Персонаж: {save.Character}");
        Console.WriteLine($"Карта: {save.Map}");
        Position pos = save.Position ?? new Position();
        Console.WriteLine($"Координаты: X = {pos.X}, Y = {pos.Y}, Z = {pos.Z}");
        Console.WriteLine($"Здоровье: {save.Health}");

        if (save.Inventory == null || save.Inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь: пуст");
        }
        else
        {
            Console.WriteLine($"Инвентарь ({save.Inventory.Count}): {string.Join(", ", save.Inventory)}");
        }
    }

    public static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        if (entries == null || string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            SaveEntry current = entries[i];
            if (current != null &&
                string.Equals(current.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return current;
            }
        }

        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName) || save == null)
        {
            Console.WriteLine("Ошибка: невозможно сохранить данные — переданы некорректные параметры.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        string filePath = Path.Combine(savesDirectory, entry.FileName);

        try
        {
            string json = JsonConvert.SerializeObject(save, Formatting.Indented);
            File.WriteAllText(filePath, json, new UTF8Encoding(false));
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка при записи сохранения '{filePath}': {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Ошибка сериализации сохранения '{filePath}': {ex.Message}");
        }
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        if (entries == null)
        {
            return;
        }

        try
        {
            string json = JsonConvert.SerializeObject(entries, Formatting.Indented);
            File.WriteAllText(indexPath, json, new UTF8Encoding(false));
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка при сохранении индекса '{indexPath}': {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Ошибка сериализации индекса '{indexPath}': {ex.Message}");
        }
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("Ошибка: некорректная запись сохранения.");
            return;
        }

        string sourcePath = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(sourcePath))
        {
            Console.WriteLine($"Ошибка: исходный файл сохранения '{sourcePath}' не найден.");
            return;
        }

        try
        {
            Directory.CreateDirectory(backupsDirectory);
            string backupPath = Path.Combine(backupsDirectory, entry.FileName);
            File.Copy(sourcePath, backupPath, overwrite: true);
            Console.WriteLine($"Резервная копия создана: '{backupPath}'.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка при создании резервной копии: {ex.Message}");
        }
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("Ошибка: некорректная запись сохранения.");
            return;
        }

        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(backupPath))
        {
            Console.WriteLine($"Резервная копия для '{entry.Name}' ('{backupPath}') не найдена. Изменения не внесены.");
            return;
        }

        try
        {
            Directory.CreateDirectory(savesDirectory);
            string targetPath = Path.Combine(savesDirectory, entry.FileName);
            File.Copy(backupPath, targetPath, overwrite: true);
            Console.WriteLine($"Сохранение '{entry.Name}' восстановлено из резервной копии.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка при восстановлении резервной копии: {ex.Message}");
        }
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        if (entries == null || entry == null)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(entry.FileName))
        {
            string filePath = Path.Combine(savesDirectory, entry.FileName);
            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                    Console.WriteLine($"Файл '{filePath}' удалён.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Не удалось удалить файл '{filePath}': {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Предупреждение: файл сохранения '{filePath}' отсутствует на диске.");
            }
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
        Console.WriteLine($"Запись '{entry.Name}' удалена из индекса.");
    }

    private static void ShowSaveList(List<SaveEntry> entries)
    {
        if (entries.Count == 0)
        {
            Console.WriteLine("Список сохранений пуст.");
            return;
        }

        Console.WriteLine("Список сохранений:");
        for (int i = 0; i < entries.Count; i++)
        {
            SaveEntry item = entries[i];
            Console.WriteLine($"{i + 1}. {item.Name} | файл: {item.FileName} | обновлено: {item.UpdatedAt}");
        }
    }

    private static SaveEntry? PromptAndFindEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        string name = Console.ReadLine() ?? string.Empty;
        SaveEntry? entry = FindByName(entries, name);
        if (entry == null)
        {
            Console.WriteLine($"Сохранение с именем '{name}' не найдено.");
        }

        return entry;
    }

    private static void ViewSaveAction(List<SaveEntry> entries)
    {
        SaveEntry? entry = PromptAndFindEntry(entries);
        if (entry == null)
        {
            return;
        }

        SaveData? save = LoadSave(SavesDirectory, entry);
        if (save != null)
        {
            PrintSave(entry, save);
        }
    }

    private static void EditSaveAction(List<SaveEntry> entries)
    {
        SaveEntry? entry = PromptAndFindEntry(entries);
        if (entry == null)
        {
            return;
        }

        SaveData? save = LoadSave(SavesDirectory, entry);
        if (save == null)
        {
            return;
        }

        PrintSave(entry, save);
        Console.WriteLine("Оставьте поле пустым (Enter), чтобы не менять текущее значение.");

        Console.Write($"Новая карта [{save.Map}]: ");
        string? mapInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(mapInput))
        {
            save.Map = mapInput.Trim();
        }

        save.Position ??= new Position();
        save.Position.X = ReadOptionalDouble($"Координата X [{save.Position.X}]: ", save.Position.X);
        save.Position.Y = ReadOptionalDouble($"Координата Y [{save.Position.Y}]: ", save.Position.Y);
        save.Position.Z = ReadOptionalDouble($"Координата Z [{save.Position.Z}]: ", save.Position.Z);

        save.Health = ReadOptionalInt($"Здоровье [{save.Health}]: ", save.Health);

        Console.Write($"Предметы инвентаря через запятую [{string.Join(", ", save.Inventory)}]: ");
        string? invInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(invInput))
        {
            string[] parts = invInput.Split(',');
            var newInventory = new List<string>();
            for (int i = 0; i < parts.Length; i++)
            {
                string item = parts[i].Trim();
                if (item.Length > 0)
                {
                    newInventory.Add(item);
                }
            }
            save.Inventory = newInventory;
        }

        SaveGame(SavesDirectory, entry, save);
        entry.UpdatedAt = DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);
        SaveIndex(IndexPath, entries);
        Console.WriteLine("Сохранение и индекс успешно обновлены.");
    }

    private static void CreateBackupAction(List<SaveEntry> entries)
    {
        SaveEntry? entry = PromptAndFindEntry(entries);
        if (entry != null)
        {
            CreateBackup(SavesDirectory, BackupsDirectory, entry);
        }
    }

    private static void RestoreBackupAction(List<SaveEntry> entries)
    {
        SaveEntry? entry = PromptAndFindEntry(entries);
        if (entry != null)
        {
            RestoreBackup(SavesDirectory, BackupsDirectory, entry);
        }
    }

    private static void DeleteSaveAction(List<SaveEntry> entries)
    {
        SaveEntry? entry = PromptAndFindEntry(entries);
        if (entry != null)
        {
            DeleteSave(SavesDirectory, IndexPath, entries, entry);
        }
    }

    private static int ReadOptionalInt(string prompt, int currentValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return currentValue;
            }

            if (int.TryParse(input.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            {
                return parsed;
            }

            Console.WriteLine("Введите целое число или нажмите Enter, чтобы оставить прежнее значение.");
        }
    }

    private static double ReadOptionalDouble(string prompt, double currentValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return currentValue;
            }

            string normalized = input.Trim().Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
            {
                return parsed;
            }

            Console.WriteLine("Введите число или нажмите Enter, чтобы оставить прежнее значение.");
        }
    }
}