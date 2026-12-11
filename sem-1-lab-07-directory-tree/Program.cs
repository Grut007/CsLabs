using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            TreeNode tree = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
            Console.WriteLine(TreeBuilder.FormatTree(tree));
        }
        catch (IOException error)
        {
            Console.WriteLine("Не удалось прочитать дерево: " + error.Message);
        }
        catch (UnauthorizedAccessException error)
        {
            Console.WriteLine("Нет доступа к дереву: " + error.Message);
        }
        catch (FormatException error)
        {
            Console.WriteLine("Ошибка описания дерева: " + error.Message);
        }
    }
}
