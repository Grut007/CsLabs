using System;
using NUnit.Framework;

public class CollectionTests
{
    [Test]
    public void ListAndDictionary_ContainSameObjects()
    {
        GameServer server = GameServer.Load("players.csv");
        Player player = server.FindByLogin("PixelMage");
        Assert.That(server.FindInList("PixelMage"), Is.SameAs(player));
        player.UpdateStats(20, 45);
        Assert.That(server.FindInList("PixelMage").Health, Is.EqualTo(45));
    }

    [Test]
    public void Duplicate_IsRejectedWithoutAddingToList()
    {
        GameServer server = GameServer.Load("players.csv");
        int count = server.Players.Count;
        Assert.Throws<InvalidOperationException>(() => server.AddPlayer(new Player("PixelMage", 1, 100, true)));
        Assert.That(server.Players.Count, Is.EqualTo(count));
        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
    }

    [Test]
    public void Reconnection_DoesNotDuplicatePlayer()
    {
        GameServer server = new GameServer();
        server.ConnectPlayer("Test");
        server.DisconnectPlayer("Test");
        Assert.That(server.FindByLogin("Test").IsOnline, Is.False);
        server.ConnectPlayer("Test");
        Assert.That(server.Players.Count, Is.EqualTo(1));
        Assert.That(server.FindByLogin("Test").IsOnline, Is.True);
    }

    [Test]
    public void MissingPlayer_IsHandled()
    {
        GameServer server = new GameServer();
        Assert.That(server.FindByLogin("missing"), Is.Null);
        Assert.That(server.FindInList("missing"), Is.Null);
        Assert.Throws<InvalidOperationException>(() => server.DisconnectPlayer("missing"));
        Assert.Throws<ArgumentException>(() => server.ConnectPlayer(" "));
    }

    [Test]
    public void InvalidStats_DoNotPartiallyUpdatePlayer()
    {
        Player player = new Player("Test", 1, 100, true);
        Assert.Throws<ArgumentException>(() => player.UpdateStats(2, -1));
        Assert.That(player.Level, Is.EqualTo(1));
        Assert.That(player.Health, Is.EqualTo(100));
    }

    [Test]
    public void Benchmark_RunsBothSearches()
    {
        GameServer server = GameServer.Load("players.csv");
        string text = server.CompareSearch("PixelMage", 100);
        Assert.That(text, Does.Contain("List:"));
        Assert.That(text, Does.Contain("Dictionary:"));
        Assert.That(text.Split("найдено 100").Length, Is.EqualTo(3));
    }
}
