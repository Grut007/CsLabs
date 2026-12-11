using System;
using System.IO;
using NUnit.Framework;

public class ErrorTests
{
    private string directory;
    private SaveEntry entry;

    [SetUp]
    public void Setup()
    {
        directory = Path.Combine(Path.GetTempPath(), "Lab05-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        entry = new SaveEntry { Name = "тест", FileName = "save.json" };
    }

    [TearDown]
    public void Cleanup()
    {
        Directory.Delete(directory, true);
    }

    [TestCase("{")]
    [TestCase("null")]
    [TestCase("[null]")]
    [TestCase("[{\"name\":\"bad\",\"file\":\"../other.json\"}]")]
    public void InvalidIndex_ReturnsNull(string text)
    {
        string path = Path.Combine(directory, "index.json");
        File.WriteAllText(path, text);
        Assert.That(Program.LoadIndex(path), Is.Null);
    }

    [Test]
    public void MissingIndex_ReturnsNull()
    {
        Assert.That(Program.LoadIndex(Path.Combine(directory, "missing.json")), Is.Null);
    }

    [Test]
    public void MissingAndCorruptSave_DoNotPreventLoadingAnotherSave()
    {
        Assert.That(Program.LoadSave(directory, entry), Is.Null);
        File.WriteAllText(Path.Combine(directory, entry.FileName), "{");
        Assert.That(Program.LoadSave(directory, entry), Is.Null);
        File.WriteAllText(Path.Combine(directory, entry.FileName),
            "{\"character\":\"Лиса\",\"map\":\"Лес\",\"position\":{\"x\":1,\"y\":2},\"health\":10,\"inventory\":[\"ключ\"]}");
        Assert.That(Program.LoadSave(directory, entry).Character, Is.EqualTo("Лиса"));
    }

    [Test]
    public void MissingBackup_DoesNotChangeSave()
    {
        string path = Path.Combine(directory, entry.FileName);
        File.WriteAllText(path, "unchanged");
        Program.RestoreBackup(directory, Path.Combine(directory, "backups"), entry);
        Assert.That(File.ReadAllText(path), Is.EqualTo("unchanged"));
    }

    [Test]
    public void Backup_CanBeOverwritten()
    {
        string backupDirectory = Path.Combine(directory, "backups");
        File.WriteAllText(Path.Combine(directory, entry.FileName), "first");
        Program.CreateBackup(directory, backupDirectory, entry);
        File.WriteAllText(Path.Combine(directory, entry.FileName), "second");
        Program.CreateBackup(directory, backupDirectory, entry);
        Assert.That(File.ReadAllText(Path.Combine(backupDirectory, entry.FileName)), Is.EqualTo("second"));
    }

    [Test]
    public void MissingSave_IsStillRemovedFromIndex()
    {
        var entries = new System.Collections.Generic.List<SaveEntry> { entry };
        string path = Path.Combine(directory, "index.json");
        Program.DeleteSave(directory, path, entries, entry);
        Assert.That(Program.LoadIndex(path), Is.Empty);
    }

    [Test]
    public void Index_UsesExactDateFormatAndFileKey()
    {
        entry.UpdatedAt = new DateTime(2026, 12, 11, 12, 30, 45).AddMilliseconds(123);
        string path = Path.Combine(directory, "index.json");
        Program.SaveIndex(path, new System.Collections.Generic.List<SaveEntry> { entry });
        string text = File.ReadAllText(path);
        Assert.That(text, Does.Contain("\"file\": \"save.json\""));
        Assert.That(text, Does.Contain("\"updatedAt\": \"2026-12-11T12:30:45\""));
    }
}
