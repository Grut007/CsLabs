using System;
using System.Linq;
using NUnit.Framework;

public class OperatorTests
{
    [Test]
    public void Merge_ReturnsNewStackAndDoesNotMutateOperands()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 40);
        Assert.That((first + second).Count, Is.EqualTo(65));
        Assert.That(first.Count, Is.EqualTo(25));
        Assert.That(second.Count, Is.EqualTo(40));
        Assert.Throws<InvalidOperationException>(() => { _ = first + new ItemStack("Факел", 1); });
    }

    [Test]
    public void Subtraction_ValidatesQuantity()
    {
        ItemStack stack = new ItemStack("Факел", 10);
        Assert.That((stack - 3).Count, Is.EqualTo(7));
        Assert.That((stack - 10).Count, Is.Zero);
        Assert.Throws<InvalidOperationException>(() => { _ = stack - 11; });
        Assert.Throws<InvalidOperationException>(() => { _ = stack - (-1); });
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(11)]
    public void Split_RejectsImpossiblePartCount(int parts)
    {
        Assert.Throws<InvalidOperationException>(() => new ItemStack("Камень", 10).Split(parts));
    }

    [Test]
    public void Split_PutsEntireRemainderInFirstStack()
    {
        var result = new ItemStack("Камень", 11).Split(3);
        Assert.That(result.Select(x => x.Count), Is.EqualTo(new[] { 5, 3, 3 }));
        Assert.That(result.Sum(x => x.Count), Is.EqualTo(11));
    }

    [Test]
    public void Equality_UsesNameAndCount_AndSupportsNull()
    {
        ItemStack first = new ItemStack("Камень", 10);
        ItemStack same = new ItemStack("Камень", 10);
        ItemStack missing = null;
        Assert.That(first == same, Is.True);
        Assert.That(first.Equals(same), Is.True);
        Assert.That(first.GetHashCode(), Is.EqualTo(same.GetHashCode()));
        Assert.That(first != new ItemStack("Камень", 11), Is.True);
        Assert.That(first != new ItemStack("Факел", 10), Is.True);
        Assert.That(first == missing, Is.False);
        Assert.That(missing == (ItemStack)null, Is.True);
        Assert.That(first.ToString(), Is.EqualTo("Камень x10"));
    }

    [Test]
    public void OverflowAndInvalidConstruction_AreRejected()
    {
        ItemStack stack = new ItemStack("Камень", int.MaxValue);
        Assert.Throws<OverflowException>(() => { _ = stack + new ItemStack("Камень", 1); });
        Assert.Throws<ArgumentException>(() => new ItemStack("", 1));
        Assert.Throws<ArgumentException>(() => new ItemStack("Камень", -1));
    }
}
