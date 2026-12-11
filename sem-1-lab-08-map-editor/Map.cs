using System;
using System.IO;

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Cell
{
    public char Type;
}

public struct Player
{
    public Position Position;
}

public class MapSnapshot
{
    internal Cell[,] Cells { get; }
    public Position PlayerPosition { get; }
    public bool HasPlayer { get; }

    internal MapSnapshot(Cell[,] cells, Player player, bool hasPlayer)
    {
        int height = cells.GetLength(0);
        int width = cells.GetLength(1);
        Cells = new Cell[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Cells[y, x] = cells[y, x];
            }
        }
        PlayerPosition = player.Position;
        HasPlayer = hasPlayer;
    }
}

public class Map
{
    private Cell[,] cells;
    private Player player;
    public Player Player { get { return player; } }
    public bool HasPlayer { get; private set; }
    public int Width { get { return cells.GetLength(1); } }
    public int Height { get { return cells.GetLength(0); } }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Размеры карты должны быть положительными.");
        }
        cells = new Cell[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                cells[y, x].Type = '.';
            }
        }
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0)
        {
            throw new FormatException("Файл карты пуст.");
        }
        string[] size = lines[0].Split('|');
        if (size.Length != 2)
        {
            throw new FormatException("Ожидается ширина|высота.");
        }
        bool widthOk = int.TryParse(size[0], out int width);
        bool heightOk = int.TryParse(size[1], out int height);
        if (!widthOk || !heightOk)
        {
            throw new FormatException("Ожидается ширина|высота.");
        }
        Map map = new Map(width, height);
        if (lines.Length != height + 1)
        {
            throw new FormatException("Количество строк карты не совпадает с высотой.");
        }
        for (int y = 0; y < height; y++)
        {
            if (lines[y + 1].Length != width)
            {
                throw new FormatException("Длина строки карты не совпадает с шириной.");
            }
            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];
                if (symbol == 'P')
                {
                    if (map.HasPlayer)
                    {
                        throw new FormatException("На карте больше одного игрока.");
                    }
                    map.PlacePlayer(new Position(x, y));
                }
                else
                {
                    map.SetCell(new Position(x, y), symbol);
                }
            }
        }
        return map;
    }

    private void CheckPosition(Position position)
    {
        if (position.X < 0 || position.Y < 0 || position.X >= Width || position.Y >= Height)
        {
            throw new ArgumentException("Координаты находятся за пределами карты.");
        }
    }

    public Cell GetCell(Position position)
    {
        CheckPosition(position);
        return cells[position.Y, position.X];
    }

    public void SetCell(Position position, char type)
    {
        CheckPosition(position);
        if (type != '.' && type != '#' && type != 'W')
        {
            throw new ArgumentException("Тип клетки: . — земля, # — стена, W — вода.");
        }
        cells[position.Y, position.X].Type = type;
    }

    public void PlacePlayer(Position position)
    {
        CheckPosition(position);
        player.Position = position;
        HasPlayer = true;
    }

    public void MovePlayer(Position position)
    {
        if (!HasPlayer)
        {
            throw new InvalidOperationException("Сначала разместите игрока.");
        }
        CheckPosition(position);
        player.Position = position;
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(cells, player, HasPlayer);
    }

    public void Restore(MapSnapshot snapshot)
    {
        int height = snapshot.Cells.GetLength(0);
        int width = snapshot.Cells.GetLength(1);
        cells = new Cell[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                cells[y, x] = snapshot.Cells[y, x];
            }
        }
        player.Position = snapshot.PlayerPosition;
        HasPlayer = snapshot.HasPlayer;
    }

    public string Render()
    {
        string result = "";
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (HasPlayer && player.Position.X == x && player.Position.Y == y)
                {
                    result += 'P';
                }
                else
                {
                    result += cells[y, x].Type;
                }
            }
            result += Environment.NewLine;
        }
        return result.TrimEnd('\r', '\n');
    }
}
