using System;

public sealed class RpgCharacter
{
    private const int ExperiencePerLevel = 100;

    private readonly string _name;
    private readonly int _maxHealth;

    private string _characterClass;
    private int _level;
    private int _experience;
    private int _health;
    private int _gold;
    private int _strength;
    private int _defense;

    public string Name => _name;
    public int MaxHealth => _maxHealth;
    public string CharacterClass => _characterClass;
    public int Level => _level;
    public int Experience => _experience;
    public int Health => _health;
    public int Gold => _gold;
    public int Strength => _strength;
    public int Defense => _defense;

    public RpgCharacter(
        string name,
        string characterClass,
        int maxHealth,
        int level,
        int experience,
        int gold,
        int strength,
        int defense,
        int? currentHealth = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя персонажа не может быть пустым.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс персонажа не может быть пустым.", nameof(characterClass));
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxHealth), "Максимальное здоровье должно быть больше нуля.");
        }

        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level), "Уровень персонажа не может быть меньше 1.");
        }

        if (experience < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(experience), "Количество опыта не может быть отрицательным.");
        }

        if (gold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(gold), "Количество золота не может быть отрицательным.");
        }

        if (strength < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(strength), "Сила должна быть не меньше 1.");
        }

        if (defense < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(defense), "Защита не может быть отрицательной.");
        }

        int initialHealth = currentHealth ?? maxHealth;
        if (initialHealth < 0 || initialHealth > maxHealth)
        {
            throw new ArgumentOutOfRangeException(
                nameof(currentHealth),
                $"Здоровье должно быть в диапазоне от 0 до {maxHealth}.");
        }

        _name = name.Trim();
        _characterClass = characterClass.Trim();
        _maxHealth = maxHealth;
        _level = level;
        _experience = experience;
        _gold = gold;
        _strength = strength;
        _defense = defense;
        _health = initialHealth;
    }

    public static RpgCharacter FromLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            throw new FormatException("Строка с данными персонажа пуста.");
        }

        // Формат: name|class|maxHealth|level|experience|gold|strength|defense
        string[] parts = line.Trim().Split('|');
        if (parts.Length != 8)
        {
            throw new FormatException(
                $"Ожидалось 8 полей в формате name|class|maxHealth|level|experience|gold|strength|defense, получено {parts.Length}.");
        }

        if (!int.TryParse(parts[2].Trim(), out int maxHealth) ||
            !int.TryParse(parts[3].Trim(), out int level) ||
            !int.TryParse(parts[4].Trim(), out int experience) ||
            !int.TryParse(parts[5].Trim(), out int gold) ||
            !int.TryParse(parts[6].Trim(), out int strength) ||
            !int.TryParse(parts[7].Trim(), out int defense))
        {
            throw new FormatException("Числовые характеристики персонажа указаны в неверном формате.");
        }

        return new RpgCharacter(
            parts[0],
            parts[1],
            maxHealth,
            level,
            experience,
            gold,
            strength,
            defense);
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Урон не может быть отрицательным.");
        }

        _health = Math.Max(0, _health - amount);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество лечения не может быть отрицательным.");
        }

        _health = Math.Min(_maxHealth, _health + amount);
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Начисляемый опыт не может быть отрицательным.");
        }

        _experience += amount;
        while (_experience >= ExperiencePerLevel)
        {
            _experience -= ExperiencePerLevel;
            LevelUp();
        }
    }

    public void LevelUp()
    {
        _level++;
        _strength += 2;
        _defense += 1;
        _health = _maxHealth;
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Получаемое золото не может быть отрицательным.");
        }

        _gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Тратимое золото не может быть отрицательным.");
        }

        if (amount > _gold)
        {
            throw new InvalidOperationException($"Недостаточно золота: доступно {_gold}, требуется {amount}.");
        }

        _gold -= amount;
    }

    public string GetInfo()
    {
        return
            $"Имя: {_name} | Класс: {_characterClass}" + Environment.NewLine +
            $"Уровень: {_level} | Опыт: {_experience}/{ExperiencePerLevel}" + Environment.NewLine +
            $"Здоровье: {_health}/{_maxHealth} | Золото: {_gold}" + Environment.NewLine +
            $"Сила: {_strength} | Защита: {_defense}";
    }
}