using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        Character character;
        try
        {
            character = Character.Load("character.txt");
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось прочитать персонажа: " + error.Message);
            return;
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к персонажу: " + error.Message);
            return;
        }
        catch (FormatException error)
        {
            Console.WriteLine("Неверный формат персонажа: " + error.Message);
            return;
        }
        catch (ArgumentException error)
        {
            Console.WriteLine(error.Message);
            return;
        }
        catch (OverflowException)
        {
            Console.WriteLine("Слишком большие характеристики.");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1. Информация\n2. Получить урон\n3. Восстановить здоровье");
            Console.WriteLine("4. Получить опыт\n5. Получить золото\n6. Потратить золото");
            Console.WriteLine("7. Повысить уровень (100 опыта)\n0. Выход");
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
                        Console.WriteLine(character);
                        break;
                    case "2":
                        character.TakeDamage(ReadAmount());
                        break;
                    case "3":
                        character.Heal(ReadAmount());
                        break;
                    case "4":
                        character.GainExperience(ReadAmount());
                        break;
                    case "5":
                        character.AddGold(ReadAmount());
                        break;
                    case "6":
                        character.SpendGold(ReadAmount());
                        break;
                    case "7":
                        character.LevelUp();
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
                Console.WriteLine("Слишком большое значение. Характеристики не изменены.");
            }
        }
    }

    private static int ReadAmount()
    {
        Console.Write("Количество: ");
        if (!int.TryParse(Console.ReadLine(), out int amount))
        {
            throw new ArgumentException("Введите целое число.");
        }
        return amount;
    }
}
