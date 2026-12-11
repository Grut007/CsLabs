using System;
using System.IO;

public class Program
{
    private static int[] cpuHistory = new int[Monitor.HistorySize];
    private static int[] memoryHistory = new int[Monitor.HistorySize];
    private static int[] temperatureHistory = new int[Monitor.HistorySize];
    private static int count;

    public static void Main(string[] args)
    {
        if (args.Length == 1)
        {
            try
            {
                foreach (string line in File.ReadAllLines(args[0]))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length != 3)
                    {
                        throw new FormatException("Ожидается cpu|memory|temperature.");
                    }
                    OnDataReceived(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
                }
            }
            catch (IOException error)
            {
                Console.WriteLine("Не удалось прочитать измерения: " + error.Message);
            }
            catch (FormatException error)
            {
                Console.WriteLine("Ошибка измерений: " + error.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Слишком большое число в измерениях.");
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Нет доступа к измерениям: " + error.Message);
            }
            return;
        }

        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        Console.WriteLine("Мониторинг запущен. Для выхода нажмите Enter.");
        monitor.Start();
        Console.ReadLine();
        monitor.Stop();
    }

    private static void OnDataReceived(double cpu, double memory, double temperature)
    {
        int cpuValue = (int)Math.Round(cpu);
        int memoryValue = (int)Math.Round(memory);
        int temperatureValue = (int)Math.Round(temperature);
        Monitor.AddMeasurement(cpuHistory, cpuValue);
        Monitor.AddMeasurement(memoryHistory, memoryValue);
        Monitor.AddMeasurement(temperatureHistory, temperatureValue);
        if (count < Monitor.HistorySize)
        {
            count++;
        }
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
        Console.WriteLine("Последние 20 секунд, старые значения слева. Enter — выход.");
        PrintIndicator("CPU", "%", cpuValue, cpuHistory);
        PrintIndicator("RAM", "%", memoryValue, memoryHistory);
        PrintIndicator("Температура", "°C", temperatureValue, temperatureHistory);
    }

    private static void PrintIndicator(string name, string unit, int value, int[] history)
    {
        Console.WriteLine($"{name}: {value}{unit} |{Monitor.RenderBar(value)}|");
        int[] values = new int[count];
        int start = history.Length - count;
        for (int i = 0; i < count; i++)
        {
            values[i] = history[start + i];
        }
        for (int level = 100; level >= 10; level -= 10)
        {
            Console.WriteLine($"{level,3}|{Monitor.RenderGraph(values, level)}|");
        }
        Console.WriteLine("Значения: " + string.Join(" ", values));
    }
}
