using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        Map map;
        try
        {
            map = Map.Load("map.txt");
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось загрузить карту: " + error.Message);
            return;
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к карте: " + error.Message);
            return;
        }
        catch (FormatException error)
        {
            Console.WriteLine(error.Message);
            return;
        }
        catch (ArgumentException error)
        {
            Console.WriteLine(error.Message);
            return;
        }
        MapSnapshot? snapshot = null;
        while (true)
        {
            Console.WriteLine("\n1. Показать карту\n2. Изменить клетку\n3. Переместить игрока");
            Console.WriteLine("4. Создать снимок\n5. Восстановить снимок\n6. Новая карта");
            Console.WriteLine("7. Разместить игрока\n0. Выход");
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
                        Console.WriteLine(map.Render());
                        break;
                    case "2":
                        Position position = ReadPosition();
                        Console.Write("Тип (. # W): ");
                        string type = Console.ReadLine() ?? "";
                        if (type.Length != 1)
                        {
                            throw new ArgumentException("Введите один символ типа клетки.");
                        }
                        map.SetCell(position, type[0]);
                        break;
                    case "3":
                        map.MovePlayer(ReadPosition());
                        break;
                    case "4":
                        snapshot = map.CreateSnapshot();
                        Console.WriteLine("Снимок создан.");
                        break;
                    case "5":
                        if (snapshot == null)
                        {
                            Console.WriteLine("Снимок ещё не создан.");
                        }
                        else
                        {
                            map.Restore(snapshot);
                            Console.WriteLine("Снимок восстановлен.");
                        }
                        break;
                    case "6":
                        int width = ReadNumber("Ширина");
                        int height = ReadNumber("Высота");
                        map = new Map(width, height);
                        snapshot = null;
                        break;
                    case "7":
                        map.PlacePlayer(ReadPosition());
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
        }
    }

    private static Position ReadPosition()
    {
        int x = ReadNumber("X");
        int y = ReadNumber("Y");
        return new Position(x, y);
    }

    private static int ReadNumber(string name)
    {
        Console.Write(name + ": ");
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            throw new ArgumentException("Введите целое число.");
        }
        return number;
    }
}
