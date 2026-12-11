using System;

public abstract class GameObject
{
    public int X { get; protected set; }
    public int Y { get; protected set; }
    public char Symbol { get; }
    public abstract string TypeName { get; }

    protected GameObject(int x, int y, char symbol)
    {
        X = x;
        Y = y;
        Symbol = symbol;
    }

    public void MoveTo(int newX, int newY)
    {
        X = newX;
        Y = newY;
    }

    public virtual string GetInfo()
    {
        return $"{TypeName}\nКоординаты: ({X}, {Y})";
    }
}

public sealed class Player : GameObject
{
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public override string TypeName => "Игрок";

    public Player(int x, int y, int maxHealth = 100, int health = 100, int experience = 0, int gold = 50)
        : base(x, y, 'P')
    {
        if (maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxHealth), "Максимальное здоровье должно быть больше нуля.");
        }

        MaxHealth = maxHealth;
        SetHealth(health);
        AddExperience(experience);
        SetGold(gold);
    }

    public void SetHealth(int value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Здоровье не может быть отрицательным.");
        }

        Health = Math.Min(MaxHealth, value);
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Урон не может быть отрицательным.");
        }

        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Лечение не может быть отрицательным.");
        }

        Health = Math.Min(MaxHealth, Health + amount);
    }

    public void AddExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Опыт не может быть отрицательным.");
        }

        Experience += amount;
    }

    public void SetGold(int newGold)
    {
        if (newGold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newGold), "Золото не может быть отрицательным.");
        }

        Gold = newGold;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}\nЗдоровье: {Health}/{MaxHealth}\nОпыт: {Experience}\nЗолото: {Gold}";
    }
}

public sealed class Monster : GameObject
{
    public int Health { get; private set; }
    public int AttackPower { get; }
    public override string TypeName => "Монстр";

    public Monster(int x, int y, int health = 60, int attackPower = 15)
        : base(x, y, 'M')
    {
        if (health < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(health), "Здоровье монстра не может быть отрицательным.");
        }

        if (attackPower < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(attackPower), "Сила атаки не может быть отрицательной.");
        }

        Health = health;
        AttackPower = attackPower;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Урон не может быть отрицательным.");
        }

        Health = Math.Max(0, Health - amount);
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}\nЗдоровье: {Health}\nСила атаки: {AttackPower}";
    }
}

public sealed class Merchant : GameObject
{
    public int Gold { get; private set; }
    public override string TypeName => "Торговец";

    public Merchant(int x, int y, int gold = 200)
        : base(x, y, 'N')
    {
        SetGold(gold);
    }

    public void SetGold(int newGold)
    {
        if (newGold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newGold), "Количество золота не может быть отрицательным.");
        }

        Gold = newGold;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}\nЗолото: {Gold}";
    }
}

public sealed class Chest : GameObject
{
    public int ItemCount { get; }
    public bool IsOpen { get; private set; }
    public override string TypeName => "Сундук";

    public Chest(int x, int y, int itemCount = 5, bool isOpen = false)
        : base(x, y, 'C')
    {
        if (itemCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(itemCount), "Количество предметов не может быть отрицательным.");
        }

        ItemCount = itemCount;
        IsOpen = isOpen;
    }

    public void ToggleOpen()
    {
        IsOpen = !IsOpen;
    }

    public override string GetInfo()
    {
        string openText = IsOpen ? "Да" : "Нет";
        return $"{base.GetInfo()}\nКоличество предметов: {ItemCount}\nОткрыт: {openText}";
    }
}

public sealed class Door : GameObject
{
    public bool IsOpen { get; private set; }
    public override string TypeName => "Дверь";

    public Door(int x, int y, bool isOpen = false)
        : base(x, y, 'D')
    {
        IsOpen = isOpen;
    }

    public void ToggleOpen()
    {
        IsOpen = !IsOpen;
    }

    public override string GetInfo()
    {
        string openText = IsOpen ? "Да" : "Нет";
        return $"{base.GetInfo()}\nОткрыта: {openText}";
    }
}