using System;

public class Program
{
    const int playersPerGb = 10;
    const int minMemory = 2;

    public static string CheckConfiguration(int players, int memory, bool isPublic, bool hasPassword)
    {
        if (players <= 0)
        {
            return "Запуск невозможен: количество игроков должно быть больше нуля.";
        }
        if (memory < minMemory)
        {
            return "Запуск невозможен: серверу недостаточно оперативной памяти.";
        }
        if (isPublic && hasPassword)
        {
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
        }
        long recommendedPlayers = (long)memory * playersPerGb;
        if (players > recommendedPlayers)
        {
            return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";
        }
        return "Сервер готов к запуску.";
    }

    public static void Main()
    {
        Console.WriteLine("=== Проверка конфигурации игрового сервера ===");
        Console.Write("Количество игроков: ");
        int players = ReadNumber();
        Console.Write("Оперативная память (ГБ): ");
        int memory = ReadNumber();
        Console.Write("Сервер публичный? (1 - да, 0 - нет): ");
        bool isPublic = Console.ReadLine() == "1";
        Console.Write("Установлен пароль? (1 - да, 0 - нет): ");
        bool hasPassword = Console.ReadLine() == "1";
        string result = CheckConfiguration(players, memory, isPublic, hasPassword);
        Console.WriteLine(result);
    }

    static int ReadNumber()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null)
            {
                return 0;
            }
            if (int.TryParse(input, out int number))
            {
                return number;
            }
            Console.Write("Ошибка. Введите целое число: ");
        }
    }
}
