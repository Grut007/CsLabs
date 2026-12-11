using System.IO;
using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private World world;
    private ReplayCell[] targets;
    private int completedSteps;
    private ReplayCell? lastTarget;
    private StringBuilder log = new StringBuilder();
    private string logPath;

    public GameSession(string worldPath, string interactionsPath, string logPath = "game.log")
    {
        world = World.Load(worldPath);
        string[] lines = File.ReadAllLines(interactionsPath);
        targets = new ReplayCell[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            targets[i] = new ReplayCell(x, y);
        }
        this.logPath = logPath;
    }

    public ReplayFrame GetFrame()
    {
        string[] rows = world.GetMapRows();
        int health = world.Player.Health;
        string logText = log.ToString();
        ReplayFrame frame = new ReplayFrame(rows, health, completedSteps,
            targets.Length, lastTarget, logText);
        return frame;
    }

    public void Step()
    {
        if (completedSteps >= targets.Length)
        {
            return;
        }
        ReplayCell target = targets[completedSteps];
        GameObject? obj = world.FindAt(target.X, target.Y);
        string result;
        if (obj == null)
        {
            result = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            result = obj.Interact(world.Player);
        }
        completedSteps++;
        lastTarget = target;
        log.AppendGameEvent(completedSteps, target, result);
        if (completedSteps == targets.Length)
        {
            log.AppendLine($"Итоговое здоровье: {world.Player.Health}.");
            File.WriteAllText(logPath, log.ToString(), Encoding.UTF8);
        }
    }
}
