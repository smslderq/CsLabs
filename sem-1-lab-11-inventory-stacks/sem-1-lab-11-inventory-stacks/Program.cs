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

        List<ItemStack> inventory = new List<ItemStack>();
        string filePath = Path.Combine(AppContext.BaseDirectory, "stacks.txt");

        try
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(lines[i]))
                    {
                        inventory.Add(ItemStack.FromLine(lines[i]));
                    }
                }
            }
            else
            {
                inventory.Add(new ItemStack("Камень", 25));
                inventory.Add(new ItemStack("Факел", 40));
                inventory.Add(new ItemStack("Деревянный блок", 120));
                inventory.Add(new ItemStack("Железный слиток", 8));
            }
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is ArgumentException)
        {
            Console.WriteLine($"Ошибка при загрузке stacks.txt: {ex.Message}");
        }

        RunMenu(inventory);
    }

    private static void RunMenu(List<ItemStack> inventory)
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
                        CreateStack(inventory);
                        break;

                    case "2":
                        MergeStacks(inventory);
                        break;

                    case "3":
                        SplitStack(inventory);
                        break;

                    case "4":
                        CompareStacks(inventory);
                        break;

                    case "5":
                        ShowAllStacks(inventory);
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы.");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 5.");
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
        Console.WriteLine("1 - Создать стопку");
        Console.WriteLine("2 - Объединить стопки");
        Console.WriteLine("3 - Разделить стопку");
        Console.WriteLine("4 - Сравнить стопки");
        Console.WriteLine("5 - Показать все стопки");
        Console.WriteLine("0 - Выход");
    }

    private static void ShowAllStacks(List<ItemStack> inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {inventory[i]}");
        }
    }

    private static void CreateStack(List<ItemStack> inventory)
    {
        Console.Write("Введите название предмета: ");
        string? name = Console.ReadLine();
        int count = ReadInt("Введите количество (больше 0): ");

        ItemStack created = new ItemStack(name ?? string.Empty, count);
        inventory.Add(created);
        Console.WriteLine($"Добавлена стопка: {created}");
    }

    private static void MergeStacks(List<ItemStack> inventory)
    {
        if (inventory.Count < 2)
        {
            Console.WriteLine("Для объединения нужно минимум две стопки.");
            return;
        }

        ShowAllStacks(inventory);
        int firstIndex = ReadIndex("Номер первой стопки: ", inventory.Count);
        int secondIndex = ReadIndex("Номер второй стопки: ", inventory.Count);

        if (firstIndex == secondIndex)
        {
            Console.WriteLine("Выберите две разные стопки.");
            return;
        }

        ItemStack merged = inventory[firstIndex] + inventory[secondIndex];

        // Удаляем сначала больший индекс, чтобы не сдвинуть меньший
        int maxIdx = Math.Max(firstIndex, secondIndex);
        int minIdx = Math.Min(firstIndex, secondIndex);
        inventory.RemoveAt(maxIdx);
        inventory.RemoveAt(minIdx);
        inventory.Add(merged);

        Console.WriteLine($"Результат объединения: {merged}");
    }

    private static void SplitStack(List<ItemStack> inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        ShowAllStacks(inventory);
        int index = ReadIndex("Номер стопки для разделения: ", inventory.Count);
        int partsCount = ReadInt("На сколько частей разделить: ");

        ItemStack target = inventory[index];
        List<ItemStack> parts = target.SplitIntoParts(partsCount);

        inventory.RemoveAt(index);
        inventory.InsertRange(index, parts);

        Console.WriteLine("Полученные стопки: " + string.Join(", ", parts));
    }

    private static void CompareStacks(List<ItemStack> inventory)
    {
        if (inventory.Count < 2)
        {
            Console.WriteLine("Для сравнения нужно минимум две стопки.");
            return;
        }

        ShowAllStacks(inventory);
        int firstIndex = ReadIndex("Номер первой стопки: ", inventory.Count);
        int secondIndex = ReadIndex("Номер второй стопки: ", inventory.Count);

        ItemStack a = inventory[firstIndex];
        ItemStack b = inventory[secondIndex];

        Console.WriteLine($"{a} == {b} -> {a == b}");
        Console.WriteLine($"{a} != {b} -> {a != b}");
    }

    private static int ReadIndex(string prompt, int count)
    {
        while (true)
        {
            int number = ReadInt(prompt);
            if (number >= 1 && number <= count)
            {
                return number - 1;
            }

            Console.WriteLine($"Введите номер от 1 до {count}.");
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