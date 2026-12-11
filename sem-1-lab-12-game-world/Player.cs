using System;

public class Player
{
    public const int MaxHealth = 30;
    public int Health { get; private set; } = MaxHealth;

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
}
