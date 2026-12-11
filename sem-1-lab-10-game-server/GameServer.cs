using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

public class GameServer
{
    private List<Player> players = new List<Player>();
    private Dictionary<string, Player> byLogin = new Dictionary<string, Player>();

    public IReadOnlyList<Player> Players { get { return players.AsReadOnly(); } }

    public static GameServer Load(string path)
    {
        GameServer server = new GameServer();
        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 4)
            {
                throw new FormatException("Ожидается login|level|health|isOnline.");
            }
            string login = parts[0];
            int level = int.Parse(parts[1]);
            int health = int.Parse(parts[2]);
            bool online = bool.Parse(parts[3]);
            Player player = new Player(login, level, health, online);
            server.AddPlayer(player);
        }
        return server;
    }

    public void AddPlayer(Player player)
    {
        if (byLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException("Игрок с таким логином уже существует.");
        }
        byLogin.Add(player.Login, player);
        players.Add(player);
    }

    public Player? FindByLogin(string login)
    {
        if (byLogin.ContainsKey(login))
        {
            return byLogin[login];
        }
        return null;
    }

    public Player? FindInList(string login)
    {
        foreach (Player player in players)
        {
            if (player.Login == login)
            {
                return player;
            }
        }
        return null;
    }

    public void ConnectPlayer(string login)
    {
        Player? player = FindByLogin(login);
        if (player == null)
        {
            player = new Player(login, 1, 100, true);
            AddPlayer(player);
        }
        else
        {
            player.SetOnline(true);
        }
    }

    public void DisconnectPlayer(string login)
    {
        Player? player = FindByLogin(login);
        if (player == null)
        {
            throw new InvalidOperationException("Игрок не найден.");
        }
        player.SetOnline(false);
    }

    public string CompareSearch(string login, int repeats = 10000)
    {
        if (repeats <= 0)
        {
            throw new ArgumentException("Число повторений должно быть положительным.");
        }
        FindInList(login);
        FindByLogin(login);
        int listFound = 0;
        int dictionaryFound = 0;
        Stopwatch timer = new Stopwatch();
        timer.Start();
        for (int i = 0; i < repeats; i++)
        {
            if (FindInList(login) != null)
            {
                listFound++;
            }
        }
        timer.Stop();
        double listTime = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        for (int i = 0; i < repeats; i++)
        {
            if (FindByLogin(login) != null)
            {
                dictionaryFound++;
            }
        }
        timer.Stop();
        return $"Игроков: {players.Count}, повторений: {repeats}\n" +
            $"List: {listTime:F4} мс, найдено {listFound}\n" +
            $"Dictionary: {timer.Elapsed.TotalMilliseconds:F4} мс, найдено {dictionaryFound}";
    }
}
