using System;
using System.Collections.Generic;

public class TreeNode
{
    public string Name { get; }
    public List<TreeNode> Children { get; } = new List<TreeNode>();

    public TreeNode(string name)
    {
        Name = name;
    }
}

public class TreeBuilder
{
    private string[] _lines = new string[0];
    private int _lineIndex;
    private int _depth;

    public static TreeNode Build(string[] lines)
    {
        TreeBuilder builder = new TreeBuilder();
        builder._lines = lines;
        while (builder._lineIndex < lines.Length && string.IsNullOrWhiteSpace(lines[builder._lineIndex]))
        {
            builder._lineIndex++;
        }
        if (builder._lineIndex == lines.Length)
        {
            throw new FormatException("Нет имени корневого каталога.");
        }
        string name = lines[builder._lineIndex].Trim();
        if (name == "END" || name.StartsWith("BEGIN "))
        {
            throw new FormatException("Первая строка должна содержать имя корня.");
        }
        TreeNode root = new TreeNode(name);
        builder._lineIndex++;
        builder.ReadChildren(root);
        return root;
    }

    private void ReadChildren(TreeNode parent)
    {
        while (_lineIndex < _lines.Length)
        {
            string line = _lines[_lineIndex].Trim();
            _lineIndex++;
            if (line == "")
            {
                continue;
            }
            if (line == "END")
            {
                if (_depth == 0)
                {
                    throw new FormatException("Лишний END.");
                }
                return;
            }
            if (!line.StartsWith("BEGIN ") || line.Substring(6).Trim() == "")
            {
                throw new FormatException("Ожидается BEGIN имя или END.");
            }
            TreeNode child = new TreeNode(line.Substring(6).Trim());
            parent.Children.Add(child);
            _depth++;
            ReadChildren(child);
            _depth--;
        }
        if (_depth > 0)
        {
            throw new FormatException("Не хватает END.");
        }
    }

    public static string FormatTree(TreeNode root)
    {
        string result = root.Name + Environment.NewLine;
        result += FormatChildren(root, "");
        return result.TrimEnd('\r', '\n');
    }

    private static string FormatChildren(TreeNode parent, string prefix)
    {
        string result = "";
        for (int i = 0; i < parent.Children.Count; i++)
        {
            TreeNode child = parent.Children[i];
            string nextPrefix;
            if (i == parent.Children.Count - 1)
            {
                result += prefix + "└─" + child.Name + Environment.NewLine;
                nextPrefix = prefix + "  ";
            }
            else
            {
                result += prefix + "├─" + child.Name + Environment.NewLine;
                nextPrefix = prefix + "│ ";
            }
            result += FormatChildren(child, nextPrefix);
        }
        return result;
    }
}
