using NUnit.Framework;

public class BoundaryTests
{
    [TestCase(-1, 8, "Запуск невозможен")]
    [TestCase(1, 0, "Запуск невозможен")]
    [TestCase(20, 2, "Сервер готов")]
    [TestCase(21, 2, "предупреждением")]
    [TestCase(int.MaxValue, int.MaxValue, "Сервер готов")]
    public void Configuration_HandlesBoundaries(int players, int memory, string expected)
    {
        Assert.That(Program.CheckConfiguration(players, memory, false, false), Does.Contain(expected));
    }
}
