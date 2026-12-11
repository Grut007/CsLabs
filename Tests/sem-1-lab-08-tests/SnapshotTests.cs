using System;
using NUnit.Framework;

public class SnapshotTests
{
    [Test]
    public void Snapshot_CopiesCellsOnSaveAndEveryRestore()
    {
        Map map = new Map(4, 3);
        map.PlacePlayer(new Position(1, 1));
        MapSnapshot snapshot = map.CreateSnapshot();
        map.SetCell(new Position(2, 1), '#');
        map.MovePlayer(new Position(3, 2));
        map.Restore(snapshot);
        Assert.That(map.GetCell(new Position(2, 1)).Type, Is.EqualTo('.'));
        Assert.That(map.Player.Position, Is.EqualTo(new Position(1, 1)));
        map.SetCell(new Position(2, 1), 'W');
        map.Restore(snapshot);
        Assert.That(map.GetCell(new Position(2, 1)).Type, Is.EqualTo('.'));
    }

    [Test]
    public void StructCopy_DoesNotChangeMap_ButMoveMethodDoes()
    {
        Map map = new Map(3, 3);
        map.PlacePlayer(new Position(0, 0));
        Player copy = map.Player;
        copy.Position = new Position(1, 1);
        Assert.That(map.Player.Position, Is.EqualTo(new Position(0, 0)));
        map.MovePlayer(new Position(1, 1));
        Assert.That(map.Player.Position, Is.EqualTo(new Position(1, 1)));
    }

    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    [TestCase(3, 0)]
    [TestCase(0, 3)]
    public void OutOfBoundsMove_DoesNotChangePlayer(int x, int y)
    {
        Map map = new Map(3, 3);
        map.PlacePlayer(new Position(1, 1));
        Assert.Throws<ArgumentException>(() => map.MovePlayer(new Position(x, y)));
        Assert.That(map.Player.Position, Is.EqualTo(new Position(1, 1)));
    }

    [Test]
    public void NewMap_HasNoPlayer()
    {
        Map map = new Map(2, 2);
        Assert.That(map.Render(), Is.EqualTo(".." + Environment.NewLine + ".."));
        Assert.Throws<InvalidOperationException>(() => map.MovePlayer(new Position(0, 0)));
        Assert.Throws<ArgumentException>(() => map.SetCell(new Position(0, 0), '?'));
    }

    [Test]
    public void RequiredTypes_HaveExpectedSemantics()
    {
        Assert.That(typeof(Map).IsClass, Is.True);
        Assert.That(typeof(Position).IsValueType, Is.True);
        Assert.That(typeof(Cell).IsValueType, Is.True);
        Assert.That(typeof(Player).IsValueType, Is.True);
    }
}
