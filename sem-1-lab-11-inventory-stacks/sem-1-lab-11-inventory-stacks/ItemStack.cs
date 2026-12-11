using System;
using System.Collections.Generic;

public sealed class ItemStack : IEquatable<ItemStack>
{
    public string ItemName { get; }
    public int Count { get; }

    public ItemStack(string itemName, int count)
    {
        if (string.IsNullOrWhiteSpace(itemName))
        {
            throw new ArgumentException("Название предмета не может быть пустым.", nameof(itemName));
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Количество предметов в стопке должно быть больше нуля.");
        }

        ItemName = itemName.Trim();
        Count = count;
    }

    public static ItemStack FromLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            throw new FormatException("Пустая строка в файле stacks.txt.");
        }

        // Формат: item|count
        string[] parts = line.Trim().Split('|');
        if (parts.Length != 2)
        {
            throw new FormatException($"Ожидалось 2 поля в формате item|count, получено {parts.Length}.");
        }

        if (!int.TryParse(parts[1].Trim(), out int count))
        {
            throw new FormatException($"Некорректное количество '{parts[1]}' для предмета '{parts[0]}'.");
        }

        return new ItemStack(parts[0], count);
    }

    public bool IsSameItem(ItemStack other) =>
        other != null && string.Equals(ItemName, other.ItemName, StringComparison.OrdinalIgnoreCase);

    // Объединение двух одинаковых стопок через оператор +
    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        if (left == null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right == null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        if (!left.IsSameItem(right))
        {
            throw new InvalidOperationException(
                $"Нельзя объединить разные предметы: '{left.ItemName}' и '{right.ItemName}'.");
        }

        checked
        {
            return new ItemStack(left.ItemName, left.Count + right.Count);
        }
    }

    // Уменьшение количества предметов на указанное число через оператор -
    public static ItemStack operator -(ItemStack stack, int amountToRemove)
    {
        if (stack == null)
        {
            throw new ArgumentNullException(nameof(stack));
        }

        if (amountToRemove <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amountToRemove), "Число забираемых предметов должно быть больше нуля.");
        }

        if (amountToRemove >= stack.Count)
        {
            throw new InvalidOperationException(
                $"Нельзя забрать {amountToRemove} из стопки '{stack.ItemName}' (доступно {stack.Count}): стопка станет пустой.");
        }

        return new ItemStack(stack.ItemName, stack.Count - amountToRemove);
    }

    // Разделение стопки на parts частей; остаток идёт в первую стопку (например, 10 / 3 -> 4, 3, 3)
    public List<ItemStack> SplitIntoParts(int parts)
    {
        if (parts <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(parts), "Количество частей при разделении должно быть не меньше 2.");
        }

        if (parts > Count)
        {
            throw new InvalidOperationException(
                $"Нельзя разделить стопку из {Count} предметов на {parts} частей.");
        }

        int baseAmount = Count / parts;
        int remainder = Count % parts;

        List<ItemStack> result = new List<ItemStack>(parts);
        for (int i = 0; i < parts; i++)
        {
            int partCount = baseAmount + (i == 0 ? remainder : 0);
            result.Add(new ItemStack(ItemName, partCount));
        }

        return result;
    }

    public bool Equals(ItemStack? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Count == other.Count &&
               string.Equals(ItemName, other.ItemName, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => Equals(obj as ItemStack);

    public override int GetHashCode() =>
        HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(ItemName), Count);

    public static bool operator ==(ItemStack? left, ItemStack? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(ItemStack? left, ItemStack? right) => !(left == right);

    public override string ToString() => $"{ItemName} x{Count}";
}