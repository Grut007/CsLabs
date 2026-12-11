using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        GameServer server;
        try
        {
            server = GameServer.Load("players.csv");
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось загрузить игроков: " + error.Message);
            return;
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к файлу: " + error.Message);
            return;
        }
        catch (FormatException error)
        {
            Console.WriteLine("Неверный формат игроков: " + error.Message);
            return;
        }
        catch (ArgumentException error)
        {
            Console.WriteLine(error.Message);
            return;
        }
        catch (InvalidOperationException error)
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
            Console.WriteLine("\n1. Подключить игрока\n2. Отключить игрока\n3. Все игроки");
            Console.WriteLine("4. Найти игрока\n5. Изменить характеристики\n6. Информация об игроке");
            Console.WriteLine("7. Сравнить скорость поиска\n0. Выход");
            string? choice = Console.ReadLine();
            if (choice == null || choice == "0")
            {
                return;
            }
            if (choice == "3")
            {
                foreach (Player player in server.Players)
                {
                    Console.WriteLine(player);
                }
                continue;
            }
            if (choice != "1" && choice != "2" && choice != "4" && choice != "5" && choice != "6" && choice != "7")
            {
                Console.WriteLine("Нет такого пункта.");
                continue;
            }
            Console.Write("Логин (регистр учитывается): ");
            string login = Console.ReadLine() ?? "";
            try
            {
                switch (choice)
                {
                    case "1":
                        server.ConnectPlayer(login);
                        Console.WriteLine("Игрок подключён.");
                        break;
                    case "2":
                        server.DisconnectPlayer(login);
                        Console.WriteLine("Игрок отключён.");
                        break;
                    case "4":
                    case "6":
                        Player? found = server.FindByLogin(login);
                        if (found == null)
                        {
                            Console.WriteLine("Игрок не найден.");
                        }
                        else
                        {
                            Console.WriteLine(found.ToString());
                        }
                        break;
                    case "5":
                        Player? player = server.FindByLogin(login);
                        if (player == null)
                        {
                            Console.WriteLine("Игрок не найден.");
                            break;
                        }
                        Console.Write("Уровень: ");
                        bool levelOk = int.TryParse(Console.ReadLine(), out int level);
                        Console.Write("Здоровье: ");
                        bool healthOk = int.TryParse(Console.ReadLine(), out int health);
                        if (!levelOk || !healthOk)
                        {
                            throw new ArgumentException("Введите целые числа.");
                        }
                        player.UpdateStats(level, health);
                        break;
                    case "7":
                        Console.WriteLine(server.CompareSearch(login));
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
}
