using System.IO;
using NUnit.Framework;

namespace EventLogTests;

[TestFixture]
public class ProgramTests
{
    [Test]
    public void ExportFiltered_KeepsOriginalLogFormat()
    {
        string line = "2026-09-02 09:03:42.113 [Fatal][Server] Сбой [база данных]";
        LogEntry[] entries = Program.ParseLog(new[] { line });
        string path = Path.GetTempFileName();

        try
        {
            Program.ExportFiltered(path, entries);

            Assert.That(File.ReadAllLines(path), Is.EqualTo(new[] { line }));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
