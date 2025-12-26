using System;
using System.Collections.Generic;
using System.Linq;
class ArithmeticCoding
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string text1 = "семенохранилище";
        string text2 = "песнетворчество";

        Run(text1);
        Console.WriteLine();
        Run(text1 + text2);
    }
    static void Run(string text)
    {
        Console.Write("Сообщение: ");
        Console.WriteLine(text);

        var freq = BuildFrequency(text);
        var ranges = BuildRanges(freq, text.Length);

        PrintStatistics(freq, ranges, text.Length);

        decimal code = EncodeWithSteps(text, ranges);

        Console.WriteLine($"\nЧисло на выходе (Li): {code}");

        string decoded = Decode(code, text.Length, ranges);
        Console.WriteLine($"Декодированное сообщение: {decoded}");
    }
    static Dictionary<char, int> BuildFrequency(string text)
    {
        var freq = new Dictionary<char, int>();
        foreach (char c in text)
        {
            if (!freq.ContainsKey(c))
                freq[c] = 0;
            freq[c]++;
        }
        return freq;
    }
    static Dictionary<char, (decimal low, decimal high)> BuildRanges(
        Dictionary<char, int> freq, int length)
    {
        decimal current = 0;
        var ranges = new Dictionary<char, (decimal, decimal)>();

        foreach (var kv in freq.OrderBy(k => k.Key))
        {
            decimal probability = (decimal)kv.Value / length;
            ranges[kv.Key] = (current, current + probability);
            current += probability;
        }

        return ranges;
    }

    static void PrintStatistics(Dictionary<char, int> freq, Dictionary<char, (decimal low, decimal high)> ranges, int length)
    {
        Console.WriteLine("\nСимвол - Частота - Вероятность - Интервал");

        foreach (var c in freq.Keys.OrderBy(c => c))
        {
            decimal p = (decimal)freq[c] / length;
            var r = ranges[c];
            Console.WriteLine(
                $"   {c}   -   {freq[c],2}   -   {p:F6}  -  [{r.low:F6}; {r.high:F6})");
        }
    }
    static decimal EncodeWithSteps(string text, Dictionary<char, (decimal low, decimal high)> baseRanges)
    {
        decimal low = 0;
        decimal high = 1;

        Console.WriteLine("\nСжатие:");

        int step = 1;
        foreach (char c in text)
        {
            decimal range = high - low;

            Console.WriteLine($"\nШаг {step}, символ '{c}'");
            Console.WriteLine("Интервалы символов:");

            foreach (var kv in baseRanges.OrderBy(k => k.Key))
            {
                decimal l = low + range * kv.Value.low;
                decimal h = low + range * kv.Value.high;

                Console.WriteLine(
                    $"{kv.Key}: [{l:F18}; {h:F18})");
            }

            var r = baseRanges[c];
            decimal newLow = low + range * r.low;
            decimal newHigh = low + range * r.high;

            Console.WriteLine($"Выбран интервал: [{newLow:F18}; {newHigh:F18})");

            low = newLow;
            high = newHigh;

            step++;
        }
        return (low + high) / 2;
    }
    static string Decode(decimal code, int length, Dictionary<char, (decimal low, decimal high)> ranges)
    {
        string result = "";
        decimal low = 0;
        decimal high = 1;

        Console.WriteLine("\nРаспаковка:");

        for (int i = 0; i < length; i++)
        {
            decimal interval = high - low;
            if (interval == 0)
                break; // защита от переполнения

            decimal value = (code - low) / interval;

            Console.WriteLine($"\nКод {i + 1}");
            Console.WriteLine($"Вычисление: ({code:F18} - {low:F18}) / ({high:F18} - {low:F18}) = {value:F18}");

            foreach (var kv in ranges.OrderBy(k => k.Key))
            {
                if (value >= kv.Value.low && value < kv.Value.high)
                {
                    Console.WriteLine($"{value:F18} - вероятность символа '{kv.Key}': [{kv.Value.low:F6}; {kv.Value.high:F6})");

                    result += kv.Key;

                    high = low + interval * kv.Value.high;
                    low = low + interval * kv.Value.low;
                    break;
                }
            }
        }
        return result;
    }
}