using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class Program
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

    public static void Main()
    {
        LogEntry[] entries;
        try
        {
            string path = "event_server.log";
            if (!File.Exists(path))
            {
                path = Path.Combine(AppContext.BaseDirectory, path);
            }
            string[] lines = File.ReadAllLines(path);
            entries = ParseLog(lines);
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось прочитать журнал: " + error.Message);
            return;
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Не удалось прочитать журнал: " + error.Message);
            return;
        }
        catch (FormatException error)
        {
            Console.WriteLine(error.Message);
            return;
        }

        Console.WriteLine("Всего записей: " + entries.Length);
        Console.WriteLine("Info: " + CountByLevel(entries, "Info"));
        Console.WriteLine("Warning: " + CountByLevel(entries, "Warning"));
        Console.WriteLine("Error: " + CountByLevel(entries, "Error"));
        Console.WriteLine("Fatal: " + CountByLevel(entries, "Fatal"));
        Console.WriteLine(GetServerStatus(entries));

        LogEntry[]? filtered = null;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Фильтр по дате");
            Console.WriteLine("2. Фильтр по уровню");
            Console.WriteLine("3. Фильтр по категории");
            Console.WriteLine("4. Поиск в сообщениях");
            Console.WriteLine("5. Сохранить результат в filtered.log");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Дата (гггг-мм-дд): ");
                    if (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        Console.WriteLine("Введите дату в формате гггг-мм-дд.");
                        continue;
                    }
                    filtered = FilterByDate(entries, date);
                    break;
                case "2":
                    Console.Write("Уровень (Info, Warning, Error, Fatal): ");
                    filtered = FilterByLevel(entries, Console.ReadLine() ?? "");
                    break;
                case "3":
                    Console.Write("Категория (например, Server): ");
                    filtered = FilterByCategory(entries, Console.ReadLine() ?? "");
                    break;
                case "4":
                    Console.Write("Текст для поиска: ");
                    filtered = Search(entries, Console.ReadLine() ?? "");
                    break;
                case "5":
                    if (filtered == null)
                    {
                        Console.WriteLine("Сначала выполните поиск или фильтрацию.");
                        continue;
                    }
                    try
                    {
                        ExportFiltered("filtered.log", filtered);
                        Console.WriteLine("Результат сохранён в filtered.log.");
                    }
                    catch (IOException error)
                    {
                        Console.WriteLine("Не удалось сохранить результат: " + error.Message);
                    }
                    catch (UnauthorizedAccessException error)
                    {
                        Console.WriteLine("Не удалось сохранить результат: " + error.Message);
                    }
                    continue;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Нет такого пункта меню.");
                    continue;
            }

            foreach (LogEntry entry in filtered)
            {
                Console.WriteLine(FormatEntry(entry));
            }
            Console.WriteLine("Найдено записей: " + filtered.Length);
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entries = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Length < 29)
            {
                throw new FormatException($"Неверный формат строки {i + 1} журнала.");
            }
            if (line[23] != ' ' || line[24] != '[')
            {
                throw new FormatException($"Неверный формат строки {i + 1} журнала.");
            }
            string dateText = line.Substring(0, 23);
            bool dateOk = DateTime.TryParseExact(dateText, TimestampFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp);
            if (!dateOk)
            {
                throw new FormatException($"Неверная дата в строке {i + 1} журнала.");
            }
            int levelEnd = line.IndexOf(']', 25);
            if (levelEnd <= 25 || levelEnd + 1 >= line.Length || line[levelEnd + 1] != '[')
            {
                throw new FormatException($"Неверный уровень в строке {i + 1} журнала.");
            }

            int categoryStart = levelEnd + 2;
            int categoryEnd = line.IndexOf(']', categoryStart);
            if (categoryEnd <= categoryStart || categoryEnd + 1 >= line.Length || line[categoryEnd + 1] != ' ')
            {
                throw new FormatException($"Неверная категория в строке {i + 1} журнала.");
            }

            LogEntry entry = new LogEntry();
            entry.Timestamp = timestamp;
            entry.Level = line.Substring(25, levelEnd - 25);
            entry.Category = line.Substring(categoryStart, categoryEnd - categoryStart);
            entry.Message = line.Substring(categoryEnd + 2);
            entries[i] = entry;
        }
        return entries;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Timestamp.Date == date.Date)
            {
                result.Add(entry);
            }
        }
        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Level == level)
            {
                result.Add(entry);
            }
        }
        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Category == category)
            {
                result.Add(entry);
            }
        }
        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry entry in entries)
        {
            if (entry.Message.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entry);
            }
        }
        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;
        foreach (LogEntry entry in entries)
        {
            if (entry.Level == level)
            {
                count++;
            }
        }
        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasErrors = false;
        foreach (LogEntry entry in entries)
        {
            if (entry.Level == "Fatal" && entry.Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }
            if (entry.Level == "Error" || entry.Level == "Fatal")
            {
                hasErrors = true;
            }
        }

        if (hasErrors)
        {
            return "Есть ошибки: требуется проверка";
        }
        return "Сервер работает штатно";
    }

    public static void ExportFiltered(string path, LogEntry[] entries)
    {
        string[] lines = new string[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            lines[i] = FormatEntry(entries[i]);
        }
        File.WriteAllLines(path, lines);
    }

    private static string FormatEntry(LogEntry entry)
    {
        string timestamp = entry.Timestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
        return $"{timestamp} [{entry.Level}][{entry.Category}] {entry.Message}";
    }
}
