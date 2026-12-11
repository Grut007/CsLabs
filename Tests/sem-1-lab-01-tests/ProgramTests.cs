using System;
using System.IO;
using NUnit.Framework;

public class ProgramTests
{
    [TestCase("Test\n25\n100\n8\n3\n1\n", "Свободных мест: 75")]
    [TestCase("Test\n25\n0\n8\n3\n1\n", "Некорректные данные")]
    [TestCase("Test\n25\n100\nNaN\n3\n1\n", "Некорректные данные")]
    [TestCase("Test\n100\n100\n8\n3\n1\n", "Готов принимать игроков: False")]
    public void Main_ChecksAndPrintsServerData(string input, string expected)
    {
        TextReader oldInput = Console.In;
        TextWriter oldOutput = Console.Out;
        using StringReader reader = new StringReader(input);
        using StringWriter writer = new StringWriter();
        try
        {
            Console.SetIn(reader);
            Console.SetOut(writer);
            Program.Main();
            Assert.That(writer.ToString(), Does.Contain(expected));
        }
        finally
        {
            Console.SetIn(oldInput);
            Console.SetOut(oldOutput);
        }
    }
}
