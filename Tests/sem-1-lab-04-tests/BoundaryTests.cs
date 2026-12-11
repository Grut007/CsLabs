using System;
using NUnit.Framework;

public class BoundaryTests
{
    [Test]
    public void EmptyLog_ReturnsEmptyArrayAndNormalStatus()
    {
        LogEntry[] entries = Program.ParseLog(Array.Empty<string>());
        Assert.That(entries, Is.Empty);
        Assert.That(Program.GetServerStatus(entries), Is.EqualTo("Сервер работает штатно"));
    }

    [TestCase("")]
    [TestCase("not a log")]
    [TestCase("2026-99-01 12:00:00.000 [Info][Server] Text")]
    [TestCase("2026-09-01 12:00:00.000 [Info] Text")]
    public void ParseLog_RejectsMalformedRecord(string line)
    {
        Assert.Throws<FormatException>(() => Program.ParseLog(new[] { line }));
    }

    [Test]
    public void Error_HasNonCriticalStatus()
    {
        LogEntry[] entries = Program.ParseLog(new[]
        {
            "2026-09-01 12:00:00.000 [Error][Database] Ошибка"
        });
        Assert.That(Program.GetServerStatus(entries), Is.EqualTo("Есть ошибки: требуется проверка"));
        Assert.That(Program.FilterByLevel(entries, "Info"), Is.Empty);
        Assert.That(Program.FilterByCategory(entries, "Combat"), Is.Empty);
        Assert.That(Program.Search(entries, "оШиБкА"), Has.Length.EqualTo(1));
    }
}
