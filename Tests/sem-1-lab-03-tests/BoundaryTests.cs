using System;
using System.IO;
using NUnit.Framework;
using Program = sem_1_lab_03_event_report.Program;

public class BoundaryTests
{
    [Test]
    public void EmptyLog_HasNoEvent()
    {
        Assert.That(Program.BuildReport(Array.Empty<string>()), Is.EqualTo("Событие не найдено."));
    }

    [Test]
    public void WinnerPoints_AreNotTakenFromBeforeOrAfterEvent()
    {
        string prefix = "2026-09-01 12:00:00.000 [Info][Reward] ";
        string[] lines =
        {
            prefix + "Новые совы получили 9999 очков события",
            "2026-09-01 12:00:01.000 [Info][Server] Событие началось: Восстание Ледяного Пламени",
            prefix + "Новые совы объявлены победителями события",
            prefix + "Новые совы получили 123 очков события",
            prefix + "Новые совы получили ивентовый предмет: Ключ",
            prefix + "Событие \"Восстание Ледяного Пламени\" закрыто",
            prefix + "Новые совы получили 8888 очков события"
        };
        string result = Program.BuildReport(lines);
        Assert.That(result, Does.Contain("Победитель: Новые совы"));
        Assert.That(result, Does.Contain("Очки победителя: 123"));
        Assert.That(result, Does.Not.Contain("9999"));
        Assert.That(result, Does.Not.Contain("8888"));
    }

    [Test]
    public void Report_HasExpectedDate()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        Assert.That(Program.BuildReport(lines), Does.Contain("Дата: 01.09.2026"));
    }
}
