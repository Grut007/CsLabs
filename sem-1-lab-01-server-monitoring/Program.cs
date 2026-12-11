using System;
using System.Globalization;

public class Program
{
    public static void Main()
    {
        Console.Write("Имя сервера: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Количество игроков: ");
        bool playersOk = int.TryParse(Console.ReadLine(), out int players);
        Console.Write("Максимум игроков: ");
        bool maximumOk = int.TryParse(Console.ReadLine(), out int maximum);
        Console.Write("Всего памяти (ГБ, дробь через точку): ");
        bool memoryOk = double.TryParse(Console.ReadLine(), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double memory);
        Console.Write("Занято памяти (ГБ): ");
        bool usedOk = double.TryParse(Console.ReadLine(), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double used);
        Console.Write("Сервер доступен? (1 — да, 0 — нет): ");
        string? onlineText = Console.ReadLine();
        bool online = onlineText == "1";

        bool correct = true;
        if (string.IsNullOrWhiteSpace(name))
        {
            correct = false;
        }
        if (!playersOk || !maximumOk)
        {
            correct = false;
        }
        if (maximum <= 0 || players < 0 || players > maximum)
        {
            correct = false;
        }
        if (!memoryOk || !usedOk)
        {
            correct = false;
        }
        if (!double.IsFinite(memory) || !double.IsFinite(used))
        {
            correct = false;
        }
        if (memory <= 0 || used < 0 || used > memory)
        {
            correct = false;
        }
        if (onlineText != "1" && onlineText != "0")
        {
            correct = false;
        }
        if (!correct)
        {
            Console.WriteLine("Некорректные данные сервера.");
            return;
        }

        double load = (double)players / maximum;
        load = load * 100;
        double freeMemory = memory - used;
        int freePlaces = maximum - players;
        bool ready = false;
        if (online && freePlaces > 0 && freeMemory > 0)
        {
            ready = true;
        }
        Console.WriteLine("+--- Сводка сервера ---+");
        Console.WriteLine($"Сервер: {name}");
        Console.WriteLine($"Игроки: {players} / {maximum}");
        Console.WriteLine("Свободных мест: " + freePlaces);
        Console.WriteLine($"Заполнение: {load:F1}%");
        Console.WriteLine($"Свободно памяти: {freeMemory:F2} ГБ");
        Console.WriteLine($"Доступен: {online}");
        Console.WriteLine($"Готов принимать игроков: {ready}");
    }
}
