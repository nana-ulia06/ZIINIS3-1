using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Collections.Generic;
public class Program
{
    private static void Main(string[] args)
    {
        string[] dataBlocks =
        {
            "Ульяна",
            "Дужик",
            "семенохранилище"
        };

        foreach (var text in dataBlocks)
        {
            Console.WriteLine($"Исходная строка: {text}");

            Console.WriteLine("\nПрямое преобразование");
            var result = BWT_Encode_Debug(text);

            Console.WriteLine("\nОбратное преобразование");
            string newStroke = BWT_Decode_Debug(result.transformed, result.index);

            Console.WriteLine("\nВосстановенная строка: " + newStroke);
        }

        string word = "семенохранилище";
        string block = "sem";
        Console.WriteLine($"\nИсходное слово: {word}. Блок: {block}.");

        // прямое
        Stopwatch encode = Stopwatch.StartNew();

        Encoding ascii = Encoding.ASCII;
        byte[] bytes = ascii.GetBytes(block);

        string bitString = string.Join("",
            bytes.Select(b => Convert.ToString(b, 2).PadLeft(8, '0'))
        );

        encode.Stop();

        Console.WriteLine("Прямое преобразование:");
        for (int i = 0; i < block.Length; i++)
        {
            char ch = block[i];
            // если длина bytes меньше (в редких случаях) — безопасно берём bytes[i] если доступен, иначе 63
            byte b = i < bytes.Length ? bytes[i] : (byte)63;
            string bits = Convert.ToString(b, 2).PadLeft(8, '0');
            Console.WriteLine($"{ch} - bits: {bits} {(b == 63 ? "(заменён на '?')" : "")}");
        }

        Console.WriteLine("\nБинарная последовательность:");
        Console.WriteLine(bitString);
        Console.WriteLine($"Время конвертации в ASCII/биты: {encode.ElapsedTicks} тиков, {encode.Elapsed.TotalMilliseconds:F6} ms\n");

        var bwtResult = BWT_Encode_Debug(bitString);

        // обратное
        Stopwatch decode = Stopwatch.StartNew();

        string restoredBits = BWT_Decode_Debug(bwtResult.transformed, bwtResult.index);

        // разбиваем по 8 бит
        List<byte> restoredBytes = new List<byte>();
        for (int i = 0; i < restoredBits.Length; i += 8)
        {
            string part = restoredBits.Substring(i, 8);
            restoredBytes.Add(Convert.ToByte(part, 2));
        }

        string restored = ascii.GetString(bytes);

        decode.Stop();

        Console.WriteLine("Обратное преобразование:");
        Console.WriteLine($"Восстановленная строка: \"{restored}\"");
        Console.WriteLine($"Время обратного преобразования: {decode.ElapsedTicks} тиков, {decode.Elapsed.TotalMilliseconds:F6} ms\n");
    }
    static (string transformed, int index) BWT_Encode_Debug(string input) // прямое
    {
        int n = input.Length;
        string[] shifts = new string[n];

        string str = input;
        Console.WriteLine("\nЦиклические сдвиги:");
        for (int i = 0; i < n; i++)
        {
            shifts[i] = str;
            Console.WriteLine(shifts[i]);
            str = str.Substring(1) + str[0];
        }

        Console.WriteLine("\nСортировка:");
        Array.Sort(shifts);
        for (int i = 0; i < n; i++)
            Console.WriteLine(shifts[i]);

        Console.WriteLine("\nПоследний столбец:");
        StringBuilder lastColumn = new StringBuilder();
        int index = 0;

        for (int i = 0; i < n; i++)
        {
            lastColumn.Append(shifts[i][n - 1]);
            Console.WriteLine($"{shifts[i]}  →  {shifts[i][n - 1]}");

            if (shifts[i] == input)
                index = i;
        }

        Console.WriteLine("\nBWT(М) = " + lastColumn);
        Console.WriteLine("z = " + index);

        return (lastColumn.ToString(), index);
    }
    static string BWT_Decode_Debug(string lastColumn, int index) // обратное
    {
        int n = lastColumn.Length;
        List<string> table = new List<string>();

        for (int i = 0; i < n; i++)
            table.Add("");

        for (int step = 0; step < n; step++)
        {
            Console.WriteLine($"\nШаг {step + 1}:");

            for (int i = 0; i < n; i++)
            {
                table[i] = lastColumn[i] + table[i];
                Console.WriteLine(table[i]);
            }

            table = table.OrderBy(x => x).ToList();

            Console.WriteLine("\nПосле сортировки:");
            foreach (var row in table)
                Console.WriteLine(row);

        }

        return table[index];
    }
}