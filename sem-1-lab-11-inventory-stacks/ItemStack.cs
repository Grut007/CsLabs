using System;
using System.Collections.Generic;

public class ItemStack
{
    public string Item { get; }
    public int Count { get; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Название предмета не может быть пустым.");
        }
        if (count < 0)
        {
            throw new ArgumentException("Количество предметов не может быть отрицательным.");
        }
        Item = item.Trim();
        Count = count;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException("Нельзя объединить разные предметы.");
        }
        if (second.Count > int.MaxValue - first.Count)
        {
            throw new OverflowException("Слишком большая стопка.");
        }
        int count = first.Count + second.Count;
        ItemStack result = new ItemStack(first.Item, count);
        return result;
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (amount < 0 || amount > stack.Count)
        {
            throw new InvalidOperationException("Нельзя убрать такое количество предметов.");
        }
        int count = stack.Count - amount;
        ItemStack result = new ItemStack(stack.Item, count);
        return result;
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
        {
            throw new InvalidOperationException("Частей должно быть от 1 до количества предметов.");
        }
        int size = Count / parts;
        int remainder = Count % parts;
        List<ItemStack> result = new List<ItemStack>();
        for (int i = 0; i < parts; i++)
        {
            int amount = size;
            if (i == 0)
            {
                amount += remainder;
            }
            ItemStack part = new ItemStack(Item, amount);
            result.Add(part);
        }
        return result;
    }

    public static bool operator ==(ItemStack? first, ItemStack? second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }
        if (first is null || second is null)
        {
            return false;
        }
        if (first.Item != second.Item)
        {
            return false;
        }
        if (first.Count != second.Count)
        {
            return false;
        }
        return true;
    }

    public static bool operator !=(ItemStack? first, ItemStack? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        ItemStack? other = obj as ItemStack;
        if (other is null)
        {
            return false;
        }
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}
