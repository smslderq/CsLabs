using System;
using System.IO;
using System.Text;
using System.Threading;

internal class Program
{
    private const int HistorySize = 20;
    private const int MeasurementInterval = 1000;
    private const string FileFlag = "--file";
    private const string Separator = "|";

    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        int[] cpuHistory = new int[HistorySize];
        int[] memoryHistory = new int[HistorySize];
        int[] tempHistory = new int[HistorySize];
        int count = 0;

        if (args.Length > 0 && string.Equals(args[0], FileFlag, StringComparison.Ordinal))
        {
            RunFromFile(cpuHistory, memoryHistory, tempHistory, ref count);
            return;
        }

        ServerMonitor monitor = new ServerMonitor();
        object syncLock = new object();

        monitor.DataReceived += OnServerDataReceived;

        Console.WriteLine("Мониторинг запущен. Для выхода нажмите Enter.");
        monitor.Start();
        Console.ReadLine();
        monitor.Stop();
        monitor.DataReceived -= OnServerDataReceived;

        void OnServerDataReceived(double cpu, double memory, double temperature)
        {
            lock (syncLock)
            {
                int roundedCpu = (int)Math.Round(cpu, MidpointRounding.AwayFromZero);
                int roundedMemory = (int)Math.Round(memory, MidpointRounding.AwayFromZero);
                int roundedTemp = (int)Math.Round(temperature, MidpointRounding.AwayFromZero);

                RecordMeasurement(cpuHistory, memoryHistory, tempHistory, ref count, roundedCpu, roundedMemory, roundedTemp);
                RenderMonitor(cpuHistory, memoryHistory, tempHistory, count);
            }
        }
    }

    private static void RunFromFile(int[] cpuHistory, int[] memoryHistory, int[] tempHistory, ref int count)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "measurements.txt");

        try
        {
            foreach (string rawLine in File.ReadLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] values = line.Split(Separator);

                if (values.Length != 3 ||
                    !int.TryParse(values[0].Trim(), out int cpu) ||
                    !int.TryParse(values[1].Trim(), out int memory) ||
                    !int.TryParse(values[2].Trim(), out int temperature) ||
                    cpu < 0 || cpu > 100 ||
                    memory < 0 || memory > 100 ||
                    temperature < 0 || temperature > 100)
                {
                    Console.WriteLine($"Некорректная строка: {rawLine}");
                    continue;
                }

                RecordMeasurement(cpuHistory, memoryHistory, tempHistory, ref count, cpu, memory, temperature);
                RenderMonitor(cpuHistory, memoryHistory, tempHistory, count);
                Thread.Sleep(MeasurementInterval);
            }
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Ошибка чтения файла: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Ошибка доступа к файлу: {exception.Message}");
        }
    }

    private static void RecordMeasurement(
        int[] cpuHistory,
        int[] memoryHistory,
        int[] tempHistory,
        ref int count,
        int cpu,
        int memory,
        int temperature)
    {
        int memCount = count;
        int tempCount = count;

        AppendToHistory(cpuHistory, ref count, cpu);
        AppendToHistory(memoryHistory, ref memCount, memory);
        AppendToHistory(tempHistory, ref tempCount, temperature);
    }

    private static void AppendToHistory(int[] history, ref int count, int value)
    {
        if (history.Length == 0)
        {
            return;
        }

        if (count < history.Length)
        {
            history[count] = value;
            count++;
            return;
        }

        for (int i = 1; i < history.Length; i++)
        {
            history[i - 1] = history[i];
        }

        history[history.Length - 1] = value;
    }

    private static void RenderMonitor(int[] cpuHistory, int[] memoryHistory, int[] tempHistory, int count)
    {
        int validCount = Math.Min(count, HistorySize);
        int latestCpu = validCount > 0 ? cpuHistory[validCount - 1] : 0;
        int latestMemory = validCount > 0 ? memoryHistory[validCount - 1] : 0;
        int latestTemp = validCount > 0 ? tempHistory[validCount - 1] : 0;

        bool sameCpuAndMemory = ArraysEqual(cpuHistory, memoryHistory, validCount);

        Console.Clear();
        Console.WriteLine($"=== Мониторинг сервера (последних измерений: {validCount}/{HistorySize}) ===");
        Console.WriteLine();

        RenderMetricChart("Загрузка CPU", "%", cpuHistory, validCount, latestCpu);
        Console.WriteLine();

        RenderMetricChart("Память RAM", "%", memoryHistory, validCount, latestMemory);
        Console.WriteLine();

        RenderMetricChart("Температура CPU", "°C", tempHistory, validCount, latestTemp);
        Console.WriteLine();

        if (validCount > 1 && sameCpuAndMemory)
        {
            Console.WriteLine("Примечание: история загрузки CPU и памяти полностью совпадает.");
        }

        Console.WriteLine("Для выхода нажмите Enter (или дождитесь конца файла в режиме --file).");
    }

    private static void RenderMetricChart(string title, string unit, int[] history, int validCount, int currentValue)
    {
        Console.WriteLine($"{title}: {currentValue}{unit}");

        const int rows = 10;
        int startIndex = Math.Max(0, validCount - HistorySize);
        int visibleCount = validCount - startIndex;

        for (int row = rows; row >= 1; row--)
        {
            int threshold = row * 10;
            StringBuilder lineBuilder = new StringBuilder(HistorySize + 8);
            lineBuilder.Append($"{threshold,3}{unit,-2} | ");

            for (int col = 0; col < HistorySize; col++)
            {
                if (col < visibleCount)
                {
                    int val = history[startIndex + col];
                    lineBuilder.Append(val >= threshold ? '#' : ' ');
                }
                else
                {
                    lineBuilder.Append('.');
                }
            }

            Console.WriteLine(lineBuilder.ToString());
        }

        Console.WriteLine($"      +{new string('-', HistorySize)}");
        Console.WriteLine($"       <- старые {HistorySize} измерений ->");
    }

    private static bool ArraysEqual(int[] first, int[] second, int length)
    {
        if (first == null || second == null || first.Length < length || second.Length < length)
        {
            return false;
        }

        for (int i = 0; i < length; i++)
        {
            if (first[i] != second[i])
            {
                return false;
            }
        }

        return true;
    }
}