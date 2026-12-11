using System;
using System.IO;
using GameReplay;

public class Program
{
    public static void Main()
    {
        try
        {
            GameSession session = new GameSession("world.txt", "interactions.txt");
            ReplayScreen.Run(session);
        }
        catch (IOException error)
        {
            Console.WriteLine("Ошибка чтения или записи файла: " + error.Message);
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к файлу: " + error.Message);
        }
    }
}
