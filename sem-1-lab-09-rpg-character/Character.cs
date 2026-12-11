using System;
using System.IO;

public class Character
{
    private readonly string name;
    private readonly int maxHealth;

    public string Name { get { return name; } }
    public int MaxHealth { get { return maxHealth; } }
    public string CharacterClass { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Health { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }

    public Character(string name, int maxHealth, string characterClass = "Adventurer",
        int level = 1, int experience = 0, int gold = 0, int strength = 1, int defense = 0)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Имя и класс персонажа не могут быть пустыми.");
        }
        if (maxHealth <= 0 || level < 1)
        {
            throw new ArgumentException("Здоровье и уровень должны быть положительными.");
        }
        if (experience < 0 || gold < 0 || strength < 0 || defense < 0)
        {
            throw new ArgumentException("Некорректные характеристики персонажа.");
        }
        this.name = name;
        this.maxHealth = maxHealth;
        CharacterClass = characterClass;
        Level = level;
        Experience = experience;
        Health = maxHealth;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public static Character Load(string path)
    {
        string[] parts = File.ReadAllText(path).Trim().Split('|');
        if (parts.Length != 8)
        {
            throw new FormatException("В character.txt должно быть 8 полей через |.");
        }
        string name = parts[0];
        string characterClass = parts[1];
        int maxHealth = int.Parse(parts[2]);
        int level = int.Parse(parts[3]);
        int experience = int.Parse(parts[4]);
        int gold = int.Parse(parts[5]);
        int strength = int.Parse(parts[6]);
        int defense = int.Parse(parts[7]);
        Character character = new Character(name, maxHealth, characterClass,
            level, experience, gold, strength, defense);
        return character;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Урон не может быть отрицательным.");
        }
        if (damage > Health)
        {
            Health = 0;
        }
        else
        {
            Health = Health - damage;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Лечение не может быть отрицательным.");
        }
        int missingHealth = MaxHealth - Health;
        if (amount > missingHealth)
        {
            Health = MaxHealth;
        }
        else
        {
            Health = Health + amount;
        }
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Опыт не может быть отрицательным.");
        }
        if (amount > int.MaxValue - Experience)
        {
            throw new OverflowException("Слишком много опыта.");
        }
        Experience = Experience + amount;
    }

    public void LevelUp()
    {
        if (Experience < 100)
        {
            throw new InvalidOperationException("Для повышения уровня нужно 100 опыта.");
        }
        if (Level == int.MaxValue)
        {
            throw new OverflowException("Уровень больше увеличивать нельзя.");
        }
        Experience -= 100;
        Level++;
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество золота не может быть отрицательным.");
        }
        if (amount > int.MaxValue - Gold)
        {
            throw new OverflowException("Слишком много золота.");
        }
        Gold = Gold + amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Цена не может быть отрицательной.");
        }
        if (amount > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота.");
        }
        Gold -= amount;
    }

    public override string ToString()
    {
        return $"{Name} ({CharacterClass}), уровень {Level}, опыт {Experience}\n" +
            $"Здоровье {Health}/{MaxHealth}, золото {Gold}, сила {Strength}, защита {Defense}";
    }
}
