using System.IO;

public class World
{
    private char[,] terrain;
    private GameObject?[,] objects;

    public Player Player { get; } = new Player();
    public int Width { get { return terrain.GetLength(1); } }
    public int Height { get { return terrain.GetLength(0); } }

    private World(int width, int height)
    {
        terrain = new char[height, width];
        objects = new GameObject?[height, width];
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);
        World world = new World(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];
                world.terrain[y, x] = symbol;
                switch (symbol)
                {
                    case 'M':
                        world.objects[y, x] = new Monster(x, y);
                        world.terrain[y, x] = '.';
                        break;
                    case 'F':
                        world.objects[y, x] = new Campfire(x, y);
                        world.terrain[y, x] = '.';
                        break;
                    case 'C':
                        world.objects[y, x] = new Chest(x, y);
                        world.terrain[y, x] = '.';
                        break;
                }
            }
        }
        return world;
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return null;
        }
        return objects[y, x];
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[Height];
        for (int y = 0; y < Height; y++)
        {
            string row = "";
            for (int x = 0; x < Width; x++)
            {
                GameObject? obj = objects[y, x];
                if (obj == null)
                {
                    row += terrain[y, x];
                }
                else
                {
                    row += obj.MapSymbol;
                }
            }
            rows[y] = row;
        }
        return rows;
    }
}
