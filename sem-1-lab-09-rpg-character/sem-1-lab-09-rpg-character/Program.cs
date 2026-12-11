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
            string filePath = Path.Combine(AppContext.BaseDirectory, "character.txt");
            RpgCharacter character = LoadCharacter(filePath);
            RunMenu(character);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Ошибка инициализации: {ex.Message}");
            Console.WriteLine("Нажмите Enter для выхода.");
            Console.ReadLine();
        }
    }

    private static RpgCharacter LoadCharacter(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new RpgCharacter("Ариадна", "Воин", 100, 1, 0, 50, 12, 6);
        }

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                return RpgCharacter.FromLine(line);
            }
        }

        throw new FormatException("Файл character.txt не содержит данных персонажа.");
    }

    private static void RunMenu(RpgCharacter character)
    {
        while (true)
        {
            PrintMenu();
            Console.Write("Выберите команду: ");
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine(character.GetInfo());
                        break;

                    case "2":
                        int damage = ReadInt("Введите количество полученного урона: ");
                        character.TakeDamage(damage);
                        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
                        break;

                    case "3":
                        int healAmount = ReadInt("Введите количество восстанавливаемого здоровья: ");
                        character.Heal(healAmount);
                        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
                        break;

                    case "4":
                        int exp = ReadInt("Введите количество полученного опыта: ");
                        character.GainExperience(exp);
                        Console.WriteLine($"Уровень: {character.Level}, опыт: {character.Experience}");
                        break;

                    case "5":
                        int earnedGold = ReadInt("Введите количество полученного золота: ");
                        character.AddGold(earnedGold);
                        Console.WriteLine($"Золото: {character.Gold}");
                        break;

                    case "6":
                        int spentGold = ReadInt("Введите количество тратимого золота: ");
                        character.SpendGold(spentGold);
                        Console.WriteLine($"Золото: {character.Gold}");
                        break;

                    case "7":
                        character.LevelUp();
                        Console.WriteLine($"Уровень повышен до {character.Level}! Здоровье восстановлено до {character.Health}/{character.MaxHealth}.");
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы.");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 7.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Ошибка операции: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1 - Показать информацию о персонаже");
        Console.WriteLine("2 - Получить урон");
        Console.WriteLine("3 - Восстановить здоровье");
        Console.WriteLine("4 - Получить опыт");
        Console.WriteLine("5 - Получить золото");
        Console.WriteLine("6 - Потратить золото");
        Console.WriteLine("7 - Повысить уровень");
        Console.WriteLine("0 - Выход");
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
