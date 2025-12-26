using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;

namespace CompressionMethods
{
    class Program
    {
        // Вспомогательный класс для узла дерева Хаффмана
        class HuffmanNode : IComparable<HuffmanNode>
        {
            public char Symbol { get; set; }
            public int Frequency { get; set; }
            public HuffmanNode Left { get; set; }
            public HuffmanNode Right { get; set; }

            public int CompareTo(HuffmanNode other)
            {
                return Frequency.CompareTo(other.Frequency);
            }
        }

        // Метод для чтения частот из Excel-файла
        static Dictionary<char, int> ReadFrequenciesFromExcel(string filePath)
        {
            var frequencies = new Dictionary<char, int>();

            // Установите лицензионный контекст (для некоммерческого использования)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0]; // Первый лист

                // Читаем русские буквы (столбец A - символы, столбец C - частоты)
                for (int row = 3; row <= 29; row++) // Строки 3-29 для английских букв и символов
                {
                    string symbolStr = worksheet.Cells[row, 1].Text.Trim();
                    if (!string.IsNullOrEmpty(symbolStr) && symbolStr.Length >= 1)
                    {
                        char symbol = symbolStr[0];
                        if (worksheet.Cells[row, 4].Value != null)
                        {
                            int frequency = Convert.ToInt32(worksheet.Cells[row, 4].Value);
                            frequencies[symbol] = frequency;
                        }
                    }
                }

                // Читаем русские буквы (столбец P - символы, столбец R - частоты)
                for (int row = 3; row <= 36; row++) // Строки 3-36 для русских букв
                {
                    string symbolStr = worksheet.Cells[row, 16].Text.Trim(); // Столбец P
                    if (!string.IsNullOrEmpty(symbolStr) && symbolStr.Length >= 1)
                    {
                        char symbol = symbolStr[0];
                        if (worksheet.Cells[row, 18].Value != null) // Столбец R
                        {
                            int frequency = Convert.ToInt32(worksheet.Cells[row, 18].Value);
                            frequencies[symbol] = frequency;
                        }
                    }
                }
            }

            return frequencies;
        }

        // Метод для подсчета частот из сообщения
        static Dictionary<char, int> CalculateFrequenciesFromMessage(string message)
        {
            return message
                .GroupBy(c => c)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // Метод Шеннона – Фано
        static Dictionary<char, string> ShannonFano(Dictionary<char, int> frequencies)
        {
            var sortedSymbols = frequencies.OrderByDescending(x => x.Value)
                                          .Select(x => new KeyValuePair<char, int>(x.Key, x.Value))
                                          .ToList();
            var codes = new Dictionary<char, string>();
            ShannonFanoRecursive(sortedSymbols, 0, sortedSymbols.Count - 1, "", codes);
            return codes;
        }

        static void ShannonFanoRecursive(List<KeyValuePair<char, int>> symbols, int start, int end, string code, Dictionary<char, string> codes)
        {
            if (start >= end)
            {
                codes[symbols[start].Key] = code;
                return;
            }

            int total = 0;
            for (int i = start; i <= end; i++)
                total += symbols[i].Value;

            int half = 0;
            int splitIndex = start;
            for (int i = start; i <= end; i++)
            {
                half += symbols[i].Value;
                if (half * 2 >= total)
                {
                    splitIndex = i;
                    break;
                }
            }

            for (int i = start; i <= splitIndex; i++)
                ShannonFanoRecursive(symbols, start, splitIndex, code + "0", codes);

            for (int i = splitIndex + 1; i <= end; i++)
                ShannonFanoRecursive(symbols, splitIndex + 1, end, code + "1", codes);
        }

        // Метод Хаффмана
        static Dictionary<char, string> Huffman(Dictionary<char, int> frequencies)
        {
            var heap = new SortedSet<HuffmanNode>(Comparer<HuffmanNode>.Create((a, b) =>
                a.Frequency == b.Frequency ? a.GetHashCode().CompareTo(b.GetHashCode()) : a.Frequency.CompareTo(b.Frequency)));

            foreach (var kvp in frequencies)
            {
                heap.Add(new HuffmanNode { Symbol = kvp.Key, Frequency = kvp.Value });
            }

            while (heap.Count > 1)
            {
                var left = heap.Min;
                heap.Remove(left);
                var right = heap.Min;
                heap.Remove(right);

                var parent = new HuffmanNode
                {
                    Frequency = left.Frequency + right.Frequency,
                    Left = left,
                    Right = right
                };
                heap.Add(parent);
            }

            var codes = new Dictionary<char, string>();
            TraverseTree(heap.Min, "", codes);
            return codes;
        }

        static void TraverseTree(HuffmanNode node, string code, Dictionary<char, string> codes)
        {
            if (node.Left == null && node.Right == null)
            {
                codes[node.Symbol] = code;
                return;
            }

            if (node.Left != null)
                TraverseTree(node.Left, code + "0", codes);

            if (node.Right != null)
                TraverseTree(node.Right, code + "1", codes);
        }

        static string Encode(string message, Dictionary<char, string> codes)
        {
            return string.Concat(message.Select(c => codes[c]));
        }

        static string Decode(string encoded, Dictionary<char, string> codes)
        {
            var reverseCodes = codes.ToDictionary(x => x.Value, x => x.Key);
            string result = "";
            string buffer = "";

            foreach (char bit in encoded)
            {
                buffer += bit;
                if (reverseCodes.ContainsKey(buffer))
                {
                    result += reverseCodes[buffer];
                    buffer = "";
                }
            }

            return result;
        }

        static void DisplayFrequencyTable(Dictionary<char, int> frequencies, string source)
        {
            Console.WriteLine($"\nТаблица частот символов ({source}):");
            Console.WriteLine("Символ | Частота | Вероятность");
            Console.WriteLine("------------------------------");

            int total = frequencies.Values.Sum();
            foreach (var kvp in frequencies.OrderByDescending(x => x.Value))
            {
                double probability = (double)kvp.Value / total;
                Console.WriteLine($"'{kvp.Key}'    | {kvp.Value,7} | {probability:F4}");
            }
            Console.WriteLine($"Всего символов: {total}");
        }

        static void DisplayCodes(Dictionary<char, string> codes, string methodName)
        {
            Console.WriteLine($"\n{methodName} - Коды символов:");
            Console.WriteLine("Символ | Код");
            Console.WriteLine("------------");
            foreach (var kvp in codes.OrderBy(x => x.Value.Length))
            {
                Console.WriteLine($"'{kvp.Key}'    | {kvp.Value}");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА СЖАТИЯ ДАННЫХ ===");
            Console.WriteLine("\nВыберите источник частот символов:");
            Console.WriteLine("1 - Использовать данные из Excel (лабораторная работа №2)");
            Console.WriteLine("2 - Рассчитать динамически из сообщения");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            Dictionary<char, int> frequencies;
            string message;

            if (choice == "1")
            {
                // Используем данные из Excel
                string excelFilePath = "lab2.xlsx";
                try
                {
                    frequencies = ReadFrequenciesFromExcel(excelFilePath);
                    DisplayFrequencyTable(frequencies, "из Excel-файла");

                    Console.WriteLine("\nВведите сообщение для кодирования (используйте символы из таблицы выше):");
                    message = Console.ReadLine();

                    // Проверяем, что все символы сообщения есть в таблице частот
                    var missingSymbols = message.Where(c => !frequencies.ContainsKey(c)).Distinct().ToList();
                    if (missingSymbols.Any())
                    {
                        Console.WriteLine($"\nВнимание! Следующие символы не найдены в таблице частот:");
                        foreach (var symbol in missingSymbols)
                        {
                            Console.WriteLine($"'{symbol}'");
                        }
                        Console.WriteLine("Хотите добавить их с частотой 1? (y/n): ");
                        if (Console.ReadLine().ToLower() == "y")
                        {
                            foreach (var symbol in missingSymbols)
                            {
                                frequencies[symbol] = 1;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при чтении Excel-файла: {ex.Message}");
                    return;
                }
            }
            else
            {
                // Рассчитываем динамически из сообщения
                Console.WriteLine("\nВведите сообщение для кодирования:");
                message = Console.ReadLine();
                frequencies = CalculateFrequenciesFromMessage(message);
                DisplayFrequencyTable(frequencies, "динамически из сообщения");
            }

            if (string.IsNullOrEmpty(message))
            {
                Console.WriteLine("Сообщение не может быть пустым!");
                return;
            }

            Console.WriteLine($"\nСообщение: {message}");

            // 1. Шеннон – Фано
            var sfCodes = ShannonFano(frequencies);
            string sfEncoded = Encode(message, sfCodes);
            string sfDecoded = Decode(sfEncoded, sfCodes);

            DisplayCodes(sfCodes, "Шеннон-Фано");
            Console.WriteLine($"\nЗакодированное сообщение: {sfEncoded}");
            Console.WriteLine($"Декодированное сообщение: {sfDecoded}");
            Console.WriteLine($"Длина кода (бит): {sfEncoded.Length}");

            // 2. Хаффман
            var huffCodes = Huffman(frequencies);
            string huffEncoded = Encode(message, huffCodes);
            string huffDecoded = Decode(huffEncoded, huffCodes);

            DisplayCodes(huffCodes, "Хаффман");
            Console.WriteLine($"\nЗакодированное сообщение: {huffEncoded}");
            Console.WriteLine($"Декодированное сообщение: {huffDecoded}");
            Console.WriteLine($"Длина кода (бит): {huffEncoded.Length}");

            // 3. Эффективность сжатия
            int asciiLength = message.Length * 8; // 8 бит на символ в ASCII

            Console.WriteLine("\n=== ЭФФЕКТИВНОСТЬ СЖАТИЯ ===");
            Console.WriteLine($"Длина в ASCII (бит): {asciiLength}");
            Console.WriteLine($"Длина (бит), Шеннон – Фано: {sfEncoded.Length}");
            Console.WriteLine($"Длина (бит), Хаффман: {huffEncoded.Length}");
            Console.WriteLine($"Коэффициент сжатия Шеннон – Фано: {(double)asciiLength / sfEncoded.Length:F2}");
            Console.WriteLine($"Коэффициент сжатия Хаффмана: {(double)asciiLength / huffEncoded.Length:F2}");

            // Сравнение эффективности
            Console.WriteLine("\n=== СРАВНЕНИЕ МЕТОДОВ ===");
            if (sfEncoded.Length < huffEncoded.Length)
                Console.WriteLine("Метод Шеннона-Фано более эффективен для данного сообщения");
            else if (huffEncoded.Length < sfEncoded.Length)
                Console.WriteLine("Метод Хаффмана более эффективен для данного сообщения");
            else
                Console.WriteLine("Оба метода одинаково эффективны для данного сообщения");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}