using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class Program
{
    public static void Main()
    {
        string indexPath = "index.json";
        string savesDirectory = "saves";
        string backupsDirectory = "backups";
        List<SaveEntry>? entries = LoadIndex(indexPath);
        if (entries == null)
        {
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1. Список сохранений\n2. Посмотреть сохранение");
            Console.WriteLine("3. Изменить данные\n4. Резервная копия");
            Console.WriteLine("5. Восстановить копию\n6. Удалить сохранение\n7. Выход");
            string? choice = Console.ReadLine();
            if (choice == null || choice == "7")
            {
                return;
            }
            if (choice == "1")
            {
                foreach (SaveEntry entry in entries)
                {
                    Console.WriteLine($"{entry.Name} | {entry.FileName} | {entry.UpdatedAt:yyyy-MM-ddTHH:mm:ss}");
                }
                continue;
            }
            if (choice != "2" && choice != "3" && choice != "4" && choice != "5" && choice != "6")
            {
                Console.WriteLine("Нет такого пункта.");
                continue;
            }

            Console.Write("Имя сохранения: ");
            SaveEntry? selected = FindByName(entries, Console.ReadLine() ?? "");
            if (selected == null)
            {
                Console.WriteLine("Сохранение не найдено.");
                continue;
            }
            try
            {
                Directory.CreateDirectory(savesDirectory);
                Directory.CreateDirectory(backupsDirectory);
                switch (choice)
                {
                    case "2":
                    case "3":
                        SaveData? save = LoadSave(savesDirectory, selected);
                        if (save == null)
                        {
                            break;
                        }
                        PrintSave(selected, save);
                        if (choice == "3")
                        {
                            EditSave(save);
                            SaveGame(savesDirectory, selected, save);
                            selected.UpdatedAt = DateTime.Now;
                            SaveIndex(indexPath, entries);
                            Console.WriteLine("Изменения записаны.");
                        }
                        break;
                    case "4":
                        CreateBackup(savesDirectory, backupsDirectory, selected);
                        break;
                    case "5":
                        RestoreBackup(savesDirectory, backupsDirectory, selected);
                        break;
                    case "6":
                        DeleteSave(savesDirectory, indexPath, entries, selected);
                        break;
                }
            }
            catch (IOException error)
            {
                Console.WriteLine("Ошибка работы с файлом: " + error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Нет доступа к файлу: " + error.Message);
            }
        }
    }

    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        try
        {
            string json = File.ReadAllText(indexPath, Encoding.UTF8);
            List<SaveEntry>? entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            if (entries == null)
            {
                throw new JsonException("В индексе должен находиться массив записей.");
            }
            foreach (SaveEntry entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.Name) ||
                    string.IsNullOrWhiteSpace(entry.FileName) ||
                    Path.GetFileName(entry.FileName) != entry.FileName)
                {
                    throw new JsonException("Неверная запись индекса.");
                }
            }
            return entries;
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось прочитать индекс: " + error.Message);
        }
        catch (JsonException error)
        {
            Console.WriteLine("Некорректный JSON индекса: " + error.Message);
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к индексу: " + error.Message);
        }
        return null;
    }

    public static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        try
        {
            string path = Path.Combine(savesDirectory, entry.FileName);
            string json = File.ReadAllText(path, Encoding.UTF8);
            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);
            if (save == null || save.Position == null || save.Inventory == null ||
                string.IsNullOrWhiteSpace(save.Character))
            {
                throw new JsonException("Не хватает данных персонажа.");
            }
            return save;
        }
        catch (IOException error)
        {
            Console.WriteLine($"Не удалось прочитать {entry.FileName}: {error.Message}");
        }
        catch (JsonException error)
        {
            Console.WriteLine($"Некорректный JSON в {entry.FileName}: {error.Message}");
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine($"Нет доступа к {entry.FileName}: {error.Message}");
        }
        return null;
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("Сохранение: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("X: " + save.Position.X);
        Console.WriteLine("Y: " + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);
        Console.WriteLine("Инвентарь:");
        for (int i = 0; i < save.Inventory.Count; i++)
        {
            Console.WriteLine("- " + save.Inventory[i]);
        }
    }

    public static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }
        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);
        string path = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(path, json, Encoding.UTF8);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";
        string json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
        File.WriteAllText(indexPath, json, Encoding.UTF8);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        Directory.CreateDirectory(backupsDirectory);
        string sourcePath = Path.Combine(savesDirectory, entry.FileName);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        File.Copy(sourcePath, backupPath, true);
        Console.WriteLine("Резервная копия создана.");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(backupPath))
        {
            Console.WriteLine("Резервная копия не найдена.");
            return;
        }
        Directory.CreateDirectory(savesDirectory);
        string savePath = Path.Combine(savesDirectory, entry.FileName);
        File.Copy(backupPath, savePath, true);
        Console.WriteLine("Сохранение восстановлено.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            Console.WriteLine("Файл отсутствует. Запись всё равно удаляется из индекса.");
        }
        entries.Remove(entry);
        SaveIndex(indexPath, entries);
    }

    private static void EditSave(SaveData save)
    {
        Console.WriteLine("Enter оставляет поле без изменений.");
        Console.Write("Карта: ");
        string? map = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(map))
        {
            save.Map = map;
        }
        save.Position.X = ReadOptionalNumber("X", save.Position.X);
        save.Position.Y = ReadOptionalNumber("Y", save.Position.Y);
        save.Health = ReadOptionalNumber("Здоровье", save.Health);
        Console.Write("Предметы через запятую (\"-\" — очистить): ");
        string? items = Console.ReadLine();
        if (items == "-")
        {
            save.Inventory.Clear();
        }
        else if (!string.IsNullOrWhiteSpace(items))
        {
            save.Inventory.Clear();
            foreach (string item in items.Split(','))
            {
                if (!string.IsNullOrWhiteSpace(item))
                {
                    save.Inventory.Add(item.Trim());
                }
            }
        }
    }

    private static int ReadOptionalNumber(string name, int current)
    {
        while (true)
        {
            Console.Write(name + ": ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return current;
            }
            bool numberOk = int.TryParse(input, out int value);
            if (!numberOk)
            {
                Console.WriteLine("Введите целое число.");
                continue;
            }
            if (name == "Здоровье" && value < 0)
            {
                Console.WriteLine("Здоровье не может быть отрицательным.");
                continue;
            }
            return value;
        }
    }
}
