using System;

public class Monitor
{
    public const int HistorySize = 20;

    public static void AddMeasurement(int[] history, int value)
    {
        for (int i = 0; i < history.Length - 1; i++)
        {
            history[i] = history[i + 1];
        }
        history[history.Length - 1] = value;
    }

    public static string RenderGraph(int[] values, int level = 50)
    {
        int count = values.Length;
        if (count > HistorySize)
        {
            count = HistorySize;
        }
        string graph = "";
        for (int i = 0; i < HistorySize - count; i++)
        {
            graph += ".";
        }
        int start = values.Length - count;
        for (int i = start; i < values.Length; i++)
        {
            if (values[i] >= level)
            {
                graph += "#";
            }
            else
            {
                graph += ".";
            }
        }
        return graph;
    }

    public static string RenderBar(int value)
    {
        if (value < 0)
        {
            value = 0;
        }
        if (value > 100)
        {
            value = 100;
        }
        int filled = (int)Math.Round(value / 5.0);
        string bar = "";
        for (int i = 0; i < HistorySize; i++)
        {
            if (i < filled)
            {
                bar += "#";
            }
            else
            {
                bar += ".";
            }
        }
        return bar;
    }
}
