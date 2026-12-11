public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    public abstract char MapSymbol { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract string Interact(Player player);
}

public class Monster : GameObject
{
    public override char MapSymbol { get { return 'M'; } }

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int previous = player.Health;
        player.TakeDamage(10);
        if (previous < 10)
        {
            return $"Монстр атаковал. Здоровье: {player.Health}.";
        }
        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
    }
}

public class Campfire : GameObject
{
    public override char MapSymbol { get { return 'F'; } }

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int previous = player.Health;
        player.Heal(5);
        if (previous == player.Health)
        {
            return "У игрока уже полное здоровье.";
        }
        return $"Костёр восстановил {player.Health - previous} здоровья. Здоровье: {player.Health}.";
    }
}

public class Chest : GameObject
{
    private bool opened;
    public override char MapSymbol
    {
        get
        {
            if (opened)
            {
                return 'c';
            }
            return 'C';
        }
    }

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (opened)
        {
            return "Сундук уже открыт.";
        }
        opened = true;
        return "Сундук открыт.";
    }
}
