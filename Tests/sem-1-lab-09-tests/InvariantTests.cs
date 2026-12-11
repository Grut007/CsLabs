using System;
using NUnit.Framework;

public class InvariantTests
{
    [TestCase("")]
    [TestCase(" ")]
    [TestCase(null)]
    public void Name_CannotBeEmpty(string name)
    {
        Assert.Throws<ArgumentException>(() => new Character(name, 100));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void MaximumHealth_MustBePositive(int maxHealth)
    {
        Assert.Throws<ArgumentException>(() => new Character("Mage", maxHealth));
    }

    [Test]
    public void Health_StaysInRangeEvenForHugeHealing()
    {
        Character character = new Character("Mage", 100);
        character.TakeDamage(int.MaxValue);
        Assert.That(character.Health, Is.Zero);
        character.Heal(int.MaxValue);
        Assert.That(character.Health, Is.EqualTo(100));
        Assert.Throws<ArgumentException>(() => character.TakeDamage(-1));
        Assert.Throws<ArgumentException>(() => character.Heal(-1));
        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void Gold_CannotBecomeNegativeOrOverflow()
    {
        Character character = new Character("Mage", 100);
        Assert.Throws<InvalidOperationException>(() => character.SpendGold(1));
        Assert.Throws<ArgumentException>(() => character.AddGold(-1));
        Assert.Throws<ArgumentException>(() => character.SpendGold(-1));
        character.AddGold(int.MaxValue);
        Assert.Throws<OverflowException>(() => character.AddGold(1));
        Assert.That(character.Gold, Is.EqualTo(int.MaxValue));
        character.SpendGold(int.MaxValue);
        Assert.That(character.Gold, Is.Zero);
    }

    [Test]
    public void LevelUp_RequiresExperienceAndNeverDecreasesLevel()
    {
        Character character = new Character("Mage", 100);
        Assert.Throws<InvalidOperationException>(() => character.LevelUp());
        Assert.Throws<ArgumentException>(() => character.GainExperience(-1));
        character.GainExperience(150);
        character.LevelUp();
        Assert.That(character.Level, Is.EqualTo(2));
        Assert.That(character.Experience, Is.EqualTo(50));
    }

    [Test]
    public void LoadedCharacter_UsesAllEightFields()
    {
        Character character = Character.Load("character.txt");
        Assert.That(character.Name, Is.EqualTo("Aria"));
        Assert.That(character.CharacterClass, Is.EqualTo("Mage"));
        Assert.That(character.Gold, Is.EqualTo(50));
        Assert.That(character.Strength, Is.EqualTo(12));
        Assert.That(character.Defense, Is.EqualTo(5));
    }

    [Test]
    public void PublicProperties_DoNotAllowDirectChanges()
    {
        foreach (var property in typeof(Character).GetProperties())
        {
            Assert.That(property.GetSetMethod(), Is.Null, property.Name);
        }
    }
}
