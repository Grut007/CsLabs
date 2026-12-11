using System;
using NUnit.Framework;

public class HistoryTests
{
    [Test]
    public void History_KeepsLastTwentyInOrder()
    {
        int[] values = new int[20];
        for (int i = 1; i <= 25; i++)
        {
            Monitor.AddMeasurement(values, i);
        }
        Assert.That(values[0], Is.EqualTo(6));
        Assert.That(values[19], Is.EqualTo(25));
    }

    [Test]
    public void Graph_RepresentsTimeAndRequestedLevel()
    {
        Assert.That(Monitor.RenderGraph(new[] { 0, 50, 100 }, 50),
            Is.EqualTo(new string('.', 18) + "##"));
        Assert.That(Monitor.RenderGraph(new[] { 0, 50, 100 }, 100),
            Is.EqualTo(new string('.', 19) + "#"));
        Assert.That(Monitor.RenderGraph(Array.Empty<int>()), Is.EqualTo(new string('.', 20)));
    }

    [TestCase(0, "....................")]
    [TestCase(50, "##########..........")]
    [TestCase(100, "####################")]
    [TestCase(-10, "....................")]
    [TestCase(110, "####################")]
    public void CurrentBar_HasCorrectFill(int value, string expected)
    {
        Assert.That(Monitor.RenderBar(value), Is.EqualTo(expected));
    }

    [Test]
    public void Graph_TrimsOldValues()
    {
        int[] values = new int[25];
        Array.Fill(values, 100);
        values[24] = 0;
        Assert.That(Monitor.RenderGraph(values), Is.EqualTo(new string('#', 19) + "."));
    }
}
