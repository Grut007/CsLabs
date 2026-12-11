using System;
using NUnit.Framework;

public class RegressionTests
{
    [Test]
    public void BlankLines_AreNotSkippedTogetherWithNextCommand()
    {
        TreeNode root = TreeBuilder.Build(new[]
        {
            "A", "", "BEGIN B", "BEGIN C", "END", "", "BEGIN D", "END", "END", "", "BEGIN E", "END"
        });
        string expected = string.Join(Environment.NewLine, "A", "├─B", "│ ├─C", "│ └─D", "└─E");
        Assert.That(TreeBuilder.FormatTree(root), Is.EqualTo(expected));
    }

    [TestCase("A\nBEGIN B")]
    [TestCase("A\nEND")]
    [TestCase("A\nwrong")]
    [TestCase("A\nBEGIN \nEND")]
    [TestCase("")]
    public void BadStructure_IsRejected(string text)
    {
        Assert.Throws<FormatException>(() => TreeBuilder.Build(text.Split('\n')));
    }

    [Test]
    public void Build_CanRunSeveralTimes()
    {
        TreeBuilder.Build(new[] { "A", "BEGIN B", "END" });
        Assert.That(TreeBuilder.FormatTree(TreeBuilder.Build(new[] { "Root" })), Is.EqualTo("Root"));
    }

    [Test]
    public void DeepAndSiblingNodes_AreKeptOnTheirOwnLevels()
    {
        TreeNode tree = TreeBuilder.Build(new[]
        {
            "A", "BEGIN B", "BEGIN C", "BEGIN D", "END", "END", "END", "BEGIN E", "END"
        });
        Assert.That(tree.Children[0].Children[0].Children[0].Name, Is.EqualTo("D"));
        Assert.That(tree.Children[1].Name, Is.EqualTo("E"));
    }
}
