using System;
using System.IO;
using GameReplay;
using NUnit.Framework;

public class SessionTests
{
    private string directory;
    private string worldPath;
    private string actionsPath;
    private string logPath;

    [SetUp]
    public void Setup()
    {
        directory = Path.Combine(Path.GetTempPath(), "Lab12-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        worldPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "world.txt");
        actionsPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "interactions.txt");
        logPath = Path.Combine(directory, "game.log");
    }

    [TearDown]
    public void Cleanup()
    {
        Directory.Delete(directory, true);
    }

    [Test]
    public void InitialFrame_IsStableAndHasNoSideEffects()
    {
        GameSession session = new GameSession(worldPath, actionsPath, logPath);
        ReplayFrame first = session.GetFrame();
        ReplayFrame second = session.GetFrame();
        Assert.That(first.CompletedSteps, Is.Zero);
        Assert.That(first.TotalSteps, Is.EqualTo(18));
        Assert.That(first.Health, Is.EqualTo(30));
        Assert.That(first.LastTarget, Is.Null);
        Assert.That(first.LogText, Is.Empty);
        Assert.That(second.MapRows, Is.EqualTo(first.MapRows));
        Assert.That(File.Exists(logPath), Is.False);
    }

    [Test]
    public void FullScenario_HasCorrectHealthOnEveryStepAndSavesAllEvents()
    {
        int[] expected = { 30, 20, 25, 15, 15, 15, 5, 10, 15, 15, 15, 15, 5, 0, 5, 5, 5, 10 };
        GameSession session = new GameSession(worldPath, actionsPath, logPath);
        for (int i = 0; i < expected.Length; i++)
        {
            session.Step();
            ReplayFrame frame = session.GetFrame();
            Assert.That(frame.Health, Is.EqualTo(expected[i]), $"Ход {i + 1}");
            Assert.That(frame.CompletedSteps, Is.EqualTo(i + 1));
            Assert.That(File.Exists(logPath), Is.EqualTo(i == expected.Length - 1));
        }
        string log = File.ReadAllText(logPath);
        Assert.That(log.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length, Is.EqualTo(19));
        Assert.That(log, Does.Contain("Итоговое здоровье: 10."));
        Assert.That(log, Does.Contain("Ход 16 | (12, 2) | Объект для взаимодействия отсутствует."));
        Assert.That(log, Is.EqualTo(session.GetFrame().LogText));
        session.Step();
        Assert.That(session.GetFrame().CompletedSteps, Is.EqualTo(18));
        Assert.That(session.GetFrame().LogText, Is.EqualTo(log));
    }

    [Test]
    public void ChestChangesOnlyItsOwnCell_AndOldFrameIsUnchanged()
    {
        GameSession session = new GameSession(worldPath, actionsPath, logPath);
        ReplayFrame initial = session.GetFrame();
        for (int i = 0; i < 5; i++)
        {
            session.Step();
        }
        ReplayFrame frame = session.GetFrame();
        Assert.That(frame.MapRows[3][7], Is.EqualTo('c'));
        Assert.That(frame.MapRows[5][9], Is.EqualTo('C'));
        Assert.That(initial.MapRows[3][7], Is.EqualTo('C'));
    }

    [Test]
    public void MissingObjectAndOutOfBounds_ReturnNull()
    {
        World world = World.Load(worldPath);
        Assert.That(world.FindAt(0, 1), Is.Null);
        Assert.That(world.FindAt(3, 2), Is.Null);
        Assert.That(world.FindAt(-1, 0), Is.Null);
        Assert.That(world.FindAt(12, 2), Is.Null);
    }

    [Test]
    public void PlayerCanRecoverFromZeroHealth()
    {
        Player player = new Player();
        GameObject monster = new Monster(0, 0);
        GameObject fire = new Campfire(0, 1);
        for (int i = 0; i < 5; i++)
        {
            monster.Interact(player);
        }
        Assert.That(player.Health, Is.Zero);
        fire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(5));
        player.Heal(int.MaxValue);
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void InvisibleTarget_IsStillIncludedInFrame()
    {
        GameSession session = new GameSession(worldPath, actionsPath, logPath);
        for (int i = 0; i < 16; i++)
        {
            session.Step();
        }
        Assert.That(session.GetFrame().LastTarget, Is.EqualTo(new ReplayCell(12, 2)));
    }
}
