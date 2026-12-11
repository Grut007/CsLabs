using System;
using System.Collections.Generic;
using System.IO;

public class Program
{
    public static void Main()
    {
        List<ItemStack> stacks;
        try
        {
            stacks = LoadStacks("stacks.txt");
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось прочитать стопки: " + error.Message);
            return;
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к файлу: " + error.Message);
            return;
        }
        catch (FormatException error)
        {
            Console.WriteLine("Неверный формат стопок: " + error.Message);
            return;
        }
        catch (ArgumentException error)
        {
            Console.WriteLine(error.Message);
            return;
        }
        catch (OverflowException)
        {
            Console.WriteLine("Слишком большое количество.");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1. Создать стопку\n2. Объединить стопки\n3. Разделить стопку");
            Console.WriteLine("4. Сравнить стопки\n5. Показать стопки\n6. Убрать предметы\n0. Выход");
            string? choice = Console.ReadLine();
            if (choice == null || choice == "0")
            {
                return;
            }
            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Предмет: ");
                        string name = Console.ReadLine() ?? "";
                        int count = ReadNumber("Количество");
                        stacks.Add(new ItemStack(name, count));
                        break;
                    case "2":
                    case "4":
                        ShowStacks(stacks);
                        int first = ReadIndex(stacks);
                        int second = ReadIndex(stacks);
                        if (choice == "4")
                        {
                            if (stacks[first] == stacks[second])
                            {
                                Console.WriteLine("Стопки равны.");
                            }
                            else
                            {
                                Console.WriteLine("Стопки различаются.");
                            }
                            break;
                        }
                        if (first == second)
                        {
                            throw new InvalidOperationException("Выберите две разные стопки.");
                        }
                        ItemStack merged = stacks[first] + stacks[second];
                        if (first > second)
                        {
                            stacks.RemoveAt(first);
                            stacks.RemoveAt(second);
                        }
                        else
                        {
                            stacks.RemoveAt(second);
                            stacks.RemoveAt(first);
                        }
                        stacks.Add(merged);
                        Console.WriteLine(merged);
                        break;
                    case "3":
                        ShowStacks(stacks);
                        int index = ReadIndex(stacks);
                        List<ItemStack> parts = stacks[index].Split(ReadNumber("Число частей"));
                        stacks.RemoveAt(index);
                        for (int i = 0; i < parts.Count; i++)
                        {
                            stacks.Add(parts[i]);
                        }
                        ShowStacks(stacks);
                        break;
                    case "5":
                        ShowStacks(stacks);
                        break;
                    case "6":
                        ShowStacks(stacks);
                        int selected = ReadIndex(stacks);
                        stacks[selected] = stacks[selected] - ReadNumber("Сколько убрать");
                        break;
                    default:
                        Console.WriteLine("Нет такого пункта.");
                        break;
                }
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(error.Message);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine(error.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Количество слишком велико. Стопки не изменены.");
            }
        }
    }

    public static List<ItemStack> LoadStacks(string path)
    {
        List<ItemStack> result = new List<ItemStack>();
        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');
            if (parts.Length != 2)
            {
                throw new FormatException("Ожидается предмет|количество.");
            }
            result.Add(new ItemStack(parts[0], int.Parse(parts[1])));
        }
        return result;
    }

    private static void ShowStacks(List<ItemStack> stacks)
    {
        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
    }

    private static int ReadNumber(string prompt)
    {
        Console.Write(prompt + ": ");
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            throw new ArgumentException("Введите целое число.");
        }
        return number;
    }

    private static int ReadIndex(List<ItemStack> stacks)
    {
        int index = ReadNumber("Номер стопки") - 1;
        if (index < 0 || index >= stacks.Count)
        {
            throw new ArgumentException("Нет стопки с таким номером.");
        }
        return index;
    }
}
